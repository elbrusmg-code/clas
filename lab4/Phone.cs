using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Phone
    {
        
        public string PhoneModel { get; set; }

        public int Battery { get; private set; }

        public Phone (string phoneModel, int battery )
        {
            PhoneModel = phoneModel;
            Battery = battery;
        }

        public void DeckraseBatt(int amount)
        {
            Battery -= amount;
            if (Battery < 0) 
                Battery = 0;

            Console.WriteLine($" Phone Model : {PhoneModel} Battery decreased by amount {amount}. current {Battery} %");
        }
    }
}
