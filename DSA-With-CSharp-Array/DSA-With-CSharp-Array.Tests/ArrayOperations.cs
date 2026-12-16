namespace DSA_With_CSharp_Array.Tests
{

    public class ArrayOperations
    {
        public static int FindMaximum(int[] arr)
        {
            if (arr == null || arr.Length == 0)
                throw new ArgumentException("Array cannot be empty.");

            int max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                    max = arr[i];
            }

            return max;
        }

        public static int FindMinimum(int[] arr)
        {
            if (arr == null || arr.Length == 0)
                throw new ArgumentException("Array cannot be empty.");

            int min = arr[0];

            foreach (int number in arr)
            {
                if (number < min)
                    min = number;
            }

            return min;
        }

        public static int LinearSearch(int[] arr, int target)
        {
            if (arr == null)
                throw new ArgumentNullException(nameof(arr));

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                    return i;
            }

            return -1;
        }
    }

}
