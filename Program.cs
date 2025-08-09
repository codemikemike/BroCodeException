using System.Diagnostics.SymbolStore;
using System.Linq.Expressions;

namespace BroCodeException
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //exception = errors that occur during program execution

            //try = try some code that is considered "dangerous" or risky
            //catch = catches and handles exceptions when they occur
            //finally = always executes, regardless of whether an exception is caught or not
            //TODO [MK 2025-09-08]: try/catch/finally
            //UNDONE: this is a hack


            double x;
            double y;
            double result;

            try
            {
                Console.WriteLine("Enter number 1: ");
                x = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Enter number 2: ");
                y = Convert.ToDouble(Console.ReadLine());

                // Manually throw if dividing by zero
                if (y == 0)
                {
                    throw new DivideByZeroException();
                }

                result = x / y;
                Console.WriteLine("result: " + result);
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter ONLY numbers PLEASE!");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("You cannot divide by zero! Einstein");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Thanks for visiting!");
            }

            Console.ReadKey();
        }
    }
}