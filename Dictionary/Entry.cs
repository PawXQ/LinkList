using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary
{
    internal class Entry<TKey, TValue>
    {
        public int hashCode;

        public Entry<TKey, TValue> next;

        public TKey Key;

        public TValue Value;
    }
}
