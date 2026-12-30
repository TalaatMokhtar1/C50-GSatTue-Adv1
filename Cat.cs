using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class Cat : Animal
    {
        public Cat(string name)
        {
            Name = name;
        }

        public override string Speak()
        {
            return "Meow";
        }
    }
}
