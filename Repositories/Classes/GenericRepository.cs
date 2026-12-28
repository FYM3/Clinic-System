using ClinicSystem_Part01.Context;
using ClinicSystem_Part01.Entites;
using ClinicSystem_Part01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem_Part01.Repositories.Classes
{
    public class GenericRepository<TEntity, TKey>(ClinicDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {



        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id ,CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await dbContext.AddAsync(entity, ct);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Update(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Remove(entity);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
