using System;
namespace fråga9

{
    class program
    {
        static void Main(string[] args)
        {
            int rad = 4; 
            for (int i = 1; i <= rad ; i++)
            {
                for (int y = 1; y <= i; y++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

    }
}
