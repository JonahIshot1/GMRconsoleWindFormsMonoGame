namespace madlibs
{
    internal class Program
    {



        static void Main(string[] args)
        {
            //int t = int.Parse(Console.ReadLine());
            //double d = 5.5;   
 
            Console.Write($"noun plural ");
            string savedText1 = Console.ReadLine();
            //char c = savedText1[0];

            Console.WriteLine("");

            Console.Write($"verb ending in ing ");
            string savedText2 = Console.ReadLine();


            Console.WriteLine("");

            Console.Write($"verb ");
            string savedText3 = Console.ReadLine();

            Console.WriteLine("");

            Console.Write($"adjective ");
            string savedText4 = Console.ReadLine();

            Console.Write($" i like to eat {savedText1}, while {savedText2}.");
            Console.WriteLine($"i perefer to {savedText3} becasue {savedText3}ing is {savedText4}. ");



        }
    }
}