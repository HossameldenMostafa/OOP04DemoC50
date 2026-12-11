using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.SimpleInterface
{
    internal interface IPrintable
    {
        // Any Class Implement This Interface MUST Provide Implementaion For This Method
        public void PrintInfo();
    }
}
