using System;
using System.Collections.Generic;
using System.Text;

namespace esCalcolatrice
{
    internal class Calcolatrice
    {
        private int a;
        private int b;

        public double dividi(int a, int b)
        {
            if (b==0)
                throw new DivideByZeroException("Errore, non si può dividere per zero");
            else if (a < 0 || b < 0)
                throw new ArgumentException("Errore, i numeri devono essere positivi");

            return (double)a/b;
        }
    }
}






