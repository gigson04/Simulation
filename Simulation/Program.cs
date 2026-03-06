using System;
using System.Threading;

namespace Simulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(0);
            Thread.Sleep(2000);  // Mag hihintay ng 2 seconds

            Console.WriteLine(2);
            Thread.Sleep(7000);  // 7 seconds

            Console.WriteLine(4);
            Thread.Sleep(10000); // tas 10 seconds

            Console.WriteLine(8);
        }
    }
}
