using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ExplicitImplementation
{
    internal class Document : ILocalStorage, ICloudStorgae
    {
        public string Name { get; set; }
        public Document(string name)
        {
            Name = name;
        }

        // Implement Explicit
        void ILocalStorage.Save()
        {
            Console.WriteLine("Saving Document Locally");
        }

        void ICloudStorgae.Save()
        {
            Console.WriteLine("Uploading Document on the cloud");
        }
    }
}
