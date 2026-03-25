namespace practiceTasks
{
    internal class Program
    {
        public static bool CanConstruct(string ransomNote, string magazine)
        {
            int rNPointer = 0;
            int mPointer = 0;
            char[] rNSymbols = ransomNote.ToCharArray();
            Array.Sort(rNSymbols);
            char[] mSymbols = magazine.ToCharArray();
            Array.Sort(mSymbols);
            while (rNPointer < rNSymbols.Length && mPointer < mSymbols.Length)
            {
                if (rNSymbols[rNPointer] == mSymbols[mPointer])
                {
                    rNPointer++;
                    mPointer++;
                }
                else if (mSymbols[mPointer] < rNSymbols[rNPointer])
                    mPointer++;
                else return false;
            }
            if (rNPointer == rNSymbols.Length) return true;
            else return false;
        }
        static void Main(string[] args)
        {
            string rN = "uoai";
            string m = "uiiaiouiiiai";
            bool result = CanConstruct(rN, m);
            Console.WriteLine($"первая строка - {rN}, вторая - {m}");
            if (result == true)
            Console.WriteLine("из букв 1 строки можно составить другую");
            else Console.WriteLine("из букв 1 строки нельзя составить другую");
        }
    }
}
