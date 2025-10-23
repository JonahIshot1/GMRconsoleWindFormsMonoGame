//array of strings start at d an daceapt stuf to add to the list add it to array 
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;


namespace shoping_list
{
    internal class Program
    {
        /*
         * Make one item class
         *  have mane, 
         * Make shoping list class
         * array of items
         * be able to add items and remove them too
         * for it to say how many items are in the list
         * 
         */
        static void printList () 
        {

        }
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            //List<string> list = new List<string>();
            string[] list = new string[0];

            ShoppingList shoppingList = new ShoppingList();

            while (true)    
            {
                Console.WriteLine("if would you like to add something to the list type it in. ");
                Console.WriteLine("if you want to remove some thing type \"X\"and then put a space before what you want to remove. "); 
                Console.WriteLine("if you want a total amount of things in the list write \"AMOUNT\" ");
                Console.WriteLine();

                string Line = Console.ReadLine();

                string MainLine = Line.ToUpper();
                if (MainLine=="")
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("ERROR please add a valid item");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    continue;
                }
                if (Line.Length !< 3 && MainLine[0] != 'X' && MainLine[1] != ' ')
                {
                    MainLine = MainLine.Trim();
                }

                Item item = new Item(MainLine, 1);
                if (MainLine == "AMOUNT")
                {
                    Console.WriteLine($"the amount of items in your list is {shoppingList.getCount()}");
                    Console.WriteLine();
                }
                else if (MainLine[0] == 'X' && MainLine[1] == ' ')
                {
                    shoppingList.RemoveItem(item);
                }

                else  if (MainLine != "AMOUNT")
                {
                    shoppingList.AddItem(item);

                }
                Console.Write("the items in your list are: ");
                int length6 = shoppingList.getList().Length;
                for(int i = 0; i < length6; i++)
                {
                    Console.Write($"{shoppingList.getList()[i]} ");
                }
                Console.WriteLine();
            }
        }
    }
}