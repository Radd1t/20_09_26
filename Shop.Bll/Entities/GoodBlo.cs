using System;
using Core;

namespace Shop.Bll
{
    public class GoodBlo : IPrimary
    {
        private string _name;
        private string _code;

        public int Id { get; private set; }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Name должен содержать хотя бы один символ.");

                _name = value;
            }
        }

        public string Code
        {
            get { return _code; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Code должен содержать хотя бы один символ.");

                _code = value;
            }
        }

        public GoodBlo(int id, string name, string code)
        {
            Id = id;
            Name = name;
            Code = code;
        }
    }
}
