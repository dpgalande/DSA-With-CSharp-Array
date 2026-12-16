
using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30, 40, 50 };

        Console.WriteLine("Original Array:");

        PrintArray(numbers);

        Console.WriteLine("\nMaximum Element:");
        Console.WriteLine(FindMaximum(numbers));

        Console.WriteLine("\nMinimum Element:");
        Console.WriteLine(FindMinimum(numbers));

        Console.WriteLine("\nSum of Elements:");
        Console.WriteLine(FindSum(numbers));

        Console.WriteLine("\nSearch for 30:");
        Console.WriteLine(LinearSearch(numbers, 30));

        Console.WriteLine("\nReverse Array:");
        ReverseArray(numbers);
        PrintArray(numbers);
    }

    static void PrintArray(int[] arr)
    {
        foreach (int number in arr)
        {
            Console.Write(number + " ");
        }

        Console.WriteLine();
    }

    static int FindMaximum(int[] arr)
    {
        int max = arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
            }
        }

        return max;
    }

    static int FindMinimum(int[] arr)
    {
        int min = arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min)
            {
                min = arr[i];
            }
        }

        return min;
    }

    static int FindSum(int[] arr)
    {
        int sum = 0;

        foreach (int number in arr)
        {
            sum += number;
        }

        return sum;
    }

    static int LinearSearch(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == target)
            {
                return i;
            }
        }

        return -1;
    }

    static void ReverseArray(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            int temp = arr[left];

            arr[left] = arr[right];
            arr[right] = temp;

            left++;
            right--;
        }
    }
}
