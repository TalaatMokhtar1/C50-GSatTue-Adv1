using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal interface IConsumer<in T> where T : Animal
    {
        void Consume(T item);
    }
}
