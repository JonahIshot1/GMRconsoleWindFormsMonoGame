using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace MathOnArray
{
    internal class Program
    {
        //ask the user for an array length
        //ask them to fill the array with their numbers
        //ask them either to sum the numbers, subtract the numbers, multiply 
        //return the number
        //error checking too

        //BONUS: ASK for the start and end index for the amount of numbers you want to do the operation on
        // ARRAY {5,  6, 7} add 0 1 : should add 5  and 6 not 7.

        static bool isValidNumber(string number)
        {
            int Checks = 0;
            bool IsNumChanged = false;
            if (number == "")
            {
                return false;
            }
            if (number[0] == '-')
            {
                string ModNum = number.Substring(1);
                IsNumChanged = true;
            }
            else
            {
                string ModNum = number;
                    // im here
            }
            for (int i = 0 ; i < number.Length; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (number[i] == j + '0')
                    {
                        Checks++;
                    }
                }
            }
            if (Checks == number.Length)
            {
                return true;
            }
            return false;
        }
        static string CheckSymbol(string Operation)
        {
            if (Operation == "x")
            {
                return "x";
            }
            if (Operation == "-")
            {
                return "-";
            }
            if (Operation == "+")
            {
                return "+";
            }
            if (Operation == "/")
            {
                return "/";
            }
            else
            {
                return "l";
            }


        }
        static int Adition(int[] Number)
        {   int TotalNums = 0;  
            int amountOfSlots = Number.Length;
            for (int i = 0; i < amountOfSlots; i++ )
            {
                TotalNums = TotalNums + Number[i];
            }
            return TotalNums;
        }
        static int Multiplacation (int[] Number)
        {
            int TotalNums = 1;
            int amountOfSlots = Number.Length;
            for (int i = 0; i < amountOfSlots; i++)
            {
                TotalNums = TotalNums * Number[i];
            }
            return TotalNums;
        }
        static int subtraction (int[] Number)
        {
            int TotalNums = 0;
            int amountOfSlots = Number.Length;
            for (int i = 0; i < amountOfSlots; i=i+2)
            {
                TotalNums = TotalNums + Number[i];
            }
            for (int i = 1; i < amountOfSlots; i = i + 2)
            {
                TotalNums = TotalNums - Number[i];
            }
            return TotalNums;
        }
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("What is the array length?");
            string nun = Console.ReadLine();
            bool isNumvalid = isValidNumber(nun);
            if (isNumvalid == false)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR (not a valid number)");
                return;
            }
            int hello = int.Parse(nun); 
            int[] Numberss = new int[hello];
            for (int i = 0; i < hello; i++)
            {
                Console.Write($"writre number {1+i} ");
                string TempString = Console.ReadLine();
                if (isValidNumber(TempString) == false)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR (not a valid number)");
                    return;
                }
                
                Numberss[i] = int.Parse(TempString);
            }
            Console.Write("Which operation would you like ");
            string Operation = Console.ReadLine();
            string result = CheckSymbol(Operation);
            if (result == "l")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR (not a valid symbol)");
            }
            int awnser = 0;
            if (result == "+")
            {
                awnser = Adition(Numberss);
            }
            if (result == "x")
            {
                awnser = Multiplacation(Numberss);
            }
            if (result == "-")
            {
                awnser = subtraction(Numberss);
            }
            Console.WriteLine($"The Awnser is {awnser}");

        }
    }
}