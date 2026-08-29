using homework1.task1;
using homework1.task2;
using homework1.task3;
using homework1.task4;
using homework1.task5;

internal class Program
{
    private static void Main(string[] args)
    {
        //task1
        Console.WriteLine("*************task1\n");

        DefineVariable defineVariable = new DefineVariable();

        Console.WriteLine($"The age is: {defineVariable.Age}");

        Console.WriteLine(defineVariable.WellcomeMessage);

        Console.WriteLine();

        //task2
        Console.WriteLine("*************task2\n");

        User user = new User();

        user.GetUserInfo();

        user.PrintUser();

        Console.WriteLine();

        //task3
        Console.WriteLine("*************task3\n");

        GuessNumber guessNumber = new GuessNumber();
        guessNumber.GuessNum();


        //task4
        Console.WriteLine("*************task4\n");
        GuessWord guessWord = new GuessWord();
        guessWord.StartGuss();

        //task5
        Console.WriteLine("*************task5\n");
        OddNumber oddNumber = new OddNumber();
        oddNumber.FindOddNumber(oddNumber.TakeInputNum());



    }
}