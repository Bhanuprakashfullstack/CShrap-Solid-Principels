using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CShrap_Solid_PrincipelswithISP
{
    public interface IWorkable
    {
        void Work();
    }
    public interface IFeedable
    {
        void Eat();
    }
    public class Robot : IWorkable
    {
        public void Work()
        {
            Console.WriteLine("Robot is working.");
        }
    }
    public class Human : IWorkable, IFeedable
    {
        public void Work()
        {
            Console.WriteLine("Human is working.");
        }
        public void Eat()
        {
            Console.WriteLine("Human is eating.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            IWorkable myRobot = new Robot();
            myRobot.Work();
            IWorkable myHumanWorker = new Human();
            myHumanWorker.Work();
            IFeedable myHumanFeeder = new Human();
            myHumanFeeder.Eat();
        }
    }
}
