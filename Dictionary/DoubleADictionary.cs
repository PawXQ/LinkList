using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary
{
    internal class DoubleADictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        public Entry<TKey, TValue>[] buckets = new Entry<TKey, TValue>[4];

        public int Count = 0;

        public TValue this[TKey key]
        {
            get
            {
                return GetEntry(key).Value;
            }
            set
            {
                if (SetEntry(key) == null)
                {
                    Add(key, value);
                    return;
                }
                SetEntry(key).Value = value;
            }
        }

        private void extendBucket(int Lenth)
        {
            Entry<TKey, TValue>[] newBuckets = new Entry<TKey, TValue>[Lenth * 2];

            foreach (Entry<TKey, TValue> e in this.buckets)
            {
                if (e == null) continue;
                int num = e.Key.GetHashCode() & 0x7FFFFFFF;
                int num2 = num % newBuckets.Length;

                Entry<TKey, TValue> entry = new Entry<TKey, TValue>
                {
                    hashCode = num,
                    Key = e.Key,
                    Value = e.Value,
                    next = null,
                };

                if (newBuckets[num2] == null) newBuckets[num2] = entry;
                else
                {
                    AddEntry(newBuckets[num2], entry);
                }

                while (e.next != null)
                {
                    num = e.Key.GetHashCode() & 0x7FFFFFFF;
                    num2 = num % newBuckets.Length;

                    entry = new Entry<TKey, TValue>
                    {
                        hashCode = num,
                        Key = e.Key,
                        Value = e.Value,
                        next = null,
                    };

                    if (newBuckets[num2] == null) newBuckets[num2] = entry;
                    else
                    {
                        AddEntry(newBuckets[num2], entry);
                    }
                }
            }

            this.buckets = newBuckets;
        }

        public void Add(TKey key, TValue value)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;
            int num2 = num % buckets.Length;

            Entry<TKey, TValue> entry = new Entry<TKey, TValue>
            {
                hashCode = num,
                Key = key,
                Value = value,
                next = null,
            };

            if (buckets[num2] == null) buckets[num2] = entry;
            else
            {
                AddEntry(buckets[num2], entry);
            }
            this.Count++;

            int currentBucketLenth = this.buckets.Length;
            if (((double)Count / currentBucketLenth) > 0.72) { extendBucket(currentBucketLenth); return; }
        }

        private void AddEntry(Entry<TKey, TValue> entry, Entry<TKey, TValue> addEntry)
        {
            while (entry.next != null) entry = entry.next;
            entry.next = addEntry;
        }

        public void Remove(string key)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;
            int num2 = num % buckets.Length;

            if (buckets[num2] == null) throw new KeyNotFoundException("Key not found");

            Entry<TKey, TValue> headEntry = buckets[num2];
            if (headEntry.Key.Equals(key)) { buckets[num2] = headEntry.next; this.Count--; return; }

            Entry<TKey, TValue> previousEntry = FindPreviosEntry(headEntry, key);

            previousEntry.next = previousEntry.next.next;
            this.Count--;
        }

        private Entry<TKey, TValue> FindPreviosEntry(Entry<TKey, TValue> entry, string key)
        {
            if (entry.next == null) throw new KeyNotFoundException("Key not found");
            while (!entry.next.Key.Equals(key))
            {
                entry = entry.next;
                if (entry.next == null) throw new KeyNotFoundException("Key not found");
            }

            return entry;
        }

        private Entry<TKey, TValue> GetEntry(TKey key)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;
            int num2 = num % buckets.Length;

            if (buckets[num2] == null) throw new KeyNotFoundException("Key not found");

            Entry<TKey, TValue> entry = buckets[num2];

            if (entry.Key.Equals(key)) return entry;

            while (!entry.Key.Equals(key))
            {
                if (entry.next == null) throw new KeyNotFoundException("Key not found");
                entry = entry.next;
            }

            return entry;
        }
        private Entry<TKey, TValue> SetEntry(TKey key)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;
            int num2 = num % buckets.Length;

            if (buckets[num2] == null) return null;

            Entry<TKey, TValue> entry = buckets[num2];

            if (entry.Key.Equals(key)) return entry;

            while (!entry.Key.Equals(key))
            {
                if (entry.next == null) return null;
                entry = entry.next;
            }

            return entry;
        }


        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return new DoubleAEnumerator<TKey, TValue>(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }
    }
}
