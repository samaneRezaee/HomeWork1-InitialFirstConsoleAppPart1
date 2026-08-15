using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework1.task5
{
    public class OddNumber
    {
        private int _number;

        public OddNumber() { }
        public OddNumber(int number) { _number = number; }

        public int Number { get { return _number; } set { _number = value; } }

        public int TakeInputNum()
        {
            Console.WriteLine("Please enter a number (positive and greater than 1): ");

            bool validInput = false;

            while (!validInput)
            {
                try
                {
                    _number = Convert.ToInt32(Console.ReadLine());
                    if (_number > 1)
                    {
                        validInput = true;
                    }
                    else
                    {
                        Console.WriteLine("The input is invalid! Please enter a number greater than 1: ");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("The input is rong! Please enter a valid integer number: "); 
                }
                catch (OverflowException)
                {
                    Console.WriteLine("The number is too big! Please enter smaller integer:  ");
                }

            }

            return _number;
        }
        public void FindOddNumber(int validNum)
        {
            int sum = 0;

            for (int i = 1; i <= _number; i++)
            {
                if (i % 2 != 0)
                    sum = sum + i;
            }
            Console.WriteLine($"The sum of odd numbers between 1 to {validNum} is :{sum}");
        }
    }
}
