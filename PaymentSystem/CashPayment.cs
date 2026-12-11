using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.PaymentSystem
{
    internal class CashPayment : PaymentMethod
    {
        public CashPayment(decimal amount):base(amount)
        {
        }

        public override void Pay()
        {
            Console.WriteLine($"Paying {Amount} In Cash");
        }
    }
}
