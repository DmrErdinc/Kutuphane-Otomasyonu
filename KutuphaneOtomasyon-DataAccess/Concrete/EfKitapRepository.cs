using KutuphaneOtomasyon_DataAccess.Abstract;
using KutuphaneOtomasyon_DataAccess.Context;
using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_DataAccess.Concrete
{
    public class EfKitapRepository : GenericRepository<Kitap>, IKitapDal
    {
        public EfKitapRepository(KutuphaneDbContext context) : base(context)
        {
        }
    }
}
