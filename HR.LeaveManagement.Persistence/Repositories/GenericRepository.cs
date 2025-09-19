using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Domain.Common;
using HR.LeaveManagement.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        //we make this protected so that derived classes can access it
        protected readonly HRDatabaseContext _context;

        public GenericRepository(HRDatabaseContext context)
        {
            this._context = context;
        }

        /// <summary>
        /// use this method when we do need to return anything from this method, as per business requirement
        /// </summary>
        //public async Task<T> CreateAsync(T entity)
        //{
        //    await _context.AddAsync(entity);
        //    await _context.SaveChangesAsync();
        //    return entity; //return the created entity
        //}

        /// <summary>
        /// see CreateAsync method in IGenericRepository.cs is returning, 
        /// Task<IReadOnlyList<T>> so we do not need to return anything from this method
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task CreateAsync(T entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<T>> GetAsync()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync(); //this will return all type records of type T from the database,
                                                                         //of any data type because sometimes we are not aware of the data type at compile time,
                                                                         //so we use generic type T
            throw new NotImplementedException();
        }

        public async Task<T> GetByIdAsync(int Id)
        {
            return await _context.Set<T>()
                .AsNoTracking().
                FirstOrDefaultAsync(q => q.Id == Id);
        }

        public async Task UpdateAsync(T entity)
        {
            //_context.Update(entity); // this will mark the entity as modified or below line also works same so for simplicity we can use this
            _context.Entry(entity).State = EntityState.Modified; //this will mark the entity as modified, for optimization we can use this
            await _context.SaveChangesAsync();
        }
    }
}
