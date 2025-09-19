using HR.LeaveManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Contracts.Persistence
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        // Basically , here below commented methods are return data with // Task<T> or Task<List<T>> which is asynchronous programming
        //Task<List<T>> GetAsync();
        //Task<T> GetByIdAsync(int Id);
        //Task<T> CreateAsync(T entity);
        //Task<T> UpdateAsync(T entity);
        //Task<T> DeleteAsync(T entity);

        //so what how I do not need to return anything from these methods so use like below
        Task<IReadOnlyList<T>> GetAsync();
        Task<T> GetByIdAsync(int Id);
        Task CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}
