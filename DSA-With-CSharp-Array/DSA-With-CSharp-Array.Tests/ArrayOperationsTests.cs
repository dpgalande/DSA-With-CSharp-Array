namespace DSA_With_CSharp_Array.Tests
{
    public class ArrayOperationsTests
    {
        [Fact]
        public void FindMaximum_ReturnsLargestNumber()
        {
            int[] numbers = { 10, 50, 20, 90, 30 };

            int result = ArrayOperations.FindMaximum(numbers);

            Assert.Equal(90, result);
        }

        [Fact]
        public void FindMinimum_ReturnsSmallestNumber()
        {
            int[] numbers = { 10, 50, 20, 90, 30 };

            int result = ArrayOperations.FindMinimum(numbers);

            Assert.Equal(10, result);
        }

        [Fact]
        public void LinearSearch_ReturnsCorrectIndex()
        {
            int[] numbers = { 10, 20, 30, 40 };

            int result = ArrayOperations.LinearSearch(numbers, 30);

            Assert.Equal(2, result);
        }

        [Fact]
        public void LinearSearch_ReturnsMinusOneWhenNotFound()
        {
            int[] numbers = { 10, 20, 30 };

            int result = ArrayOperations.LinearSearch(numbers, 100);

            Assert.Equal(-1, result);
        }

        [Fact]
        public void FindMaximum_ThrowsForEmptyArray()
        {
            Assert.Throws<ArgumentException>(
                () => ArrayOperations.FindMaximum(Array.Empty<int>())
            );
        }
    }

}
