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
        public decimal Balance
        { get {return _balanced;} } 

        public void Deposite(int amount)
        {
            //if (amount <= 0)
            //{
            //    Console.WriteLine("Mebleg 0 ola bilmez");
            //    return;
            //}
            //_balanced += amount;

            if (amount <= 0)
            {
                Console.WriteLine("Mebleg 0 ola bilmez");
                return;
            }
            _balanced += amount;
            Console.WriteLine($"Deposite {amount} Balance {Balance}");
        }

        public void Witraw(decimal amount)

        {
            if (amount < 0)
            {
                Console.WriteLine("Invalid");
                return;
            }

            if (amount > _balanced)
            {
                Console.WriteLine("Not enough balance");
                return;
            }
            _balanced -= (int) amount;
            Console.WriteLine($"Withdrawn: {amount}. Current balance: {_balanced}");





        }

        //public int GetBalanced()
        //{
        //    return _balanced;
        //}
    }
}
