using HRManagement.Domain.Interfaces.Specifications.Absraction;
using System.Linq.Expressions;

namespace HRManagement.Domain.Interfaces.Repositories.Abstraction;

public interface IAggregateRepository<TEntity, TPrimaryKey> where TEntity : class
{
    Task<long> GetCountAsync(IBaseSpecification<TEntity>? spec = null);

    Task<decimal> GetSumAsync(
        Expression<Func<TEntity, decimal>> selector,
        IBaseSpecification<TEntity>? spec = null);

    Task<decimal> GetAverageAsync(
        Expression<Func<TEntity, decimal>> selector,
        IBaseSpecification<TEntity>? spec = null);

    Task<TResult> GetMaxAsync<TResult>(
        Expression<Func<TEntity, TResult>> selector,
        IBaseSpecification<TEntity>? spec = null);

    Task<TResult> GetMinAsync<TResult>(
        Expression<Func<TEntity, TResult>> selector,
        IBaseSpecification<TEntity>? spec = null);
}
