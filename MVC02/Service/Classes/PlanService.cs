using MVC02.Entity;
using MVC02.Entity.ViewModel.Plan;
using MVC02.Repo.classes;
using MVC02.Repo.Interface;
using MVC02.Service.Interface;
using MVC02.Views.Plans;

namespace MVC02.Service.Classes
{
    public class PlanService : IPlanService
    {
        public PlanService(IPlanService PlanRepo)
        {
            this.planRepo = PlanRepo;
        }

        private  IPlanService planRepo { get; set; }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllPlanAsync();

            var plansVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            return plansVM;
        }
    }
}
