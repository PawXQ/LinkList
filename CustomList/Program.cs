using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> stack = new Stack<int>();


            StudentList<string> studentList = new StudentList<string>();
            studentList[0] = "A";
            studentList[1] = "B";
            studentList[2] = "C";
            studentList[3] = "D";
            studentList[4] = "E";

            foreach (var item in studentList)
            {
                Console.WriteLine(item);
            }

            //for (int i = 0; i < studentList.Count; i++)
            //{
            //    Console.WriteLine(studentList[i]);
            //}



            //Dictionary<string,int> dict = new Dictionary<string,int>();
            //dict["A"] = 1;
            //dict["B"] = 2;
            //dict["C"] = 3;
            //foreach (var item in dict) { 
            //    item.
            //}
            //for (int i = 0;i <dict.Count;i++)
            //{
            //    Console.WriteLine(dict[i]);
            //}
        }
    }
}
