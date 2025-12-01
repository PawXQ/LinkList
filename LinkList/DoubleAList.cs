using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace LinkList
{
    internal class DoubleAList<T> : IEnumerable, IEnumerator<T>
    {
        internal Node<T> head = null;
        private int _count = 0;
        public int Count { get { return _count; } }

        public object Current => this[index];

        T IEnumerator<T>.Current => throw new NotImplementedException();

        public T this[int index] // T 不具名的類別
        {
            get
            {
                int _num = 0;
                Node<T> node = head;
                while (node != null)
                {
                    if (_num == index)
                    {
                        return node.Data;
                    }
                    _num++;
                    node = node.Next;
                }
                return default(T);
            }
            set
            {
                int _num = 0;
                Node<T> node = head;
                while (node != null)
                {
                    if (_num == index)
                    {
                        node.Data = value;
                    }
                    _num++;
                    node = node.Next;
                }
            }
        }

        private Node<T> this[T data]
        {
            get
            {
                Node<T> node = head;
                while (node.Next != null)
                {
                    node = node.Next;
                    if (node.Data.Equals(data)) // C# object 比對是用 Equals, 比對記憶體位置的內容,
                                                // 在 C# 中任何比較都能用 Equals,
                                                // Java string 的比較只能用 equals
                    {
                        return node;
                    }
                }
                return null;
            }
        }

        private Node<T> ReturnSpecificNode(int num)
        {
            Node<T> node = head;
            int _num = 0;
            if (num < 0) return null;
            if (num == 0) return head;

            while (node.Next != null)
            {
                node = node.Next;
                if (++_num == num)
                {
                    return node;
                }
            }
            return null;
        }

        private Node<T> ReturnLastNode()
        {
            Node<T> node = head;
            while (node.Next != null)
            {
                node = node.Next;
            }
            return node;
        }

        private Node<T> ReturnPreviousNode(T data)
        {
            Node<T> node = head;
            while (node.Next != null)
            {
                if (node.Next.Data.Equals(data))
                {
                    return node;
                }
                node = node.Next;
            }
            return null;
        }

        public void Add(T data)
        {
            if (head == null) head = new Node<T>(data);
            else
            {
                Node<T> lastnode = ReturnLastNode();
                lastnode.Next = new Node<T>(data);
            }
            _count++;
        }
        public void Remove(T data)
        {
            Node<T> removenode = ReturnPreviousNode(data);
            Node<T> node = head;

            if (node.Data.Equals(data))
            {
                head = node.Next;
                _count--;
                return;
            }
            removenode.Next = removenode.Next.Next;
            _count--;
            return;
        }
        public void RemoveAt(int num)
        {
            Node<T> removenode = ReturnSpecificNode(num - 1);
            int _num = 0;
            Node<T> node = head;
            if (_num == num)
            {
                head = node.Next;
                _count--;
                return;
            }
            removenode.Next = removenode.Next.Next;
            _count--;
            return;
        }
        public void Insert(int num, T data)
        {
            int _num = 0;
            Node<T> node = head;
            if (_num == num)
            {
                head = new Node<T>(data);
                head.Next = node;
            }

            if (_num != num)
            {
                Node<T> insertnode = ReturnSpecificNode(num - 1);
                Node<T> new_node = new Node<T>(data);
                new_node.Next = insertnode.Next;
                insertnode.Next = new_node;
            }
            _count++;
        }

        public void AddRange(DoubleAList<T> addlinklist)
        {
            Node<T> node = ReturnLastNode();
            Node<T> _t_node;
            Node<T> _r_node;
            Node<T> addrange_node = addlinklist.head;
            node.Next = addrange_node;

            _t_node = node.Next;
            _r_node = node.Next.Next;
            while (_t_node.Next != null && _r_node.Next != null)
            {
                if (_t_node.Data.Equals(_r_node.Data))
                {
                    Console.WriteLine("Duplicate");
                    node.Next = null;
                    return;
                }
                else
                {
                    _t_node = _t_node.Next;
                    _r_node = _r_node.Next.Next;
                }
                _count += addlinklist.Count;
            }
        }
        //public void RemoveRange(DoubleAList removelinklist)
        //{
        //    //Node node = head;
        //    Node removenode = removelinklist.head;
        //    if (head.Data == removenode.Data)
        //    {
        //        head = head.Next;
        //        removenode = removelinklist.head.Next;
        //    }
        //    Node node = head;
        //    while (node.Next != null && removenode != null)
        //    {
        //        if (node.Next.Data == removenode.Data)
        //        {
        //            node.Next = node.Next.Next;
        //            removenode = removenode.Next;
        //            node = head;
        //            continue;
        //        }
        //        node = node.Next;
        //        if (node.Next == null)
        //        {
        //            removenode = removenode.Next;
        //        }
        //    }
        //}
        public void RemoveRange(DoubleAList<T> removelinklist)
        {
            for (int i = 0; i <= removelinklist.Count; i++)
            {
                T data = removelinklist[i];
                this.Remove(data);
            }
        }
        public void Clear()
        {
            head = null;
            this._count = 0;
        }
        public bool Contains(T data)
        {
            for (int i = 0; i <= this.Count; i++)
            {
                if (data.Equals(this[i]))
                {
                    return true;
                }
            }
            return false;
        }
        public void InsertRange(int num, DoubleAList<T> addlinklist)
        {
            Node<T> previousnode;
            Node<T> backnode;
            int _num = 0;
            if (_num == num)
            {
                backnode = head;
                head = addlinklist.head;
                Node<T> addlinklistlastnode = addlinklist.ReturnLastNode();
                addlinklistlastnode.Next = backnode;
            }
            else
            {
                previousnode = ReturnSpecificNode(num - 1);
                backnode = previousnode.Next;
                previousnode.Next = addlinklist.head;
                Node<T> addnodelastone = addlinklist.ReturnLastNode();
                addnodelastone.Next = backnode;
            }
            _count += addlinklist.Count;
        }
        private int index = -1;

        public IEnumerator GetEnumerator()
        {
            return (IEnumerator)this;
        }

        public bool MoveNext()
        {
            index++;
            return index >= this.Count ? false : true;
        }

        public void Reset()
        {
            index = -1;
        }

        public void Dispose()
        {
            //throw new NotImplementedException();
        }
    }
}
