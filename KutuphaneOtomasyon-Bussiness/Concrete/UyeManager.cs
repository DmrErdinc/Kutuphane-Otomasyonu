using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_DataAccess.Abstract;
using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_Bussiness.Concrete
{
    public class UyeManager : GenericManager<Uye>, IUyeService
    {
        private readonly IUyeDal _uyeDal;

        public UyeManager(IGenericDal<Uye> genericDal, IUyeDal uyeDal) : base(genericDal)
        {
            _uyeDal = uyeDal;
        }
    }
}
