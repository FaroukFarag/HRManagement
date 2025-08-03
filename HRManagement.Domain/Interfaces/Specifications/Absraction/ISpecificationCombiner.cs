using System.Linq.Expressions;

namespace HRManagement.Domain.Interfaces.Specifications.Absraction;

public interface ISpecificationCombiner<TEntity>
{
    IBaseSpecification<TEntity> Combine(
        IBaseSpecification<TEntity>? spec,
        Expression<Func<TEntity, bool>> predicate);
}
