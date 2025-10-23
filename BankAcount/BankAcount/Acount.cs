using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BankAcount
{
    internal class Account
    {
        private int number;
        public int Number
        {
            get { return number; }
            set { number = value; }
        }

        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        private int amountOfPessos;
        public int AmountOfPessos
        {
            get { return amountOfPessos; }
            set { amountOfPessos = value; }
        }
        private string pascode;
        public string Pascode
        {
            get { return pascode; }
            set { pascode = value; }
        }
        public virtual string info()
        {
            return $"name:{name},acount number:{number},pasocde:{pascode},amount:{amountOfPessos}";
        }
        public Account( int number, string name, int amountOfPessos,string pascode)
        {
            this.number = number;
            this.name = name;
            this.amountOfPessos = amountOfPessos;
            this.pascode = pascode;
        }
    }
}
