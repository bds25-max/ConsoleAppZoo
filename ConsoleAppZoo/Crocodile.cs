using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ConsoleAppZoo
{
    internal class Crocodile : Animals, IWalk, ISwim
    {
        Random rnd = new Random();

        public Crocodile(string name) : base(name) { }

        public void Walk()
        {
            int m = rnd.Next(1, 10);
            Console.WriteLine(Name + " прошёл " + m + " метров");
        }

        public void Swim()
        {
            int m = rnd.Next(1, 15);
            Console.WriteLine(Name + " проплыл " + m + " метров");
        }

        public override void Scare()
        {
            Console.WriteLine(Name + " убежал в воду");
        }
    }
}
