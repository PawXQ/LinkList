using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DoubleADictionary<string, int> doubleADictionary = new DoubleADictionary<string, int>();
            doubleADictionary.Add("A", 10);
            doubleADictionary.Add("B", 20);
            doubleADictionary.Add("C", 30);
            doubleADictionary.Add("D", 40);
            doubleADictionary.Add("E", 50);
            doubleADictionary.Add("F", 60);
            doubleADictionary.Add("G", 70);
            doubleADictionary.Add("H", 80);
            doubleADictionary.Add("I", 90);
            doubleADictionary.Add("J", 100);


            //doubleADictionary.Remove("D");
            //doubleADictionary["I"] = 400;
            //doubleADictionary["F"] = 200;
            //doubleADictionary["Z"] = 300;
            //doubleADictionary.Remove("B");
            //doubleADictionary.Remove("Z");


            foreach (var item in doubleADictionary)
            {
                Console.WriteLine($"key:{item.Key},value:{item.Value}");
            }

            Console.ReadKey();
        }
    }
}
