using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Stutends
    {
       private string _name;
        private int _age;

        public string Name
        {
            get => _name; 
            set => _name = value;
        }

        public int Age
        {
            get => _age;
            set { if (value > 18) throw new Exception()
                        ; _age = value;}
        }
    }
}
