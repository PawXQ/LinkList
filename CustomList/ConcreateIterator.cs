using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CustomList
{
    internal class ConcreateIterator<T> : IEnumerator<T>
    {
        private StudentList<T> studentlist;
        private int _current = -1;
        public T Current
        {
            get
            {
                return this.studentlist[_current];
            }
        }

        object IEnumerator.Current => throw new NotImplementedException();

        public ConcreateIterator(StudentList<T> studentlist)
        {
            this.studentlist = studentlist;
        }
        public void Dispose()
        {
            //throw new NotImplementedException();
        }

        public bool MoveNext()
        {
            _current++;
            return _current <= this.studentlist.Count;
        }

        public void Reset()
        {
            _current = -1;
        }
    }
}
