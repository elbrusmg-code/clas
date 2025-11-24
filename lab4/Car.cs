using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Car
    {
        public string Mod { get; set; }
        public int MaxSpeed { get; set; }

        public void Details ()
        {
            Console.WriteLine($"Model :{Mod}, Sureti: {MaxSpeed} km/h");
        }
    }
}
