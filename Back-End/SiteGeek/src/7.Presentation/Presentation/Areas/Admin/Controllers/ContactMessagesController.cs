using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Contact;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class ContactMessagesController : BaseAdminController
    {
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<GenericAttribute> _genericAttributeRepository;
        private readonly IRepository<Setting> _settingRepository;

        public ContactMessagesController(
            IPermissionService permissionService,
            INotificationService notificationService,
            IRepository<GenericAttribute> genericAttributeRepository,
            IRepository<Setting> settingRepository)
        {
            _permissionService = permissionService;
            _notificationService = notificationService;
            _genericAttributeRepository = genericAttributeRepository;
            _settingRepository = settingRepository;
        }

        private async Task<ContactPageConfig> LoadContactInfoAsync()
        {
            var setting = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == ContactPageConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            return ContactPageConfig.DeserializeOrDefault(setting?.Value);
        }

        public virtual async Task<IActionResult> Index(string status = "all", string q = "")
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attrs = (await _genericAttributeRepository.GetAllAsync(
                query => query.Where(a => a.KeyGroup == ContactMessageRecord.KeyGroup &&
                                          a.Key == ContactMessageRecord.AttributeKey)))
                .OrderByDescending(a => a.Id)
                .ToList();

            var all = attrs
                .Select(a => ContactMessageRecord.Deserialize(a.Value, a.Id))
                .Where(r => r != null)
                .Cast<ContactMessageRecord>()
                .ToList();

            ViewBag.TotalCount = all.Count;
            ViewBag.UnreadCount = all.Count(x => !x.IsRead);
            ViewBag.SelectedStatus = string.IsNullOrWhiteSpace(status) ? "all" : status.Trim().ToLowerInvariant();
            ViewBag.SearchQuery = q ?? string.Empty;
            ViewBag.ContactInfo = await LoadContactInfoAsync();

            IEnumerable<ContactMessageRecord> filtered = all;
            if (ViewBag.SelectedStatus == "unread")
                filtered = filtered.Where(x => !x.IsRead);
            else if (ViewBag.SelectedStatus != "all")
                filtered = filtered.Where(x => string.Equals(x.Status, (string)ViewBag.SelectedStatus, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(q))
            {
                var needle = q.Trim().ToLowerInvariant();
                filtered = filtered.Where(x =>
                    $"{x.TrackingCode} {x.FullName} {x.Phone} {x.Email} {x.Subject} {x.Message}"
                        .ToLowerInvariant()
                        .Contains(needle));
            }

            return View(filtered.ToList());
        }

        public virtual async Task<IActionResult> Details(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id &&
                                  a.KeyGroup == ContactMessageRecord.KeyGroup &&
                                  a.Key == ContactMessageRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr == null)
            {
                _notificationService.ErrorNotification("پیام مورد نظر یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            var record = ContactMessageRecord.Deserialize(attr.Value, attr.Id);
            if (record == null)
                return RedirectToAction(nameof(Index));

            if (!record.IsRead)
            {
                record.IsRead = true;
                record.UpdatedOnUtc = DateTime.UtcNow;
                attr.Value = ContactMessageRecord.Serialize(record);
                attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
                await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);
            }

            return View(record);
        }

        [HttpPost]
        public virtual async Task<IActionResult> UpdateStatus(int id, string status, string adminNote, bool isRead = true)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id &&
                                  a.KeyGroup == ContactMessageRecord.KeyGroup &&
                                  a.Key == ContactMessageRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr == null)
                return RedirectToAction(nameof(Index));

            var record = ContactMessageRecord.Deserialize(attr.Value, attr.Id);
            if (record == null)
                return RedirectToAction(nameof(Index));

            if (!string.IsNullOrWhiteSpace(status))
                record.Status = status.Trim().ToLowerInvariant();

            record.IsRead = isRead;
            record.AdminNote = (adminNote ?? string.Empty).Trim();
            record.UpdatedOnUtc = DateTime.UtcNow;

            attr.Value = ContactMessageRecord.Serialize(record);
            attr.CreatedOrUpdatedDateUtc = record.UpdatedOnUtc;
            await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);

            _notificationService.SuccessNotification("وضعیت و یادداشت پیام با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id &&
                                  a.KeyGroup == ContactMessageRecord.KeyGroup &&
                                  a.Key == ContactMessageRecord.AttributeKey)))
                .FirstOrDefault();

            if (attr != null)
            {
                await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
                _notificationService.SuccessNotification("پیام کاربر با موفقیت حذف شد.");
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public virtual async Task<IActionResult> SaveInfo(ContactPageConfig model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageTopics))
                return AccessDeniedView();

            var sanitized = ContactPageConfig.DeserializeOrDefault(ContactPageConfig.Serialize(model));
            var json = ContactPageConfig.Serialize(sanitized);

            var existing = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == ContactPageConfig.SettingKey && s.StoreId == 0),
                includeDeleted: false)).FirstOrDefault();

            if (existing == null)
            {
                await _settingRepository.InsertAsync(new Setting
                {
                    Name = ContactPageConfig.SettingKey,
                    Value = json,
                    StoreId = 0
                }, publishEvent: false);
            }
            else
            {
                existing.Value = json;
                await _settingRepository.UpdateAsync(existing, publishEvent: false);
            }

            _notificationService.SuccessNotification("اطلاعات صفحه تماس با ما با موفقیت به‌روزرسانی شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
