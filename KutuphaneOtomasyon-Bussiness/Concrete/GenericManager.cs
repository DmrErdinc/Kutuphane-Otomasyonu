using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_DataAccess.Abstract;

namespace KutuphaneOtomasyon_Bussiness.Concrete
{
    public class GenericManager<T> : IGenericService<T> where T : class
    {
        private readonly IGenericDal<T> _genericDal;

        public GenericManager(IGenericDal<T> genericDal)
        {
            _genericDal = genericDal;
        }

        public async Task TDeleteAsync(T t)
        {
            await _genericDal.DeleteAsync(t);
        }

        public async Task<T> TGetByIdAsync(int id)
        {
            return await _genericDal.GetByIdAsync(id);
        }

        public async Task<List<T>> TGetListAllAsync()
        {
            return await _genericDal.GetListAllAsync();
        }

        public async Task TInsertAsync(T t)
        {
            await _genericDal.InsertAsync(t);
        }

        public async Task TUpdateAsync(T t)
        {
            await _genericDal.UpdateAsync(t);
        }
    }
}
