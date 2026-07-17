using Gym.BusinessLogic.Services;
using Gym.DataAccess.Entities;
using Gym.DataAccess.Repositries;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentation.Controllers
{
    public class MembersController(IMemberService members) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var items = await members.GetAllAsync(cancellationToken);
            return View(items); // views / member / index.htmlcs
        }
        // problems 


        // 1 - test business logic without http request ?
        // 2- same logic needed in Apl and MVC ? 

        // to solve problem we need use services 

        // services => bussines logic 



    }
}
