using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAcount
{
    internal class ElMacho : Account
    { 
        public ElMacho()
            : base(1,"Macho",int.MaxValue,"123")
        {
        }
        public override string info()
        {
            //todo: print that this is el macho
            return $"1,Macho,{AmountOfPessos},123";


        }
    }
}
