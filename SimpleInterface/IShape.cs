using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.SimpleInterface
{
    internal interface IShape
    {
        // Signature of Method
        double Area();
        double Perimeter();
        void Draw();
    }
}
