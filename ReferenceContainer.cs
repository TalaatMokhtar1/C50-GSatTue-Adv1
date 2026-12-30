using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class ReferenceContainer<T> where T : class
    {
        public T Value { get; set; }

        public ReferenceContainer(T value)
        {
            Value = value;
        }
    }
}
