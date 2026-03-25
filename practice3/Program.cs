namespace practice3
{
    internal class Program
    {
        public static int LongestOnes(int[] nums, int k)
        {
            int left = 0;
            int maxLen = 0;
            int zeroCount = 0;
            for (int right = 0; right < nums.Length; right++)
            {
                if (nums[right] == 0) zeroCount++;
                while (zeroCount > k)
                {
                    if (nums[left] == 0) zeroCount--;
                    left++;
                }
                maxLen = Math.Max(maxLen, right - left + 1);
            }
            return maxLen;
        }
        static void Main(string[] args)
        {
            int[] array = { 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
            int result = LongestOnes(array, 3);
            Console.WriteLine(result);
        }
    }
}
