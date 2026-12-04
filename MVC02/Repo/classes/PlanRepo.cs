using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entity;
using MVC02.Repo.Interface;

namespace MVC02.Repo.classes
{
    public class PlanRepo : IPlaneRepo
    {
        private readonly GymDBContext dbContext;

        public PlanRepo()
        {
        }

        public PlanRepo(GymDBContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans
                .AsNoTracking()
                .ToListAsync(ct);
        }
    }
}
