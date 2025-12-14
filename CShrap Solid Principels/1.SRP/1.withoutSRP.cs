using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solid_PrincipelswithoutSRP


// Violation of Single Responsibility Principle
// The REstaurant class has multiple responsibilities: managing chefs, accountants, waiters, cleaners, and customers.
// This makes the class harder to maintain and extend.
// Each responsibility should be separated into its own class.
// For example, we could have separate classes for Chef, Accountant, Waiter, Cleaner, and Customer.
// This would make the code more modular and easier to manage.
{
    class REstaurant
    {
        public void Headchef()
        {
            Console.WriteLine("Head chef is cooking food");
        }

        public void Accountant()
        {
            Console.WriteLine("Accountant is managing accounts");
        }

        public void Waiter()
        {
            Console.WriteLine("Waiter is serving food");
        }
        public void Cleaner()
        {
            Console.WriteLine("Cleaner is cleaning the restaurant");
        }

        public void customer()
        {
            Console.WriteLine("Customer is eating food");
        }

        public string restaurantname()
        {
            return "Andhra spice restaurant";
        }

        public void getallmethods()
        {
            Headchef();
            Accountant();
            Waiter();
            Cleaner();
            customer();
            Console.WriteLine("Restaurant Name: " + restaurantname());
        }


    }
    class Program
    {
        static void Main()
        {
            REstaurant rEstaurant = new REstaurant();
            rEstaurant.getallmethods();


            string REstaurantname = rEstaurant.restaurantname();
        }
    }

}
