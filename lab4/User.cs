using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class User
    {
        private string _password;

        public string Password
        {
            get => _password;
            set
            {
                if (value.Length < 6)
                {
                    Console.WriteLine("Password too shot ");
                }
                else
                    _password = value;
            }
        }
    }
 
}
