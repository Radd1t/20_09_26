using Core;
using Shop.Dal.Context;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class GoodDaoDataBaseRepository : DbRepository<GoodDao>
    {
        public GoodDaoDataBaseRepository(ShopEntityContext context)
            : base(context)
        {
        }
    }
}
