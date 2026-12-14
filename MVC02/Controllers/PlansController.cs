using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entity;
using MVC02.Entity.ViewModel.Plan;
using MVC02.Repo.classes;
using MVC02.Repo.Interface;
using MVC02.Service.Interface;
using MVC02.Views.Plans;

namespace MVC02.Controllers
{

    public class PlansController : Controller 
    {
       
        private readonly IPlanService planService;

        public PlansController(IPlanService  planService )
        {
            this.planService = planService;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();
            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            //ViewBag.Data = "Hello From ViewBag";
            //ViewData["Data"] = "Heelo From ViewData";
            TempData["Data"] = "Hello From TempDat";


            return View(planVM); // View(model)
        }

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                // Error Message -> Future
                TempData["ErrorMassage"] = "Thes Plan Cannote Update";

                return RedirectToAction(nameof(Index));
            }

            // You Cannot Update Plan Already Has Active Memberships
            // Has Memberships or NOT ?
            var HasMemberShipRepo = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShipRepo)
            {
                // Error Message
                TempData["ErrorMassage"] = "Thes Plan Cannote Update";
                return RedirectToAction(nameof(Index));
            }
            
            return View(plan);
        }

        #endregion
        [HttpPost]
        public async Task<IActionResult> Edit(int Id , EditPlanViewModel plan , CancellationToken ct)
        {
            var planDB = await planRepo.GetByIdAsync(Id);
            if (planDB is null || !planDB.IsActive)
            {
                TempData["ErrorMassage"] = "Thes Plan Cannote Update";

                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await memberShipRepo
                .AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                TempData["ErrorMassage"] = "Thes Plan Cannote Update";

                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                TempData["SuccessMassage"] = "Thes Plan Can Update";
                return RedirectToAction(nameof(Index));

            }
            ModelState.AddModelError(string.Empty, "Filed to update , try again later");
            return View(plan);
        }
    }
}

