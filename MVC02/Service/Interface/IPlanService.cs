using MVC02.Views.Plans;

namespace MVC02.Service.Interface
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
    }
}
