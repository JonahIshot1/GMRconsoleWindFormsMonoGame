//2 classes,no console write lines in the casses. dopostit money and with draw and transfer the money. can create an acooount can romove an acount.
//when you remove the acount the acount must have 0 dollars. barter whith any coniage . has an acount number that is used to tranfer money 
using System.Reflection;
using System.Runtime.InteropServices;

namespace BankAcount
{
    internal class Program
    {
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
        static void Main(string[] args)
        {
            Bank bank = new Bank();
            bank.CREATE();
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.WriteLine("if you would like to login type \" log \" ");
                Console.WriteLine("if you would like to create a acount type \" new \" ");
                string line = Console.ReadLine().ToLower().Trim();

                if (line == "new")
                {
                    string pascoe;
                    string name;
                    Console.WriteLine("what would you like the name of the acount to be");
                    name = Console.ReadLine();
                    Console.WriteLine("what would you like the pascode to be");
                    pascoe = Console.ReadLine();
                    int acontNum = bank.CreateNewAcount(name,pascoe);
                    Console.WriteLine($"Your acount number is {acontNum}");
                }
                else if (line == "log")
                {

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    bool loopys = false;
                    string pascoe;
                    Console.WriteLine("what is your account number");
                    string num2 = Console.ReadLine().ToLower().Trim();
                    bool isNumGood1 = isValidNum(num2);
                    if (isNumGood1 == false)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("ERROR (not a valid acount number)");
                        continue;
                    }
                    int namee = int.Parse(num2);
                    Console.WriteLine("what is your pascode");
                    pascoe = Console.ReadLine().ToLower().Trim();
                    bool l = bank.isLogedin(namee,pascoe);
                    if (l == false)
                    {

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("user name or pascode is incorrect");
                        continue;
                    }
                    while (loopys == false)
                    {


                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("if you would like to print pesos type \" more \" ");
                        Console.WriteLine("if you would like to log out type \" out \" ");
                        string Wordss = Console.ReadLine().ToLower().Trim();
                        if(Wordss == "info")
                        {
                            bank.acontInfo();
                        }
                        if (Wordss == "more")
                        {
                            Console.WriteLine("how many pesos do you want");
                            string num1 = Console.ReadLine().ToLower().Trim();
                            bool isNumGood = isValidNum(num1);
                            if (isNumGood == false)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("ERROR (not a valid amount)");
                            }
                            else
                            {
                               int goodNum = int.Parse(num1);
                               int total = bank.GetMoreMoney(goodNum);
                               Console.WriteLine($"your total is {total}");
                            }
                        }
                        if (Wordss == "out")
                        {
                            loopys = true;
                        }
                    }


                }                    
                


            }
        }
    }
}