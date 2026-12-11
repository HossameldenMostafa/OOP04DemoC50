using Demo.SimpleInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.AbstractClasses
{
    internal abstract class Shape : IPrintable
    {
        public string Color { get; set; }
        public Shape(string color)
        {
            Color = color;
        }

        // Signature of Methods == IO
        public abstract double Area();
        public abstract double Perimeter();

        // Concrete Method
        public void Display()
        {
            Console.WriteLine($"[{GetType().Name}] - Color = {Color}");
            Console.WriteLine($"Area of Shape = {Area():F2}");
            Console.WriteLine($"Peri of Shape = {Perimeter():F2}");
        }

        // Virtual Method
        public virtual void Describe()
        {
            Console.WriteLine($"Shape With Color : {Color}");
        }

        public void PrintInfo()
        {
            throw new NotImplementedException();
        }
    }
}
