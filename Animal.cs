using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal abstract class Animal
    {
        public string Name { get; set; } = string.Empty;

        public abstract string Speak();
    }
}
