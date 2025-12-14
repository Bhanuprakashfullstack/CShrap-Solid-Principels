using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Interface Segregation Principle (ISP) states that no client should be forced to depend on methods it does not use.
//dont force a class to implement methods it doesn't need

namespace CShrap_Solid_PrincipelswithoutISP
{
     public interface Iworker
    {
        void Work();
        void Eat();
    }
    public class Robot: Iworker
    {
        public void Work()
        {
            Console.WriteLine("Robot is working.");
        }
        public void Eat()
        {
            // Robots do not eat, but we are forced to implement this method
            throw new NotImplementedException("Robots do not eat.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Iworker myRobot = new Robot();
            myRobot.Work();
            myRobot.Eat(); // This will throw an exception
        }
    }
}
