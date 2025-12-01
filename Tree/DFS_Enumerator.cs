using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    internal class DFS_Enumerator : IEnumerator
    {
        public DoubleATree _tree = null;
        public object Current => _tree[index];
        private int index = -1;

        public DFS_Enumerator(DoubleATree tree)
        {
            this._tree = tree;
        }

        public bool MoveNext()
        {
            this.index++;

            return index >= _tree.Count ? false : true;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}
