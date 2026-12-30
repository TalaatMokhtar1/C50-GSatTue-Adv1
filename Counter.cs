using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class Counter<T>
    {
        public static int Count { get; private set; } = 0;

        public static void Increment()
        {
            Count++;
        }

        public static void Reset()
        {
            Count = 0;
        }
    }
}
