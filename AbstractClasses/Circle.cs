using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.AbstractClasses
{
    internal class Circle : Shape
    {
        public int Radius { get; set; }
        public Circle(string color , int r):base(color)
        {
            Radius = r;
        }

        public override double Area() => Math.PI * Radius * Radius;

        public override double Perimeter() => 2 * Math.PI * Radius;

        public override void Describe()
        {
            Console.WriteLine($"Circle With Color : {Color}");
        }
    }
}
