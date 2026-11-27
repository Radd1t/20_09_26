using Core;
using Shop.Dal.Context;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ClientDaoDataBaseRepository : DbRepository<ClientDao>
    {
        public ClientDaoDataBaseRepository(ShopEntityContext context)
            : base(context)
        {
        }
    }
}
