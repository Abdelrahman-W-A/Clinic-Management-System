using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using Infrastructure_layer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure_Layer.Repos
{
    internal class GenericRepo<TEntity>(ApplicationDbContext dbContext) : IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        public async Task<int> CountAsync(ISpecifications<TEntity> specifications, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.CreateQuery<TEntity>(dbContext.Set<TEntity>(), specifications).CountAsync(ct);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default) => await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity> specifications, CancellationToken ct = default)
        {

            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications);
            return await query.ToListAsync(ct);

        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default) => await dbContext.Set<TEntity>().FindAsync(id, ct);

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity> specifications, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications);
            return await query.FirstOrDefaultAsync(ct);
        }

        public void Remove(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

    }
}
