using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayListEx
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList listEx = new ArrayList();
            listEx.Add("rakesh");
            listEx.Add("showkath ali");
            listEx.Add("Harish");
            listEx.Add("sandeep");

            Console.WriteLine("list elements are:");
            foreach (var item in listEx)
            {
                Console.WriteLine(item);
            }
            listEx.Insert(2, "suresh");
            Console.WriteLine("after insterting elements:");
            foreach (var item in listEx)
            {
                Console.WriteLine(item);

            }
            listEx.Remove("sandeep");
            Console.WriteLine("after removing element:");

            foreach (var item in listEx)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("removing element at index based");
            listEx.RemoveAt(0);
            foreach (var item in listEx)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("total number of elements in list:" + listEx.Count);
        }
    }
}
