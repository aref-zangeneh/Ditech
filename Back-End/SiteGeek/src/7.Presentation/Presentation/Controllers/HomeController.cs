using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    public partial class HomeController : BasePublicController
    {
        public virtual IActionResult Index()
        {
            return Redirect("/Admin");
        }
    }
}