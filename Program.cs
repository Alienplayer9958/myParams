using System;

namespace myParams {
    class Program
    {
        static void Main(string[] args)
        {
            Random r = new Random();

            Console.WriteLine("How many random integers woudl you like to generate?");
            int count = int.Parse(Console.ReadLine());

            int[] numbers = new int[count];

            for(int i = 0; i< numbers.Length; i++)
            {
                numbers[i] = r.Next(1, 10);
            }

            Console.WriteLine("Numbers generated:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();

            int sum = Add(numbers);
            Console.WriteLine($"Total from Add method: {sum}");

            int product = Multiply(numbers);
            Console.WriteLine($"Total from Multiply method: {product}");
        }
        static int Add(params int[] numbers)
        {
            int total = 0;
            foreach (int num in numbers)
            {
                total += num;
            }
            return total;
        }
        static int Multiply(params int[] numbers)
        {
            int total = 1;
            foreach (int num in numbers)
            {
                total *= num;
            }
            return total;
        }
    }
}