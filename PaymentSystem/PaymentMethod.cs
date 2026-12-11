using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.PaymentSystem
{
    internal abstract class PaymentMethod
    {
        public decimal Amount { get; set; }

        public PaymentMethod(decimal amount)
        {
            Amount = amount;
        }
        public abstract void Pay();

        public void PrintReceipt()
        {
            Console.WriteLine($"Receipt : {GetType().Name} Paid {Amount:C}");
        }
    }
}
