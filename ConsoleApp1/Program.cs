using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vavejdane_i_izvejdane
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int r=int.Parse(Console.ReadLine());
            double area = Math.PI * r * r;
            Console.WriteLine($"area = {area}");
        }
    }
}