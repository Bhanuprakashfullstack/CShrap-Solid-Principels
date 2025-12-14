using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Liskov Substitution Principle (LSP) states that objects of a superclass should be replaceable
// with objects of its subclasses without affecting the correctness of the program.
// In this example, we demonstrate a violation of LSP by creating a subclass that
// does not adhere to the expected behavior of its superclass.
// For example, consider a staff class and a subclass called Intern that overrides a method
// in a way that breaks the expected behavior.


namespace CShrap_Solid_PrincipelswithoutLSP
{

    // Base class telling that all birds can fly
    // Derived class Ostrich cannot fly, violating LSP
    //child class breaks the behavior of parent class
    public class Bird
    {
        public virtual void Fly()
        {
            Console.WriteLine("Flying...");
        }
    }
    public class ostrich : Bird
    {
        public override void Fly()
        {
            throw new NotSupportedException("Ostriches cannot fly.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Bird myBird = new ostrich();
            myBird.Fly(); // This will throw an exception, violating LSP
        }
    }
}
