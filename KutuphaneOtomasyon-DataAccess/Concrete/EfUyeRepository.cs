using KutuphaneOtomasyon_DataAccess.Abstract;
using KutuphaneOtomasyon_DataAccess.Context;
using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_DataAccess.Concrete
{
    public class EfUyeRepository : GenericRepository<Uye>, IUyeDal
    {
        public EfUyeRepository(KutuphaneDbContext context) : base(context)
        {
        }
    }
}
