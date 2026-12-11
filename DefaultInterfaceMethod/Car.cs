using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DefaultInterfaceMethod
{
    internal class Car : IVehicle
    {
        public string Model { get; set; }
        public Car(string model)
        {
            Model = model;
        }
        public void Start()
            => Console.WriteLine($"Car ({Model}) engine started...");
        public void Stop()
            => Console.WriteLine("Car Stopped !");

        public string GetInfo()
            => $"Car : {Model}";
    }
}
