using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppZoo
{
    internal abstract class Animals
    {
        public string Name { get; set; }

        public Animals(string name)
        {
            Name = name;
        }

        public void Feed()
        {
            Console.WriteLine(Name + " поел");
        }

        public abstract void Scare();

        public override string ToString()
        {
            return Name;
        }
    }
}
