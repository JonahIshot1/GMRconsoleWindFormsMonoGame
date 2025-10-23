namespace SelctionSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] imputAray = new int[6] { 7,6,5,4,3,2 };
            for (int i = 0; i < imputAray.Length; i++)
            {
                Console.Write(imputAray[i]);
                if (i + 1 == imputAray.Length)
                {
                    Console.WriteLine(" ");
                }
            }
            for(int i =0; i < imputAray.Length;i++)
            {
                int smallestNum=imputAray[i];
                int smallestNumPos=0;
               for(int j =1; j < imputAray.Length;j++)
                {
                    if(j == 0) { j = i; }
                    if (imputAray[j-1] > imputAray[j])
                    {
                        smallestNum = imputAray[j];
                        smallestNumPos = j;
                    }
                    if(j== imputAray.Length-1)
                    {
                        int tempnum = imputAray[i];
                        imputAray[i] = smallestNum;
                        imputAray[smallestNumPos] = tempnum;
                    }


                }
            }
            for (int i = 0; i < imputAray.Length; i++)
            {
                Console.Write(imputAray[i]);
                if (i + 1 == imputAray.Length)
                {
                    Console.WriteLine(" ");
                }
            }

        }
    }
}
