using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomList
{
    internal class StudentList<T> : IEnumerable<T>
    {
        // 順序, 倒序
        public T name1;
        public T name2;
        public T name3;
        public T name4;
        public T name5;

        private int _count = 5;
        public int Count { get { return _count; } }
        public T this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return this.name1;
                    case 1:
                        return this.name2;
                    case 2:
                        return this.name3;
                    case 3:
                        return this.name4;
                    case 4:
                        return this.name5;
                }
                return default(T);
            }
            set
            {
                switch (index)
                {
                    case 0:
                        this.name1 = value;
                        break;
                    case 1:
                        this.name2 = value;
                        break;
                    case 2:
                        this.name3 = value;
                        break;
                    case 3:
                        this.name4 = value;
                        break;
                    case 4:
                        this.name5 = value;
                        break;

                }
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            return new ConcreateIteratorDesc<T>(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
