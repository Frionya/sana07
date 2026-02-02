using System;

namespace Sana07
{
    public class Fraction
    {
       
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

       
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменник не може дорівнювати 0!");
            }

            Numerator = numerator;
            Denominator = denominator;

           
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }

            Simplify();
        }

       
        public Fraction(int wholeNumber) : this(wholeNumber, 1) { }


       
        private static int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

    
        private void Simplify()
        {
            if (Numerator == 0)
            {
                Denominator = 1;
                return;
            }

            int gcd = GCD(Numerator, Denominator);
            Numerator /= gcd;
            Denominator /= gcd;
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

       
        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
            {
                return this.Numerator == other.Numerator && this.Denominator == other.Denominator;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (Numerator, Denominator).GetHashCode();
        }

       

        public static Fraction operator +(Fraction a, Fraction b)
        {
          
            return new Fraction(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
           
            return new Fraction(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
            {
                throw new DivideByZeroException("Не можна ділити на дріб, що дорівнює 0.");
            }
          
            return new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        }

       
        public static Fraction operator -(Fraction a)
        {
            return new Fraction(-a.Numerator, a.Denominator);
        }

        public static Fraction operator +(Fraction a)
        {
            return a;
        }

       
        public static Fraction operator ++(Fraction a)
        {
            return new Fraction(a.Numerator + a.Denominator, a.Denominator);
        }

        public static Fraction operator --(Fraction a)
        {
            return new Fraction(a.Numerator - a.Denominator, a.Denominator);
        }

       

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Equals(b);
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public static bool operator >(Fraction a, Fraction b)
        {
           
            return (long)a.Numerator * b.Denominator > (long)b.Numerator * a.Denominator;
        }

        public static bool operator <(Fraction a, Fraction b)
        {
            return (long)a.Numerator * b.Denominator < (long)b.Numerator * a.Denominator;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return a > b || a == b;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return a < b || a == b;
        }

       
        public static implicit operator double(Fraction a)
        {
            return (double)a.Numerator / a.Denominator;
        }
    }
}