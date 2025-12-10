using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace _9._1pr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "анна";
            string city = "москва";
            char first = name[0];
            char n = char.ToUpper(first);
            string lol = n + name.Substring(1);
            string lel = city.ToUpper();
            Console.WriteLine($"Привет, {lol} из {lel}");
        }
    }
}
