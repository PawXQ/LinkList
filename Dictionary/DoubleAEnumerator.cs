using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dictionary
{
    internal class DoubleAEnumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>
    {
        public DoubleADictionary<TKey, TValue> _doubleADictionary = null;
        private int _bucketIndex = 0;
        private Queue<Entry<TKey, TValue>> _queue = new Queue<Entry<TKey, TValue>>();
        private Entry<TKey, TValue> _entry = null;

        object IEnumerator.Current => throw new NotImplementedException();

        public KeyValuePair<TKey, TValue> Current
        {
            get
            {
                this._entry = this._queue.Dequeue();
                KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(_entry.Key, _entry.Value);

                if (_entry.Left != null) _queue.Enqueue(_entry.Left);
                if (_entry.Right != null) _queue.Enqueue(_entry.Right);

                if (this._queue.Count == 0) this._bucketIndex++;

                return keyValuePair;
            }
        }

        public DoubleAEnumerator(DoubleADictionary<TKey, TValue> doubleADictionary)
        {
            this._doubleADictionary = doubleADictionary;
        }

        public bool MoveNext()
        {
            if (_queue.Count != 0) return true;

            Entry<TKey, TValue> bucket = GetEntry();
            if (bucket == null) return false;

            this._queue.Enqueue(bucket);

            return this._queue.Count > 0 ? true : false;
        }

        private Entry<TKey, TValue> GetEntry()
        {
            while (_bucketIndex < this._doubleADictionary.buckets.Length && this._doubleADictionary.buckets[_bucketIndex] == null)
            {
                _bucketIndex++;
            }

            if (this._bucketIndex >= this._doubleADictionary.buckets.Length) return default;

            return this._doubleADictionary.buckets[_bucketIndex];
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

