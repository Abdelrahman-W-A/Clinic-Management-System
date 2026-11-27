using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Layer.Contracts
{
    public interface ISpecifications<TEntity> where TEntity : BaseEntity
    {
        ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } // For Include() Operator
        Expression<Func<TEntity, bool>> Criteria { get; } // For Where() Operator

        Expression<Func<TEntity, object>> OrderBy { get; }
        Expression<Func<TEntity, object>> OrderByDesc { get; }

        int Take { get; }
        int Skip { get; }

        bool IsPaginated { get; }
    }
}
