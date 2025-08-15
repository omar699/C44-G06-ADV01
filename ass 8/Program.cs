namespace ass_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Range<int> range = new Range<int>(10, 20);
            Console.WriteLine(range.Length());
            Console.WriteLine(range.IsInRange(15));

            int[] numbers = { 1, 2, 3, 4, 5 };

            Range<int>.ArrayReversed(numbers);
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

        }
    }
}
