using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class MyList<T>
    {
        protected List<T> items = new();

        public void Add(T item)
        {
            items.Add(item);
        }

        public int Count
        {
            get { return items.Count; }
        }
    }
}
