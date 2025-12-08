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

        public Entry<TKey, TValue> Right;

        public Entry<TKey, TValue> Left;

        public TKey Key;

        public TValue Value;

        public Entry(int hashCode, TKey key, TValue value)
        {
            this.hashCode = hashCode;
            Right = null;
            Left = null;
            Key = key;
            Value = value;
        }
    }
}
