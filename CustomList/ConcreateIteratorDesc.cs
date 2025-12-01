using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomList
{
    internal class ConcreateIteratorDesc<T> : IEnumerator<T>
    {
        private StudentList<T> studentlist;
        private int _current = 0;
        public T Current // 任何地方都可以使用 this 直接存取
        {
            get
            {
                return this.studentlist[_current];
            }
        }
        //IEnumerator itor = xxxxx
        //itor.Current

        object IEnumerator.Current => this.Current;

        public ConcreateIteratorDesc(StudentList<T> studentlist)
        {
            //IEnumerator itor = this;
            //itor.

            this.studentlist = studentlist;
            _current = studentlist.Count;
        }
        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _current--;
            return _current < 0 ? false : true;
        }

        public void Reset()
        {
            _current = studentlist.Count - 1;
        }
    }
}
