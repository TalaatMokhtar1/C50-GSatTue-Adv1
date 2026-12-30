using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal interface IProducer<out T> where T : Animal
    {
        T Produce();
    }
}
