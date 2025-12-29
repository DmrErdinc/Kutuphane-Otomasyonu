using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_DataAccess.Abstract
{
    public interface IOduncDal : IGenericDal<Odunc>
    {
        Task BorrowBookAsync(int memberId, int copyId);
        Task ReturnBookAsync(int loanId);
    }
}
