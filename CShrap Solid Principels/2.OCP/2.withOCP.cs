using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Open/Closed Principle (OCP) states that software entities (classes, modules, functions, etc.)
// should be open for extension but closed for modification.
// In this example, we demonstrate OCP by using interfaces and polymorphism to handle different payment methods
// without modifying existing code when adding new payment methods.

namespace CShrap_Solid_PrincipelsOCP
{
    class paymentprocessor
    {
      interface IPaymentMethod
        {
            void Pay(decimal amount);

        }
        class CreditCardPayment : IPaymentMethod
        {
            public void Pay(decimal amount)
            {
                Console.WriteLine($"Processing credit card payment of {amount}");
            }
        }
        class PayPalPayment : IPaymentMethod
        {
            public void Pay(decimal amount)
            {
                Console.WriteLine($"Processing PayPal payment of {amount}");
            }
        }
       
       static void Main()
        {
            paymentprocessor processor = new paymentprocessor();
            IPaymentMethod creditCardPayment = new CreditCardPayment();
            IPaymentMethod payPalPayment = new PayPalPayment();
            creditCardPayment.Pay(100);
            payPalPayment.Pay(200);

        }
    }
}

