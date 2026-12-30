using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class DogProducer : IProducer<Dog>
    {
        public Dog Produce()
        {
            return new Dog("Rex");
        }
    }
}
