using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item)
        {
            Console.WriteLine($"Consuming {item.Name}");
        }
    }
}
