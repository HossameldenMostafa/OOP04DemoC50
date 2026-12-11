using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.PaymentSystem
{
    internal class CreditCardPayment : PaymentMethod , IRefundable
    {
        public CreditCardPayment(decimal amount) : base(amount) { }

        public override void Pay()
        {
            Console.WriteLine($"Paying {Amount} With Credit Card");
        }

        public void Refund()
        {
            Console.WriteLine($"Refunding {Amount} to Credit Card");
        }
    }
}
