using ActivityManagement.Frameworks.ResponseFrameworks.Contracts;

namespace ActivityManagement.Models.Services.Contracts
{
    public interface IRepository<T, TCollection>
    {
        Task<IResponse<TCollection>> SelectAll();
        Task<IResponse<T>> InsertAsync(T obj);
        Task<IResponse<T>> UpdateAsync(T obj);
        Task<IResponse<T>> DeleteAsync(T obj);
        Task<IResponse<T>> Select(T obj);
        Task SaveChanges();
    }
}
