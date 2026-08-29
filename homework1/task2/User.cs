

namespace homework1.task2
{
    public class User
    {
        private string? _name;
        private int _age;

        public User() { }

        public string? Name { get { return _name; } set { _name = value; } }
        public int Age { get { return _age; } set { _age = value; } }

        public void GetUserInfo()
        {

            string name;
            do
            {
                Console.WriteLine("Please enter your name: ");
                name = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(name) || !name.All(char.IsLetter));
            _name = name;


            Console.WriteLine("Please enter your age: ");
            int age;
            while (!int.TryParse(Console.ReadLine(), out age))
            {
                Console.WriteLine("Invalid input. Please enter a valid number:");
            }
            _age = age;
        }

        public void PrintUser()
        {
            Console.WriteLine($"Your name is {_name}\nYou are {_age} years old.");
        }

    }
}
