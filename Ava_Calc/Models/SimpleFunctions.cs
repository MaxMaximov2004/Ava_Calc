using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ava_Calc.Models
{
    public interface ISimpleFunct
    {
        public abstract double funct(double x, double y);
    }

    public class Sum : ISimpleFunct {
        public double funct (double x, double y)  { return x + y; }
    }

    public class Dif : ISimpleFunct
    {
        public double funct(double x, double y) { return x - y; }
    }

    public class Div : ISimpleFunct
    {
        public double funct(double x, double y) { if (x == 0) { throw new ArgumentException($"X can`t be null:{x}"); } ; return x/y; }
    }

    public class Multi : ISimpleFunct
    {
        public double funct(double x, double y) { return x*y; }
    }
}
