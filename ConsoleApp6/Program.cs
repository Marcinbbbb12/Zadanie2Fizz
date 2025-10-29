using System;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(fizzBuzz(3));    
            Console.WriteLine(fizzBuzz(5));    
            Console.WriteLine(fizzBuzz(15));   
            Console.WriteLine(fizzBuzz(7));    
  
            Console.WriteLine(fizzBuzz("test"));
            Console.WriteLine(fizzBuzz(false));

            Console.ReadKey();
        }


        static object fizzBuzz(object input)
        {

            if (!(input is int number))
            {
                
                return double.NaN;
            }

            if (number % 3 == 0 && number % 5 == 0)

                return "FizzBuzz";



            if (number % 3 == 0)

                return "Fizz";



            if (number % 5 == 0)

                return "Buzz";



            return input;
        }
    }
}