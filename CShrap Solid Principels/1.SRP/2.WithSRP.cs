using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


// Single Responsibility Principle (SRP) applied
// Each class has a single responsibility, making the code more modular and easier to maintain.
/*Every class in this code has a single responsibility:
 * 
 */




namespace CShrap_SolidwithSRP
{


    }
    public class Headchef
    {
        public void CookFood()
        {
            Console.WriteLine("Head chef is cooking food");
           

        }
    }

    class Accountant
    {
        public void ManageAccounts()
        {
            Console.WriteLine("Accountant is managing accounts");
        }
    }

    class Waiter
    {
        public void ServeFood()
        {
            Console.WriteLine("Waiter is serving food");
        }
    }

    class Cleaner
    {
        public void CleanRestaurant()
        {
            Console.WriteLine("Cleaner is cleaning the restaurant");
        }
    }
    class Customer
    {
        public void EatFood()
        {
            Console.WriteLine("Customer is eating food");
        }
    }
    class RestaurantName
    {
        public static String GetRestaurantName()
        {
            return "Andhra spice restaurant";
        }
    }
    class amountDetails
    {
        public static double GetTotalAmount(double foodCost, double tax, double tip)
        {
            return foodCost + tax + tip;
        }
    }
    class Restaurant
    {
        public static void Main()
        {
            Headchef headchef = new Headchef();
            Accountant accountant = new Accountant();
            Waiter waiter = new Waiter();
            Cleaner cleaner = new Cleaner();
            Customer customer = new Customer();

            headchef.CookFood();
            accountant.ManageAccounts();
            waiter.ServeFood();
            cleaner.CleanRestaurant();
            customer.EatFood();


            string restaurantName = RestaurantName.GetRestaurantName();
            Console.WriteLine("Welcome to " + restaurantName);


            double totalAmount = amountDetails.GetTotalAmount(100.0, 10.0, 5.0);
            Console.WriteLine(totalAmount);




        }
    }

