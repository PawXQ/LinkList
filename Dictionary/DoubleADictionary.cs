using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dictionary
{
    internal class DoubleADictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        public Entry<TKey, TValue>[] buckets = new Entry<TKey, TValue>[4];

        public int Count = 0;
        private int _extendCount;

        public TValue this[TKey key]
        {
            get
            {
                return GetEntry(key).Value;
            }
            set
            {
                if (GetEntry(key) == null)
                {
                    Add(key, value);
                    return;
                }
                GetEntry(key).Value = value;
            }
        }

        private void extendBucket(int Lenth)
        {
            Entry<TKey, TValue>[] newBuckets = new Entry<TKey, TValue>[Lenth * 2];

            foreach (Entry<TKey, TValue> e in this.buckets)
            {
                if (e == null) continue;

                foreach (Entry<TKey, TValue> entry in ExtendBFS(e))
                {
                    if (entry == null) continue;

                    int num = e.Key.GetHashCode() & 0x7FFFFFFF;
                    int num2 = num % newBuckets.Length;

                    Entry<TKey, TValue> headEntry = newBuckets[num2];

                    newBuckets[num2] = AddRecursive(entry: headEntry, key: entry.Key, value: entry.Value);
                }
            }

            this.buckets = newBuckets;
        }

        public IEnumerable<Entry<TKey, TValue>> ExtendBFS(Entry<TKey, TValue> entry)
        {
            Queue<Entry<TKey, TValue>> queue = new Queue<Entry<TKey, TValue>>();
            queue.Enqueue(entry);

            while (queue.Count > 0)
            {
                Entry<TKey, TValue> currentEntry = queue.Dequeue();

                if (currentEntry.Left != null) queue.Enqueue(currentEntry.Left);
                if (currentEntry.Right != null) queue.Enqueue(currentEntry.Right);

                yield return currentEntry;
            }

            yield return default;
        }

        public void Add(TKey key, TValue value)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;
            int num2 = num % buckets.Length;

            Entry<TKey, TValue> entry = buckets[num2];

            buckets[num2] = AddRecursive(entry: entry, key: key, value: value);

            this.Count++;

            int currentBucketLenth = this.buckets.Length;
            if (((double)Count / currentBucketLenth) > 0.72) { extendBucket(currentBucketLenth); return; }
        }

        private Entry<TKey, TValue> AddRecursive(Entry<TKey, TValue> entry, TKey key, TValue value)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;

            if (entry == null) { return new Entry<TKey, TValue>(hashCode: num, key: key, value: value); }

            if (entry.hashCode > num) { entry.Left = AddRecursive(entry.Left, key: key, value: value); }
            else if (entry.hashCode < num) { entry.Right = AddRecursive(entry.Right, key: key, value: value); }
            else if (entry.hashCode == num) { entry.Right = AddRecursive(entry.Right, key: key, value: value); }
            return entry;
        }

        public void Remove(TKey key)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;
            int num2 = num % buckets.Length;

            if (buckets[num2] == null) throw new KeyNotFoundException("Key not found");

            Entry<TKey, TValue> entry = buckets[num2];

            buckets[num2] = RemoveNode(entry, key);

            this.Count--;
        }

        public Entry<TKey, TValue> RemoveNode(Entry<TKey, TValue> entry, TKey key)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;

            if (entry == null) return null;

            if (num > entry.hashCode) entry.Right = RemoveNode(entry.Right, key);
            else if (num < entry.hashCode) entry.Left = RemoveNode(entry.Left, key);
            else
            {
                if (entry.Right == null)
                    return entry.Left;
                if (entry.Left == null)
                    return entry.Right;

                Entry<TKey, TValue> minLeftOfRightEntry = minLeftOfRight(entry.Right);
                minLeftOfRightEntry.Left = entry.Left;
                entry = minLeftOfRightEntry;
                entry.Right = RemoveNode(entry.Right, minLeftOfRightEntry.Key);
            }

            return entry;
        }

        public Entry<TKey, TValue> minLeftOfRight(Entry<TKey, TValue> entry)
        {
            if (entry.Left == null) return entry;

            while (entry.Left != null) { entry = entry.Left; }

            return entry;
        }

        private Entry<TKey, TValue> GetEntry(TKey key)
        {
            int num = key.GetHashCode() & 0x7FFFFFFF;
            int num2 = num % buckets.Length;

            if (buckets[num2] == null) throw new KeyNotFoundException("Key not found");

            Entry<TKey, TValue> entry = buckets[num2];

            if (entry.Key.Equals(key)) return entry;

            Queue<Entry<TKey, TValue>> queue = new Queue<Entry<TKey, TValue>>();
            queue.Enqueue(entry);
            while (queue.Count > 0)
            {
                Entry<TKey, TValue> currentEntry = queue.Dequeue();
                if (currentEntry.Key.Equals(key)) return currentEntry;

                if (currentEntry.Left != null) queue.Enqueue(currentEntry.Left);
                if (currentEntry.Right != null) queue.Enqueue(currentEntry.Right);
            }

            return default;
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
