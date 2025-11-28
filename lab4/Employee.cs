using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Employee
    {
        public string Name { get; set; }

        public string Position { get; set; }

        private decimal _salary;

        public decimal GetSalary()
        {
            return _salary;

         

        }
        public void SetSalary( decimal amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Menfi maas olmaz");
                return;
            }
            _salary = amount;
            Console.WriteLine($"Salary set to {amount}");
        }
    }
}
