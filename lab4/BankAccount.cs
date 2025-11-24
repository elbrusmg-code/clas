using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class BankAccount
    {
        private int _balanced;

        public void Deposite(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Mebleg 0 ola bilmez");
                return;
            }
            _balanced += amount;
        }

        public int GetBalanced()
        {
            return _balanced;
        }
    }
}
