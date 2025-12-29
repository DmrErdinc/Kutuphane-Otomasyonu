namespace KutuphaneOtomasyon_Bussiness.Abstract
{
    public interface IGenericService<T> where T : class
    {
        Task<List<T>> TGetListAllAsync();
        Task<T> TGetByIdAsync(int id);
        Task TInsertAsync(T t);
        Task TUpdateAsync(T t);
        Task TDeleteAsync(T t);
    }
}
