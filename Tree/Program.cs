using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DoubleATree doubleATree = new DoubleATree();
            doubleATree.Add(10);
            doubleATree.Add(13);
            doubleATree.Add(11);
            doubleATree.Add(2);
            doubleATree.Add(7);
            doubleATree.Add(4);
            doubleATree.Add(8);
            doubleATree.Add(1);


            //Console.WriteLine(doubleATree[3]); // 1

            doubleATree.Remove(10);
            //doubleATree.Remove(2);

            //foreach (int number in doubleATree)
            //{
            //    Console.WriteLine(number);
            //}

            //IEnumerator enumerator = doubleATree.GetEnumerator();
            //while (enumerator.MoveNext())
            //{
            //    Console.WriteLine(enumerator.Current);
            //}





            //doubleATree.DFS(doubleATree.head);


            //int num = 0;
            //while (num < doubleATree.Count)
            //{
            //    Console.WriteLine(doubleATree.BFS2(doubleATree.head, num).Data);
            //    num++;
            //}

            foreach (Node a in doubleATree.BFS2(doubleATree.head)) { Console.WriteLine(a.Data); }

            //doubleATree.BFS(doubleATree.head);


            Console.ReadLine();
        }
    }
}
