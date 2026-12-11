using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DefaultInterfaceMethod
{
    internal class Motorcycle : IVehicle
    {
        public string Model { get; }

        public Motorcycle(string model)
        {
            Model = model;
        }
        public void Start() => Console.WriteLine($"{Model} motorcycle started engine...");

        public void Stop() => Console.WriteLine("Motorcycle Stopped !");
    }
}
