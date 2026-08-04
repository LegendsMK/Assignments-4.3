//Write a program in C# Sharp to print all unique elements in an array

using System.Diagnostics.Metrics;

class Program
{
    static void PrintUniqueElements(int[] array)
    {
        Console.WriteLine("\nThe unique elements found in the array are : ");

        for (int i = 0; i < array.Length; i++)
        {
            int count = 0;

            //Frequency counter logic
            for (int j = 0; j < array.Length; j++)
            {
                if (array[i] == array[j])
                {
                    count++;
                }
            }

            //print display logic
            if (count == 1)
                Console.WriteLine(array[i]);
        }
    }

    //Test
    static void Main()
    {
        //Input size of the array
        Console.Write("Input the number of elements to be stored in the array :");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];

        //Input the elements into the array
        Console.WriteLine($"Input {n} elements in the array :");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"element = {i} : ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        //Call the function to print unique elements
        PrintUniqueElements(arr);
    }
}