using System;
using Core;

namespace Shop.Bll
{
    public class ClientBlo : IPrimary
    {
        private string _firstName;
        private string _lastName;
        private DateTime _birthday;

        public int Id { get; private set; }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("FirstName должен содержать хотя бы один символ.");

                _firstName = value;
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("LastName должен содержать хотя бы один символ.");

                _lastName = value;
            }
        }

        // Ограничений нет
        public string Patronymic { get; set; }

        // Непустое значение: default(DateTime) (01.01.0001) считается "пустым"
        public DateTime Birthday
        {
            get { return _birthday; }
            set
            {
                if (value == default(DateTime))
                    throw new ArgumentException("Birthday должен иметь непустое значение.");

                _birthday = value;
            }
        }

        public ClientBlo(int id, string firstName, string lastName)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Patronymic = string.Empty;
            Birthday = new DateTime(1900, 1, 1);   // значение по умолчанию
        }
    }
}
