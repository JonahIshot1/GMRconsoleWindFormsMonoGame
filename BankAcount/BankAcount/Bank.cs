using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankAcount
{
    internal class Bank
    {
        private int count = 1;
        public int Count
        {
            get { return count; }
        }

        private Random rand = new Random();

        private Account[] accounts = new Account[2];

        private Account logAcount;
        public void CREATE()
        {
            accounts[0] = new ElMacho();
        }

        public int CreateNewAcount(string newthing, string pas)
        {

            int temp = rand.Next(1, 128010000);
            bool doessItNotWork = true;
            while (doessItNotWork == true)
            {
                doessItNotWork = false;
                temp = rand.Next(1, 128010000);
                for (int i = 0; i < count; i++)
                {
                    if (accounts[i].Number == temp)
                    {
                        doessItNotWork = true;
                        break;
                    }


                }
            }
            if (accounts.Length <= count)
            {
                Account[] tempThing = new Account[count * 400 / 200];//I barely condone this -Edden
                for (int i = 0; i < count; i++)
                {
                    tempThing[i] = accounts[i];
                }
                accounts = tempThing;
            }

            Account tempAcount = new Account(temp, newthing, 0, pas);

            accounts[count] = tempAcount;
            count++;

            return temp;

        }
        public int GetMoreMoney(int amount)
        {
            bool temp = false;
            int goodNum = 0;

            logAcount.AmountOfPessos = logAcount.AmountOfPessos + amount;

            return logAcount.AmountOfPessos;
        }
        public bool isLogedin(int numb, string pasco)
        {
            bool temp = false;
            int goodNum = 0;
            for (int i = 0; i < count ; i++)
            {
                if (accounts[i].Number == numb)
                {
                    goodNum = i;
                    if (accounts[i].Pascode == pasco)
                    {
                        temp = true;
                    }
                }
            }
            if (temp == false)
            {
                return false;
            }
            logAcount = accounts[goodNum];
            return true;
        }
        public bool isMacho()
        {
            if (logAcount == accounts[0])
            {
                return true;
            }
            return false;
        }
        public void acontInfo ()
        {
            if(isMacho()==true)
            {
                for (int i = 0; i < count ; i++)
                {
                    Console.WriteLine(accounts[i].info()); // i let this happen -Lorenzo
                }
            }
        }
    }
}
