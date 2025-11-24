using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Product
    {
        private int _stock;

        public int Stock
        {
            get => _stock;
           set => _stock = value;
        }
        public void AddStock(int amount)
        {
            Stock += amount;
        }

        public void Sell(int amount)
        {
            if (amount > Stock)
            {
                Console.WriteLine("Not enough stock");
            }
            else
            {
                Stock =- amount;
            }
        }
        

    }
}
