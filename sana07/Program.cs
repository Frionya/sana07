using System;
using System.Text;

namespace Sana07
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                Console.WriteLine("=== Створення дробів ===");
                Fraction f1 = new Fraction(1, 2);
                Fraction f2 = new Fraction(3, 4); 
                Fraction f3 = new Fraction(24, 36);
                Fraction f4 = new Fraction(5);    

                Console.WriteLine($"f1 = {f1}");
                Console.WriteLine($"f2 = {f2}");
                Console.WriteLine($"f3 (24/36) скорочений = {f3}");
                Console.WriteLine($"f4 (ціле 5) = {f4}");

                Console.WriteLine("\n=== Арифметика ===");
                Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
                Console.WriteLine($"{f2} - {f1} = {f2 - f1}");
                Console.WriteLine($"{f1} * {f2} = {f1 * f2}"); 
                Console.WriteLine($"{f1} / {f2} = {f1 / f2}"); 

                Console.WriteLine("\n=== Унарні операції та Інкремент/Декремент ===");
                Console.WriteLine($"-f1 = {-f1}");

                Fraction f5 = new Fraction(1, 2);
                Console.WriteLine($"f5 до ++: {f5}");
                f5++;
                Console.WriteLine($"f5 після ++: {f5}"); 
                f5--;
                Console.WriteLine($"f5 після --: {f5}"); 

                Console.WriteLine("\n=== Порівняння ===");
                Fraction fSmall = new Fraction(1, 3);
                Fraction fBig = new Fraction(2, 3);
                Fraction fEqual = new Fraction(2, 6);

                Console.WriteLine($"{fSmall} == {fEqual} : {fSmall == fEqual}"); 
                Console.WriteLine($"{fSmall} != {fBig} : {fSmall != fBig}");    
                Console.WriteLine($"{fSmall} < {fBig} : {fSmall < fBig}");      
                Console.WriteLine($"{fBig} > {fSmall} : {fBig > fSmall}");       

                Console.WriteLine("\n=== Приведення типів (Fraction -> double) ===");
                double d1 = f1; 
                Console.WriteLine($"f1 ({f1}) як double: {d1}");
                Console.WriteLine($"0.5 + f1 = {0.5 + f1}");

                Console.WriteLine("\n=== Перевірка помилок ===");
               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}