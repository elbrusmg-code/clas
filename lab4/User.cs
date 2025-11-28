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
            //get => _password;
            //set
            //{
            //    if (value.Length < 6)
            //    {
            //        Console.WriteLine("Password too shot ");
            //    }
            //    else
            //        _password = value;
            //}

            get => _password;
            set
            {
                if (value.Length < 6)
                {
                    Console.WriteLine("Password too shot ");
                    return;
                }
                
                _password = value;
                Console.WriteLine("Password set Successfuly");
                    
            }
        }

        public string Username { get; set; }
        private string _email;

        public void SetEmail(string email)
        {
            if (!email.Contains("@"))
            {
                Console.WriteLine("Invalid email address");
                return;
            }
            _email = email;
            Console.WriteLine("Email set successfully");
        }

        public string GetEmail()
        {
            return _email;
        }
    }
 
}
