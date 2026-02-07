using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Abstractions
{
    public interface IRepository<TEntity,Tid> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(Tid id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task AddAsync (TEntity entity);
        Task UpdateAsync (TEntity entity);
        Task DeleteAsync(TEntity entity);
        Task<int> SaveChangesAsync();
    }
}
