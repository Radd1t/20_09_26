using Core;
using Shop.Dal.Context;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ShopDaoDataBaseRepository : DbRepository<ShopDao>
    {
        public ShopDaoDataBaseRepository(ShopEntityContext context)
            : base(context)
        {
        }
    }
}
