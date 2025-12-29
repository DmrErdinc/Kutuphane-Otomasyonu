using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_Bussiness.Abstract
{
    public interface IOduncService : IGenericService<Odunc>
    {
        Task TBorrowBookAsync(int memberId, int copyId);
        Task TReturnBookAsync(int loanId);
    }
}
