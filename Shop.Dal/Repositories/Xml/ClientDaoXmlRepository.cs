using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ClientDaoXmlRepository : XmlRepository<ClientDao>
    {
        public ClientDaoXmlRepository()
            : base("clients.xml")
        {
        }
    }
}
