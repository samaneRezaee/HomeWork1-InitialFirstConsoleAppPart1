using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework1.task4
{
    public class GussWord
    {
        private string secretWord = "CSharp";
        private string inputWord;

        public GussWord() { }
        public string SecretWord { get { return secretWord; } }
        public string InputWord { get { return inputWord; } set { inputWord = value; } }

        public void StartGuss()
        {
            int tryCount = 0;
            bool guessIsCorrect = false;

            while (!guessIsCorrect)
            {
                Console.Write("Please guess a word (or insert '0' to end the game): ");
                inputWord = Console.ReadLine();
                tryCount++;

                if (inputWord == "0")
                {
                    Console.WriteLine("Game ended by user.");
                    return;
                }

                if (inputWord == secretWord)
                {
                    guessIsCorrect = true;
                }
                else
                {
                    Console.WriteLine("Try again...");
                }
            }

            Console.WriteLine("Congratulations! You guessed the word correctly.");
            Console.WriteLine($"You tried {tryCount} times.");
        }
    }
}
