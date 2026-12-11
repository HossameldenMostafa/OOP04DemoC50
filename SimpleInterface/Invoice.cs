using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.SimpleInterface
{
    // Class : Interface -> Implement == Class Implement THis Interface
    // Class : Class -> Inheritance
    internal class Invoice : IPrintable
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public Invoice(int id , decimal amount)
        {
            Id = id;
            Amount = amount;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Invoice #{Id} - Amount : {Amount}");
        }
    }
}
