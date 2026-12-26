using Application.Common.Interfaces;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class PreferencesController : BaseAdminController
    {
        #region Fields

        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        public PreferencesController(IGenericAttributeService genericAttributeService,
            IWorkContext workContext)
        {
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
        }

        #endregion

        #region Methods

        [HttpPost]
        public virtual async Task<IActionResult> SavePreference(string name, bool value)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { Result = false, Message = "Preference name is required." });

            var trimmed = name.Trim();
            var isAllowed = trimmed.StartsWith("AdminArea.", StringComparison.OrdinalIgnoreCase)
                || trimmed.EndsWith(".Hide", StringComparison.OrdinalIgnoreCase)
                || trimmed.EndsWith("HideBlock", StringComparison.OrdinalIgnoreCase)
                || trimmed.EndsWith("HideSearchBlock", StringComparison.OrdinalIgnoreCase)
                || trimmed.EndsWith("Block", StringComparison.OrdinalIgnoreCase)
                || trimmed.Contains("Hide", StringComparison.OrdinalIgnoreCase);

            if (!isAllowed || trimmed.Length > 120)
                return BadRequest(new { Result = false, Message = "Preference key is not permitted." });

            await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(), trimmed, value);

            return Json(new
            {
                Result = true
            });
        }

        #endregion
    }
}