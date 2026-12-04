using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Repo.classes;
using MVC02.Repo.Interface;

namespace MVC02.Controllers
{

    public class PlansController : Controller
    {
        private readonly IPlaneRepo planRepo;
        public PlansController(IPlaneRepo planRepo)
        {
            this.planRepo = planRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();

            return View(plans); // View(model)
        }
    }
}

