using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_DataAccess.Abstract;
using KutuphaneOtomasyon_Entity.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon_Bussiness.Concrete
{
    public class OduncManager : IOduncService
    {
        private readonly IOduncDal _oduncDal;

        public OduncManager(IOduncDal oduncDal)
        {
            _oduncDal = oduncDal;
        }

        public async Task TDeleteAsync(Odunc t)
        {
            await _oduncDal.DeleteAsync(t);
        }

        public async Task<Odunc> TGetByIdAsync(int id)
        {
            return await _oduncDal.GetByIdAsync(id);
        }

        public async Task<List<Odunc>> TGetListAllAsync()
        {
            return await _oduncDal.GetListAllAsync();
        }

        public async Task TInsertAsync(Odunc t)
        {
            await _oduncDal.InsertAsync(t);
        }

        public async Task TUpdateAsync(Odunc t)
        {
            await _oduncDal.UpdateAsync(t);
        }

        public async Task TBorrowBookAsync(int memberId, int copyId)
        {
            await _oduncDal.BorrowBookAsync(memberId, copyId);
        }

        public async Task TReturnBookAsync(int loanId)
        {
            await _oduncDal.ReturnBookAsync(loanId);
        }
    }
}
