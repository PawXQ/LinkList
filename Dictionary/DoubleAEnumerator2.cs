using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dictionary
{
    internal class DoubleAEnumerator2<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>
    {
        public DoubleADictionary<TKey, TValue> _doubleADictionary = null;
        private int _bucketIndex = -1;
        private Queue<Entry<TKey, TValue>> _queue = new Queue<Entry<TKey, TValue>>();
        private Entry<TKey, TValue> _entry = null;

        object IEnumerator.Current => throw new NotImplementedException();

        public KeyValuePair<TKey, TValue> Current
        {
            get
            {
                return new KeyValuePair<TKey, TValue>(_entry.Key, _entry.Value);
            }
        }

        public DoubleAEnumerator2(DoubleADictionary<TKey, TValue> doubleADictionary)
        {
            this._doubleADictionary = doubleADictionary;
        }

        public bool MoveNext()
        {
            if (_queue.Count > 0)
            {
                _entry = _queue.Dequeue();

                if (_entry.Left != null) _queue.Enqueue(_entry.Left);
                if (_entry.Right != null) _queue.Enqueue(_entry.Right);

                return true;
            }

            while (++_bucketIndex < _doubleADictionary.buckets.Length)
            {
                var bucket = _doubleADictionary.buckets[_bucketIndex];
                if (bucket == null) continue;

                _queue.Enqueue(bucket);

                return MoveNext();
            }

            return false;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
        }
    }
}

