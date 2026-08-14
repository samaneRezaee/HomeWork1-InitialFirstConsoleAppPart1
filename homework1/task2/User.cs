using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework1.task2
{
    public class User
    {
        private string _name;
        private int _age;

        public User() { }

        public string Name { get { return _name; } set { _name = value; } }
        public int Age { get { return _age; } set { _age = value; } }

        public void GetUserInfo()
        {
            Console.WriteLine("Please enter your name: ");
            _name = Console.ReadLine();
            Console.WriteLine("Please enter your age: ");
            _age = int.Parse(Console.ReadLine());
        }

        public void PrintUser()
        {
            Console.WriteLine($"Your name is {_name}\nYou are {_age} years old.");
        }

    }
}
