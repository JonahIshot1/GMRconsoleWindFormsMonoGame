using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace caluclater
{
    internal class Program
    {
        static string Caluclate(int leftNum, int rightNum, string operation)
        {
            int Awnser = 0;

            if (operation == "x")
            {
                Awnser = leftNum * rightNum;
            }
            else if (operation == "/")
            {
                if (rightNum == 0)
                {
                    return "y";
                }
                Awnser = leftNum / rightNum;
            }
            else if (operation == "+")
            {
                Awnser = leftNum + rightNum;
            }
            else if (operation == "-")
            {
                Awnser = leftNum - rightNum;
            }
            else
            {
                return "x";
            }

            return $"{leftNum} {operation} {rightNum} = {Awnser} ";
        }

        static bool isValidNum (string meNumberes)
        {
            int num = 0;

            int NumOfChars = meNumberes.Length;
            for (int i = 0; i < NumOfChars; i++)
            {
                for (int l = 0; l < 10; l++)
                {
                    if (meNumberes[i] == l + '0')
                    {
                        num++;
                    }
                }

            }
            if(num==NumOfChars)
            {
                return true;
            }
            return false;
        }

        //review askey chars
        static void RunCalculator()
        {
            isValidNum("49");
            int firstNum = 0;
            int secodndNum = 0;
            Console.ForegroundColor = ConsoleColor.Green;
            string num1 = WriteQuestion("Enter First Number: ");
            string num2 = WriteQuestion("Enter Second Number: ");
            if (num1 == "false")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"error(not a valid number)");
                Console.ForegroundColor = ConsoleColor.White;
                return;
            }
            else
            {
                firstNum = int.Parse(num1);
            }

            if (num2 == "false")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"error(not a valid number)");
                Console.ForegroundColor = ConsoleColor.White;
                return;
            }
            else
            {
                secodndNum = int.Parse(num2);
            }
            string sybol = WriteSymbol("enter symbol: ");
            string equasian = Caluclate(firstNum, secodndNum, sybol);
            if (equasian == "x")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"error(Sybol does not exist)");
            }
            else if (equasian == "y")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"error(Cant divide By 0)");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"{equasian}");
            }
            Console.ForegroundColor = ConsoleColor.White;
        }
        static string PlayAgain()
        {
            Console.Write($"playagain? ");
            string YesOrNo = Console.ReadLine();
            bool isAwnsered = true;
            if (YesOrNo == "no")
            {

                return "false";
            }
            else if (YesOrNo == "yes")
            {
                return "true";
            }

            return "retry";


        }
        static string  WriteQuestion (string prompt)
        {
            Console.Write($"{prompt}");
            string CheckedNum = Console.ReadLine();
            if (isValidNum(CheckedNum) == true)
            {
                return (CheckedNum);
            }
            else if(isValidNum(CheckedNum) == false)
            {
                return "false";
            }
            return "true";

        }
        static string WriteSymbol(string prompt)
        {
          Console.Write($"{prompt}");
          return Console.ReadLine();
        }
        static void Main(string[] args)
        {
            bool playGame = true;
            string playyAgain = "retry";
            while (playGame== true)
            {
                playyAgain = "retry";
                RunCalculator();
                while(playyAgain == "retry")
                { 
                   playyAgain = PlayAgain();
                }
                if(playyAgain == "false")
                {
                    playGame = false;

                }
                

            }            






        }
    }
}