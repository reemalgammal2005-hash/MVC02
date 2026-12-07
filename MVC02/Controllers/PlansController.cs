using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entity;
using MVC02.Entity.ViewModel.Plan;
using MVC02.Repo.classes;
using MVC02.Repo.Interface;
using MVC02.Views.Plans;

namespace MVC02.Controllers
{

    public class PlansController : Controller 
    {
        private readonly IMemberShipRepo memberShipRepo;
        private readonly IPlaneRepo planRepo;
        public PlansController(IPlaneRepo planRepo , IMemberShipRepo MemberShipRepo)
        {
            this.planRepo = planRepo;
            this.memberShipRepo= MemberShipRepo;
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
            return View(planVM); // View(model)
        }

        #region Edit Actions

        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                // Error Message -> Future
                return RedirectToAction(nameof(Index));
            }

            // You Cannot Update Plan Already Has Active Memberships
            // Has Memberships or NOT ?
            var HasMemberShipRepo = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShipRepo)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }
            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return View(PlanVm);
        }

        #endregion
        [HttpPost]
        public async Task<IActionResult> Edit(int id , EditPlanViewModel plan , CancellationToken ct)
        {
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await memberShipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if(result > 0)
            {
                ModelState.AddModelError(string.Empty, "Filed to update , try again later");
            }
        }
    }
}

