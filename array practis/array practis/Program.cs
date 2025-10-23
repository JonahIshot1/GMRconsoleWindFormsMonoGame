//make a function witch acepts an array and finds the largest value 
using System.Reflection.Metadata.Ecma335;

namespace array_practis
{
    internal class Program
    {
        static int BigestNum (int[] NumString)
        {  
            int BigestNum = 0;
            int NumChar = NumString.Length;
            for(int i = 0; i < NumChar; i++)
            {
                if (NumString[i] > BigestNum)
                {
                    BigestNum = NumString[i];
                }
            }
            return BigestNum;
        }

        static int SmallestNum(int[] NumString)
        {
            int smallestNum = 9;
            int NumChar = NumString.Length;
            for (int i = 0; i < NumChar; i++)
            {
                if (NumString[i] < smallestNum)
                {
                    smallestNum = NumString[i];
                }
            }
            return smallestNum;
        }
        static bool isValidNum(string meNumberes)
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
            if (num == NumOfChars)
            {
                return true;
            }
            return false;
        }
        static bool hakopIsValidNumber(string meNumberes)
        {
            int result;
            return int.TryParse(meNumberes, out result);
        }
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Magenta;
            bool AreNumsGood = true;
            Console.WriteLine("how Many Numbers do u want in the aray");
            string NumOfNums = Console.ReadLine();
            AreNumsGood = int.TryParse(NumOfNums, out int amountOfNums);
            if (AreNumsGood == false)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR (Not a valid Number)");
                return;
            }  
            Random rand = new Random();

            //int amountOfNums = int.Parse(NumOfNums);
            int[] Numeres = new int[amountOfNums];
            for (int i=0; i < amountOfNums; i++)

            {
                Numeres[i] = rand.Next(0,10);  
            }
            for (int i = 0; i < amountOfNums; i++)
            {
                Console.Write(Numeres[i]);
            }
            Console.WriteLine();  
            int FinalNum = SmallestNum(Numeres);
            int FinalNum2 = BigestNum(Numeres);
            Console.WriteLine($"the smallest Num is {FinalNum}");
            Console.WriteLine($"the bigest Num is {FinalNum2}");

        }
    }
}