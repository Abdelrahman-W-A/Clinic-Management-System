using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure_Layer
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity>(IQueryable<TEntity> startQuery, ISpecifications<TEntity> specifications) where TEntity : BaseEntity
        {
            var query = startQuery;

            if (specifications.Criteria != null) // For Where Condition
            {
                query = query.Where(specifications.Criteria);
            }

            if (specifications.IncludeExpressions.Count > 0) // For Include Statements
            {
                //foreach(var specification in specifications.IncludeExpressions)
                //{
                //    query.Include(specification);
                //}

                // OR using the Aggregate LINQ Operator

                query = specifications.IncludeExpressions.Aggregate(query, (current, next) => current.Include(next));
            }

            if (specifications.OrderBy != null) // For OrderBy Asc
            {
                query = query.OrderBy(specifications.OrderBy);
            }
            else if (specifications.OrderByDesc != null) // For OrderBy Desc
            {
                query = query.OrderByDescending(specifications.OrderByDesc);
            }

            if (specifications.IsPaginated)
            {
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            }

            return query;
        }
    }
}