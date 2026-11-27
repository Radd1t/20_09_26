using System;
using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories
{
    public class ClientDaoFileRepository : FileRepository<ClientDao>
    {
        public ClientDaoFileRepository()
            : base("clients.txt")
        {
        }

        protected override string Serialize(ClientDao client)
        {
            return $"{client.Id}|{Field(client.Name)}|{Field(client.Surname)}|{Field(client.Patronymic)}|{client.BirthDate:yyyy-MM-dd}";
        }

        protected override bool TryDeserialize(string line, out ClientDao client)
        {
            client = null;

            string[] parts = line.Split('|');

            if (parts.Length != 5)
                return false;

            if (!int.TryParse(parts[0], out int id) || id <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(parts[1]) ||
                string.IsNullOrWhiteSpace(parts[2]) ||
                string.IsNullOrWhiteSpace(parts[3]))
                return false;

            if (!DateTime.TryParse(parts[4], out DateTime birthDate))
                return false;

            if (birthDate > DateTime.Today)
                return false;

            client = new ClientDao(id, parts[1], parts[2], parts[3], birthDate);
            return true;
        }
    }
}
