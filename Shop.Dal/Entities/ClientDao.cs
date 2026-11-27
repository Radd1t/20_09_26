using System;
using Core;

namespace Shop.Dal.Entities
{
    // Возраст (Age) здесь намеренно убран: это вычисляемое значение,
    // его не нужно хранить в файле. Ему место в бизнес-слое.
    public class ClientDao : IPrimary
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Patronymic { get; set; }
        public DateTime BirthDate { get; set; }

        public ClientDao()
        {
        }

        public ClientDao(
            int id,
            string name,
            string surname,
            string patronymic,
            DateTime birthDate)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Patronymic = patronymic;
            BirthDate = birthDate;
        }
    }
}
