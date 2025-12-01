using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary
{
    internal class DoubleAEnumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>
    {
        public DoubleADictionary<TKey, TValue> _doubleADictionary = null;
        private int index = -1;

        object IEnumerator.Current => throw new NotImplementedException();
        //public object Current
        //{
        //    get
        //    {
        //        int _count = -1;
        //        while (_count < this._doubleADictionary.Count)
        //        {
        //            foreach (Entry headEntry in this._doubleADictionary.buckets)
        //            {
        //                if (headEntry == null) continue;
        //                _count++;
        //                if (_count == index) { return headEntry; }
        //                var entry = headEntry;
        //                while (entry.next != null)
        //                {
        //                    _count++;
        //                    entry = entry.next;
        //                    if (_count == index)
        //                    {
        //                        return entry;
        //                    }
        //                }
        //            }
        //        }
        //        return null;
        //    }
        //}

        public KeyValuePair<TKey, TValue> Current
        {
            get
            {
                //KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>();

                int _count = -1;
                while (_count < this._doubleADictionary.Count)
                {
                    foreach (Entry<TKey, TValue> headEntry in this._doubleADictionary.buckets)
                    {
                        if (headEntry == null) continue;
                        _count++;
                        if (_count == index)
                        {
                            KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(headEntry.Key, headEntry.Value);

                            return keyValuePair;
                        }
                        var entry = headEntry;
                        while (entry.next != null)
                        {
                            _count++;
                            entry = entry.next;
                            if (_count == index)
                            {
                                KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(entry.Key, entry.Value);
                                return keyValuePair;
                            }
                        }
                    }
                }
                return default;
            }
        }

        public DoubleAEnumerator(DoubleADictionary<TKey, TValue> doubleADictionary)
        {
            this._doubleADictionary = doubleADictionary;
        }
        public bool MoveNext()
        {
            this.index++;

            return index >= _doubleADictionary.Count ? false : true;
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
