using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class ValueContainer<T> where T : struct
    {
        public T Value { get; set; }

        public ValueContainer(T value)
        {
            Value = value;
        }
    }
}
