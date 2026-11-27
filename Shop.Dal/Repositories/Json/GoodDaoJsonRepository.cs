using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class GoodDaoJsonRepository : JsonRepository<GoodDao>
    {
        public GoodDaoJsonRepository()
            : base("goods.json")
        {
        }
    }
}
