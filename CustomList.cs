using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class CustomList<T> : MyList<T>
    {
        public void PrintAll()
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }
    }
}
