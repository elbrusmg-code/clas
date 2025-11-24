using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Prod
    {
        private decimal _price;

        public decimal Price
        {

            get => _price;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Qiymet menfi ola bilmez");
                }
                else
                    _price = value;
            }
        }
    }
}
