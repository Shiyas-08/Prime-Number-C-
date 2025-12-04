using System;

public class Prime
{
	static void Main()
	{
        Console.WriteLine("Enter  a number");
        int num = int.Parse(Console.ReadLine());
        int count = 0;

        for (int i = 1; i <= num; i++)
        {
            if (num % i == 0)
            {
                count++;
            }
        }
        if (count == 2)
        {
            Console.WriteLine($"{num} number is prime ");

        }
        else
        {
            Console.WriteLine($"{num} number is not prime ");

        }
    }
}
