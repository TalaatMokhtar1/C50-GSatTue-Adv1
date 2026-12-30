using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class Dog : Animal
    {
        public Dog(string name)
        {
            Name = name;
        }

        public override string Speak()
        {
            return "Bark";
        }
    }
}
