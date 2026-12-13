using Application.Messages.Interfaces;
using Application.Security;
using Domain.Entities.Common;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Presentation.Areas.Admin.Controllers
{
    public sealed class ProductFeedbackItemViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public bool Reviewed { get; set; }
        public string AdminNote { get; set; } = string.Empty;
        public DateTime CreatedOnUtc { get; set; }
    }

    public partial class ProductFeedbackController : BaseAdminController
    {
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<GenericAttribute> _genericAttributeRepository;

        public ProductFeedbackController(
            IPermissionService permissionService,
            INotificationService notificationService,
            IRepository<GenericAttribute> genericAttributeRepository)
        {
            _permissionService = permissionService;
            _notificationService = notificationService;
            _genericAttributeRepository = genericAttributeRepository;
        }

        private static ProductFeedbackItemViewModel ParseAttr(GenericAttribute a)
        {
            var vm = new ProductFeedbackItemViewModel
            {
                Id = a.Id,
                ProductId = a.EntityId,
                CreatedOnUtc = a.CreatedOnUtc,
                Author = "کاربر دای‌تک",
                Reason = a.Value ?? string.Empty
            };

            try
            {
                var obj = JObject.Parse(a.Value ?? "{}");
                vm.ProductTitle = obj.Value<string>("productTitle") ?? string.Empty;
                vm.Author = obj.Value<string>("author") ?? "کاربر دای‌تک";
                vm.Reason = obj.Value<string>("reason") ?? vm.Reason;
                vm.Reviewed = obj.Value<bool?>("reviewed") ?? false;
                vm.AdminNote = obj.Value<string>("adminNote") ?? string.Empty;
            }
            catch
            {
                // keep raw fallback
            }

            return vm;
        }

        public virtual async Task<IActionResult> Index(string status = "all", string q = "")
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return AccessDeniedView();

            var attrs = (await _genericAttributeRepository.GetAllAsync(
                query => query.Where(a => a.KeyGroup == "ProductDissatisfaction")))
                .OrderByDescending(a => a.Id)
                .ToList();

            var all = attrs.Select(ParseAttr).ToList();
            ViewBag.TotalCount = all.Count;
            ViewBag.PendingCount = all.Count(x => !x.Reviewed);
            ViewBag.SelectedStatus = string.IsNullOrWhiteSpace(status) ? "all" : status.Trim().ToLowerInvariant();
            ViewBag.SearchQuery = q ?? string.Empty;

            IEnumerable<ProductFeedbackItemViewModel> filtered = all;
            if (ViewBag.SelectedStatus == "pending")
                filtered = filtered.Where(x => !x.Reviewed);
            else if (ViewBag.SelectedStatus == "reviewed")
                filtered = filtered.Where(x => x.Reviewed);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var needle = q.Trim().ToLowerInvariant();
                filtered = filtered.Where(x =>
                    $"{x.ProductTitle} {x.Author} {x.Reason} {x.ProductId}"
                        .ToLowerInvariant()
                        .Contains(needle));
            }

            return View(filtered.ToList());
        }

        [HttpPost]
        public virtual async Task<IActionResult> MarkReviewed(int id, bool reviewed = true, string adminNote = "")
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id && a.KeyGroup == "ProductDissatisfaction"))).FirstOrDefault();

            if (attr != null)
            {
                JObject obj;
                try { obj = JObject.Parse(attr.Value ?? "{}"); }
                catch { obj = new JObject { ["reason"] = attr.Value ?? string.Empty }; }

                obj["reviewed"] = reviewed;
                if (!string.IsNullOrWhiteSpace(adminNote))
                    obj["adminNote"] = adminNote.Trim();
                obj["reviewedOnUtc"] = DateTime.UtcNow;

                attr.Value = obj.ToString(Formatting.None);
                attr.CreatedOrUpdatedDateUtc = DateTime.UtcNow;
                await _genericAttributeRepository.UpdateAsync(attr, publishEvent: false);
                _notificationService.SuccessNotification("وضعیت گزارش با موفقیت به‌روزرسانی شد.");
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return AccessDeniedView();

            var attr = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.Id == id && a.KeyGroup == "ProductDissatisfaction"))).FirstOrDefault();

            if (attr != null)
            {
                await _genericAttributeRepository.DeleteAsync(attr, publishEvent: false);
                _notificationService.SuccessNotification("گزارش نارضایتی با موفقیت حذف شد.");
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
