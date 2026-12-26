using Application.Media.Interfaces;
using Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class PictureController : BaseAdminController
    {
        #region Fields

        private readonly IPictureService _pictureService;
        private readonly IPermissionService _permissionService;

        #endregion

        #region Ctor

        public PictureController(IPictureService pictureService, IPermissionService permissionService)
        {
            _pictureService = pictureService;
            _permissionService = permissionService;
        }

        #endregion

        #region Methods

        [HttpPost]
        //do not validate request token (XSRF)
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> AsyncUpload()
        {
            var authorized = await _permissionService.AuthorizeAsync(StandardPermissionProvider.HtmlEditorManagePictures)
                || await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts)
                || await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories)
                || await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageManufacturers);
            if (!authorized)
                return Json(new { success = false, message = "شما دسترسی مجاز برای بارگذاری تصویر را ندارید." });

            var httpPostedFile = Request.Form.Files.FirstOrDefault();
            if (httpPostedFile == null)
                return Json(new { success = false, message = "فایلی برای بارگذاری ارسال نشده است." });

            if (httpPostedFile.Length > 10 * 1024 * 1024)
                return Json(new { success = false, message = "حجم تصویر نباید بیشتر از ۱۰ مگابایت باشد." });

            var ext = Path.GetExtension(httpPostedFile.FileName)?.ToLowerInvariant();
            if (ext == ".svg" || string.Equals(httpPostedFile.ContentType, "image/svg+xml", StringComparison.OrdinalIgnoreCase))
                return Json(new { success = false, message = "بارگذاری فایل SVG به دلایل امنیتی مجاز نیست." });

            const string qqFileNameParameter = "qqfilename";

            var qqFileName = Request.Form.ContainsKey(qqFileNameParameter)
                ? Request.Form[qqFileNameParameter].ToString()
                : string.Empty;

            var picture = await _pictureService.InsertPictureAsync(httpPostedFile, qqFileName);

            //when returning JSON the mime-type must be set to text/plain
            //otherwise some browsers will pop-up a "Save As" dialog.

            if (picture == null)
                return Json(new { success = false, message = "فرمت فایل تصویر معتبر نیست." });

            return Json(new
            {
                success = true,
                pictureId = picture.Id,
                imageUrl = (await _pictureService.GetPictureUrlAsync(picture, 100)).Url
            });
        }

        #endregion
    }
}