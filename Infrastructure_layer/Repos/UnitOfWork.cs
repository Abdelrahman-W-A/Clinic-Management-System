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
    public class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> repos = [];
        public IGenericRepo<TEntity> GetGenericRepo<TEntity>() where TEntity : BaseEntity
        {
            var repoType = typeof(TEntity).Name;
            if (repos.TryGetValue(repoType, out object? value))
                return (IGenericRepo<TEntity>)value;
            else
            {
                var repo = new GenericRepo<TEntity>(dbContext);
                repos[repoType] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default) => await dbContext.SaveChangesAsync(ct);

        public void SetOriginalRowVersion<TEntity>(
    TEntity entity,
    byte[] rowVersion) where TEntity : class
        {
            dbContext.Entry(entity)
                .Property("RowVersion")
                .OriginalValue = rowVersion;
        }

    }
}
