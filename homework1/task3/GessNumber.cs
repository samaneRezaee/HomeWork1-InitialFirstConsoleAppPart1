using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace homework1.task3
{
    public class GessNumber
    {
        private const int result = 6;
        private int inputNumber;
        public GessNumber() { }
        public int InputNumber
        {
            get { return inputNumber; }
            set { inputNumber = value; }
        }


        //to take user's gess

        private void takeNumber()
        {
            Console.WriteLine("Enter a number between 1 to 10: ");
            inputNumber = int.Parse(Console.ReadLine());
        }

        //to check input is equel by result
        public void gessNum()
        {

            while (true)
            {

                for (int i = 1; i <= 5; i++)
                {
                    takeNumber();

                    if (inputNumber == result)
                    {
                        Console.WriteLine("Congratulation! you enter the correct number.");
                        return;
                    }
                }

                Console.WriteLine("You lost!!!");
                break;//while loop

            }
        }


    }
}
