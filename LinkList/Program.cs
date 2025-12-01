using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LinkList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DoubleAList<int> doubleAList = new DoubleAList<int>();

            //Console.WriteLine(doubleAList["1"]);

            doubleAList.Add(1);
            doubleAList.Add(2);
            doubleAList.Add(3);
            doubleAList.Add(4);
            doubleAList.Add(5);

            //doubleAList.Clear();
            //Console.WriteLine(doubleAList.Contains("E"));
            //doubleAList.ShowData();

            //List<int> list = new List<int>();
            //list.Add("A");
            //list.Add("B");
            //list.Add("C");
            //list.Add("D");
            //list.Add("E");
            //list.
            //Console.WriteLine(list.GetType());
            //Console.WriteLine(list[0]);

            DoubleAList<int> doubleAList2 = new DoubleAList<int>();
            doubleAList2.Add(21);
            doubleAList2.Add(22);
            doubleAList2.Add(23);

            doubleAList.InsertRange(1, doubleAList2);

            foreach (var number in doubleAList)
            {
                Console.WriteLine(number);
            }



            //IEnumerator iterator = collection.GetEnumerator();
            //while (iterator.MoveNext())
            //{
            //    var item = iterator.Current;
            //    // 使用 item
            //}

            //foreach (var item in collection)  // 迭代 A
            //{
            //    foreach (var subItem in collection)  // 迭代 B
            //    {
            //        // 如果沒有獨立的 Iterator，A/B 會相互干擾
            //    }
            //}

            //List<string> list2 = new List<string>();
            //list2.Add("A");
            //list2.Add("B");
            //list2.Add("C");
            //list2.Add("D");
            //list2.Add("E");



            //for (int i = 0; i < list2.Count; i++)
            //{
            //    string data = list2[i];
            //    list.Remove(data);
            //}


            //Console.WriteLine(list.Count);


            //Console.WriteLine("程式結束");

            //doubleAList = new DoubleAList();


            //Node node1 = new Node("A");
            //Node node2 = new Node("B");
            //Node node3 = new Node("C");
            //Node node4 = new Node("D");
            //Node node5 = new Node("E");

            //doubleAList.head = node1;
            //node1.Next = node2;
            //node2.Next = node3;
            //node3.Next = node4;
            //node4.Next = node5;

            //DoubleAList doubleAList2 = new DoubleAList();


            //Node node6 = new Node("F");
            //Node node7 = new Node("G");
            //Node node8 = new Node("H");
            //Node node9 = new Node("I");
            //Node node10 = new Node("J");
            //Node node11 = new Node("K");

            //doubleAList2.head = node6;
            //node6.Next = node7;
            //node7.Next = node8;
            //node8.Next = node9;
            //node9.Next = node10;
            //node10.Next = node11;
            //node11.Next = node4;

            //doubleAList.AddRange(doubleAList2);
            //for (int i = 0; i < doubleAList.Count; i++) Console.WriteLine(doubleAList[i]);

            ////ABCDEFGHDEFGH

            //doubleAList.ShowData();
        }
    }
}
