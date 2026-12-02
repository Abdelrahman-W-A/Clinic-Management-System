using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Layer.Contracts
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        IGenericRepo<TEntity> GetGenericRepo<TEntity>() where TEntity : BaseEntity;
        void SetOriginalRowVersion<TEntity>(
    TEntity entity,
    byte[] rowVersion) where TEntity : class;
    }
}
