using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples_WithLSP
{
    public abstract class Bird
    {
        public abstract void Move();
    }
    
    public interface IFlyable
    {
        void Fly();
    }
    class Sparrow : Bird, IFlyable
    {
        public override void Move()
        {
            Console.WriteLine("Sparrow is moving.");
        }
        public void Fly()
        {
            Console.WriteLine("Sparrow is flying.");
        }
    }
    class Ostrich : Bird
    {
        public override void Move()
        {
            Console.WriteLine("Ostrich is running.");
        }
    }

    class Program
    {
        static void Main()
        {
            Bird mySparrow = new Sparrow();
            mySparrow.Move();
            

            Bird myOstrich = new Ostrich();
            myOstrich.Move();


        }
            
    }

}
