using System.Collections.Generic;
using System.Linq;
using Core;
using Shop.Dal.Entities;

namespace Shop.Bll.Services
{
    /// <summary>
    /// Бизнес-операции над клиентами.
    /// </summary>
    public interface IClientService
    {
        IReadOnlyList<ClientBlo> GetAll();

        /// <returns>Клиент или null, если не найден.</returns>
        ClientBlo GetById(int id);

        /// <returns>Созданный клиент с присвоенным Id.</returns>
        ClientBlo Add(ClientBlo client);

        void Update(ClientBlo client);

        /// <returns>true, если клиент был удалён; false, если не найден.</returns>
        bool Delete(int id);
    }

    public class ClientService : IClientService
    {
        private static readonly object Sync = new object();

        private readonly IRepository<ClientDao> _repository;

        public ClientService(IRepository<ClientDao> repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<ClientBlo> GetAll()
        {
            lock (Sync)
            {
                return _repository.ReadAll().Select(ToBlo).ToList();
            }
        }

        public ClientBlo GetById(int id)
        {
            lock (Sync)
            {
                ClientDao dao = _repository.Read(id);
                return dao == null ? null : ToBlo(dao);
            }
        }

        public ClientBlo Add(ClientBlo client)
        {
            lock (Sync)
            {
                int nextId = _repository.ReadAll()
                    .Select(x => x.Id)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                _repository.Create(ToDao(nextId, client));

                return new ClientBlo(nextId, client.FirstName, client.LastName)
                {
                    Patronymic = client.Patronymic,
                    Birthday = client.Birthday
                };
            }
        }

        public void Update(ClientBlo client)
        {
            lock (Sync)
            {
                _repository.Update(ToDao(client.Id, client));
            }
        }

        public bool Delete(int id)
        {
            lock (Sync)
            {
                if (_repository.Read(id) == null)
                    return false;

                _repository.Delete(id);
                return true;
            }
        }

        // В DAL поля называются иначе: Name/Surname/BirthDate
        private static ClientBlo ToBlo(ClientDao dao)
        {
            return new ClientBlo(dao.Id, dao.Name, dao.Surname)
            {
                Patronymic = dao.Patronymic,
                Birthday = dao.BirthDate
            };
        }

        private static ClientDao ToDao(int id, ClientBlo client)
        {
            return new ClientDao(
                id,
                client.FirstName,
                client.LastName,
                client.Patronymic,
                client.Birthday);
        }
    }
}
