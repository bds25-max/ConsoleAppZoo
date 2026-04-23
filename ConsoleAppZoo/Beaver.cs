using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppZoo
{
    internal class Beaver : Animals, IWalk, ISwim
    {
        Random rnd = new Random();

        public Beaver(string name) : base(name) { }

        public void Walk()
        {
            int m = rnd.Next(1, 10);
            Console.WriteLine(Name + " прошёл " + m + " метров");
        }

        public void Swim()
        {
            int m = rnd.Next(1, 10);
            Console.WriteLine(Name + " проплыл " + m + " метров");
        }

        public override void Scare()
        {
            Console.WriteLine(Name + " убежал и уплыл");
        }
    }
}
