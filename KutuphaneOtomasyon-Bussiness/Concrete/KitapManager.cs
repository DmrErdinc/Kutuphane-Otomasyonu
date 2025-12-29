using KutuphaneOtomasyon_Bussiness.Abstract;
using KutuphaneOtomasyon_DataAccess.Abstract;
using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_Bussiness.Concrete
{
    public class KitapManager : GenericManager<Kitap>, IKitapService
    {
        private readonly IKitapDal _kitapDal;

        public KitapManager(IGenericDal<Kitap> genericDal, IKitapDal kitapDal) : base(genericDal)
        {
            _kitapDal = kitapDal;
        }
    }
}
