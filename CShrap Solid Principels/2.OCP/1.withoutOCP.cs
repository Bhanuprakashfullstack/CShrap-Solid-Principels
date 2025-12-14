using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CShrap_Solid_PrincipelswithoutOCP
{
     class paymentProcessor
    {
        public void ProcessPayment(string paymentType)
        {
            if (paymentType == "CreditCard")
            {
                // Process credit card payment
                Console.WriteLine("Processing credit card payment...");
            }
            else if (paymentType == "PayPal")
            {
                // Process PayPal payment
                Console.WriteLine("Processing PayPal payment...");
            }
            else if (paymentType == "BankTransfer")
            {
                // Process bank transfer payment
                Console.WriteLine("Processing bank transfer payment...");
            }
            else
            {
                throw new NotSupportedException("Payment type not supported.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            paymentProcessor processor = new paymentProcessor();
            // Process different types of payments
            processor.ProcessPayment("CreditCard");
            processor.ProcessPayment("PayPal");
            processor.ProcessPayment("BankTransfer");
            // If we want to add a new payment type, we have to modify the existing class,
            // which violates the Open/Closed Principle.
        }
    }
}
