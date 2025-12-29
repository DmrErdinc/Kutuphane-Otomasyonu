using System.Linq.Expressions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon_DataAccess.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        Task<List<T>> GetListAllAsync();
        Task<T> GetByIdAsync(int id);
        Task InsertAsync(T t);
        Task UpdateAsync(T t);
        Task DeleteAsync(T t);
        Task<List<T>> GetListByFilterAsync(Expression<Func<T, bool>> filter);
    }
}
