using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Layer.Contracts
{
    public interface IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Remove(TEntity entity);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity> specifications, CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity> specifications, CancellationToken ct = default);

        Task<int> CountAsync(ISpecifications<TEntity> specifications, CancellationToken ct = default); // Get The Count For All Paginated Available Objects Only.

    }
}
