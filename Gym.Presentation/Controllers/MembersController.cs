using Gym.DataAccess.Entities;
using Gym.DataAccess.Repositries;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentation.Controllers
{
    public class MembersController(IMemberRepository members) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var items = await members.GetAllAsync(cancellationToken);
            return View(items); // views / member / index.htmlcs
        }


    }
}
