using KutuphaneOtomasyon_DataAccess.Abstract;
using KutuphaneOtomasyon_DataAccess.Context;
using KutuphaneOtomasyon_Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneOtomasyon_DataAccess.Concrete
{
    public class EfOduncRepository : GenericRepository<Odunc>, IOduncDal
    {
        private readonly KutuphaneDbContext _context;
        public EfOduncRepository(KutuphaneDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task BorrowBookAsync(int memberId, int copyId)
        {
            // Transaction başlat
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Kopya Mevcut mu? (Enums: 1=Mevcut)
                var copy = await _context.KitapKopyalari
                    .FirstOrDefaultAsync(x => x.KopyaId == copyId && x.Durum == KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.Mevcut);

                if (copy == null)
                    throw new Exception("Bu kitap kopyası şu anda müsait değil veya bulunamadı.");

                // 2. Üyenin aktif emaneti var mı?
                var activeLoan = await _context.Oduncler
                    .FirstOrDefaultAsync(x => x.UyeId == memberId && x.IadeTarihi == null);

                if (activeLoan != null)
                    throw new Exception("Üyenin zaten iade etmediği bir kitap var.");

                // 3. Ödünç kaydı oluştur
                var newLoan = new Odunc
                {
                    UyeId = memberId,
                    KopyaId = copyId,
                    VerilmeTarihi = DateTime.Now,
                    SonTeslimTarihi = DateTime.Now.AddDays(14)
                };
                await _context.Oduncler.AddAsync(newLoan);

                // 4. Kopya durumunu güncelle (Enums: 2=OduncVerildi)
                copy.Durum = KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.OduncVerildi;
                _context.KitapKopyalari.Update(copy);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ReturnBookAsync(int loanId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var loan = await _context.Oduncler
                    .Include(x => x.Kopya)
                    .FirstOrDefaultAsync(x => x.OduncId == loanId && x.IadeTarihi == null);

                if (loan == null)
                    throw new Exception("Geçerli bir ödünç kaydı bulunamadı.");

                // 1. İade tarihi güncelle
                loan.IadeTarihi = DateTime.Now;
                _context.Oduncler.Update(loan);

                // 2. Kopya durumunu Mevcut yap
                if (loan.Kopya != null)
                {
                    loan.Kopya.Durum = KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.Mevcut;
                    _context.KitapKopyalari.Update(loan.Kopya);
                }
                else if (loan.KopyaId > 0)
                {
                    var copy = await _context.KitapKopyalari.FindAsync(loan.KopyaId);
                    if (copy != null)
                    {
                        copy.Durum = KutuphaneOtomasyon_Entity.Enums.KopyaDurumu.Mevcut;
                        _context.KitapKopyalari.Update(copy);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
