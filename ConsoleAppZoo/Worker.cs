using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppZoo
{
    internal class Worker
    {
        public void FeedAll(Animals[] zoo)
        {
            foreach (var a in zoo)
            {
                a.Feed();
            }
        }

        public void ScareAll(Animals[] zoo)
        {
            foreach (var a in zoo)
            {
                a.Scare();
            }
        }

        public void WalkAll(Animals[] zoo)
        {
            foreach (var a in zoo)
            {
                if (a is IWalk w) w.Walk();
                if (a is ISwim s) s.Swim();
                if (a is IFly f) f.Fly();
            }
        }
    }
}
