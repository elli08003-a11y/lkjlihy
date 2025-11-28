using System;
namespace oisdoijfd
{
    class Program
    {
        static void Main(string[] args)
        {
            Random x = new Random();
            Console.WriteLine("Skriv in det minsta tallet du kan");
            int y = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv in ett stort tall");
            int X = int.Parse(Console.ReadLine());

            if (X > y)
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine(x.Next(y, X));
                }
            }
            else if (X < y) 
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine(x.Next(X, y));
                }
            }
        }
    }
}