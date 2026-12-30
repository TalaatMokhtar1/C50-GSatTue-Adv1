using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class EntityFactory<T> where T : class, IComparable<T>, new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
