using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    internal class BFS_Enumerator : IEnumerator
    {
        public DoubleATree _tree = null;
        private Queue<Node> _queue = new Queue<Node>();
        private Node _node = null;
        public object Current => this._node.Data;

        public BFS_Enumerator(DoubleATree tree)
        {
            this._tree = tree;
            this._queue.Enqueue(tree.head);
        }

        public bool MoveNext()
        {
            this._node = this._queue.Dequeue();

            if (this._node.Left != null) this._queue.Enqueue(this._node.Left);
            if (this._node.Right != null) this._queue.Enqueue(this._node.Right);


            return this._queue.Count > 0 ? true : false;
        }


        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}
