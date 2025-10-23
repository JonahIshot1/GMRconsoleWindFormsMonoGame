using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace String_in_arrays
{
    internal class Program
    {
        static string removeChar(string Sentince, char badBoyChar)
        {
            StringBuilder betterString = new StringBuilder();
            for (int i = 0; i < Sentince.Length; i++)
            {
                char TempChar = Sentince[i];
                if (TempChar == badBoyChar)
                {
                    return betterString.ToString();
                }
                betterString.Append(TempChar);
            }
            return betterString.ToString();
        }
        static string RemovePreifix(string MeSententia)
        {
            string Awnser = MeSententia;
            int length = MeSententia.Length;
            if (MeSententia[length - 1] == '.')
            {
                Awnser = removeChar(MeSententia, '.');
            }

            if (MeSententia[length - 1] == '?')
            {
                Awnser = removeChar(MeSententia, '?');
            }

            if (MeSententia[length - 1] == '!')
            {
                Awnser = removeChar(MeSententia, '!');
            }
            return Awnser;
        }
        static bool isParseable(string words)
        {
            int length = words.Length;
            int checker = 0;

            for (int i = 0; i < length; i++)
            {
                for (int l = 0; l < 10; l++)
                {
                    if (words[i] == '0' + l)
                    {
                        checker++;

                    }
                }
            }
            if (checker == length)
            {
                return true;
            }
            return false;

        }
        static string[] MakeStringArray(string sentence)
        {
            int length = sentence.Length;
            int Spaces = 1;

            //for (int i = 0; i < length; i++)
            //{
            //    if (sentence[i] == ' ')
            //    {
            //        Spaces++;

            //    }
            //}

            List<string> listOfWord = new List<string>();
            

            int currentSlot = 0;
            string temp = "";
            for (int i = 0; i < length; i++)
            {
                if (sentence[i] != ' ')
                {
                    temp += sentence[i];
                }
                else
                {

                    listOfWord.Add(temp);
                    temp = "";
                    currentSlot++;
                }
            }
            if (temp != "")
            {
                listOfWord.Add( temp);
            }
                return listOfWord.ToArray();


        }
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.BackgroundColor = ConsoleColor.Black;


           
            //  i like pigs.
            Console.Write("Put in sentence  ");
            string Sentence = Console.ReadLine();
            Sentence = Sentence.Trim();
            string betterSentence = RemovePreifix(Sentence);
            Console.WriteLine("how many letters do you want in your word");
            string numOFLetters = Console.ReadLine();
            bool isVallid = isParseable(numOFLetters);
            if (isVallid == false)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error (Not a valid number)");
                return;
            }
            int NumOfLetters = int.Parse(numOFLetters);
            string[] WordArray = MakeStringArray(betterSentence);
            int NumOfWords = WordArray.Length;

            Console.Write($"the numbers with {NumOfLetters} letters are ");
            int checks = 0;
            for (int i = 0; i < NumOfWords; i++)
            {
                if (WordArray[i].Length == NumOfLetters)
                {
                    Console.Write($"{WordArray[i]}  ");
                    checks++;

                }
            }
            if (checks == 0)
            {
                Console.Write($" (No valid words) ");
            }
            







        }
    }
}