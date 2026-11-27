using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ClientDaoJsonRepository : JsonRepository<ClientDao>
    {
        public ClientDaoJsonRepository()
            : base("clients.json")
        {
        }
    }
}
