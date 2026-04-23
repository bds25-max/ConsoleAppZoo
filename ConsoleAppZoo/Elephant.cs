using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppZoo
{
    internal class Elephant : Animals, IWalk
    {
        Random rnd = new Random();

        public Elephant(string name) : base(name) { }

        public void Walk()
        {
            int m = rnd.Next(5, 20);
            Console.WriteLine(Name + " прошёл " + m + " метров");
        }

        public override void Scare()
        {
            Console.WriteLine(Name + " побежал");
        }
    }
}
