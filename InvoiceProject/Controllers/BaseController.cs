using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceProject.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {
        protected int GetCompId()
        {
            var compId = User.FindFirst("CompId")?.Value;
            return int.Parse(compId!);
        }
    }
}
