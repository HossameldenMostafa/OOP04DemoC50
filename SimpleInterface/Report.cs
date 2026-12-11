using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.SimpleInterface
{
    internal class Report : IPrintable
    {
       
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public Report(string title, DateTime date)
        {
            Title = title;
            Date = date;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Report Title : {Title} - Date : {Date}");
        }
    }
}
