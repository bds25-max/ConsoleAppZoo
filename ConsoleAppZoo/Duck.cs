using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppZoo
{
    internal class Duck : Animals, IWalk, ISwim, IFly
    {
        Random rnd = new Random();

        public Duck(string name) : base(name) { }

        public void Walk()
        {
            int m = rnd.Next(1, 10);
            Console.WriteLine(Name + " прошла " + m + " метров");
        }

        public void Swim()
        {
            int m = rnd.Next(1, 10);
            Console.WriteLine(Name + " проплыла " + m + " метров");
        }

        public void Fly()
        {
            int m = rnd.Next(1, 20);
            Console.WriteLine(Name + " пролетела " + m + " метров");
        }

        public override void Scare()
        {
            Console.WriteLine(Name + " испугалась и улетела");
        }
    }
}
