using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ShopDaoJsonRepository : JsonRepository<ShopDao>
    {
        public ShopDaoJsonRepository()
            : base("shops.json")
        {
        }
    }
}
