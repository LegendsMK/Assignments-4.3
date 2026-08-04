//Write a program in C# Sharp to count the frequency of each element of an array

using System.Diagnostics.Metrics;

class FrequencyCounter
{
    static void Main()
    {
        //Read the number of elements from a user
        Console.Write("Input the number of elements to be stored in the array :");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];
        int[] frequency = new int[n];

        //Accept array elements from the user
        Console.WriteLine($"Input {n} elements in the array :");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
            frequency[i] = -1; // Initialize frequency array with -1
        }

        //Count the frequency of each element
        for (int i = 0; i < n; i++)
        {
            int count = 1;
            for (int j = i + 1; j < n; j++)
            {
                //If a duplicate element is found
                if (arr[i] == arr[j])
                {
                    count++;
                    frequency[j] = 0;  //Mark this duplicate as counted
                }
            }
           
            //Store the count if the element was not previously counted
            if (frequency[i] != 0)
            {
                frequency[i] = count;
            }
        }
        
        //Display the output
        Console.WriteLine("\nThe frequency of all elements of the array :");
        for (int i = 0; i < n; i++)
        {
            if (frequency[i] != 0)
            {
                Console.WriteLine($"Element {arr[i]} occurs {frequency[i]} times");
            }
        }
    }
}
