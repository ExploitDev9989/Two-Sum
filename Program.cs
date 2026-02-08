using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Two_Sum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] numbers = new int[5];
            int i = 0;
            int j = 0;
            for  (i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter a number ");
                int number  = int.Parse(Console.ReadLine());
                numbers[i] = number;


            }
            Console.WriteLine("Please enter a target number: ");
            int targetNum = int.Parse(Console.ReadLine());

            for (i = 0; i < numbers.Length; i++)
            {
                for (j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[i] + numbers[j] == targetNum)
                    {
                        Console.WriteLine($"The numbers in the array that can reach your target sum {targetNum} :   {i + 1} and {j + 1}");
                        return;
                    }
                }
                
            }
            

        }

    }
}
