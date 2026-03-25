namespace Practice2
{
    internal class Program
    {
        public static int FindLucky(int[] arr)
        {
            Array.Sort(arr);
            
            for(int i =  1; i < arr.Length; i++)
            {
                int fast = i;
                int slow = 0;
                int currentVal = arr[i];
                while (fast < arr.Length && arr[fast] == currentVal)
                {
                    slow++;
                    fast++;
                }
                if (slow + 1 == currentVal) return currentVal;
                i = fast;
            }
            return -1;
        }
        static void Main(string[] args)
        {
            int[] array = {0,1,5,1,1,3,5,5,5,4,3,3,7,5,4,3,8,9,7,3,2};
            int result = FindLucky(array);
            if (result == -1) Console.WriteLine("счастливых чисел нет");
            if (result>-1) Console.WriteLine($"счастливое число - {result}");
        }
    }
}
