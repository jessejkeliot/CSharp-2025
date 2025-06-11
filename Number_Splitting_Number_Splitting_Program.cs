namespace Number_Splitting;

class Program
{
    static void Main(string[] args)
    {
        List<long[]> test = splitDigits(35601);
        foreach (long[] item in test)
        {
            foreach (long numba in item)
            {
                Console.WriteLine(numba);
                Console.WriteLine(" ");
            }
            Console.WriteLine("\n");
        }
    }
    static List<long[]> splitDigits(long num)
    {
        List<long[]> permArray = new List<long[]>();
        string[] digitsArray = num.ToString().ToCharArray().Select(x => x.ToString()).ToArray();
        List<string> currentArray = digitsArray.ToList();
        List<string> staticArray = new List<string>();
        int staticCurrentSplitPointer = 0;

        while (currentArray.Count > 1)
        {
            staticArray = digitsArray[0..staticCurrentSplitPointer].ToList();
            currentArray = digitsArray[staticCurrentSplitPointer..(currentArray.Count)].ToList();

            int pointer = 1;
            while (pointer < currentArray.Count)
            {
                List<string> temp1 = currentArray.ToArray()[0..pointer].ToList();
                List<string> temp2 = currentArray.ToArray()[pointer..currentArray.Count].ToList();
                string t1 = string.Join("", temp1);
                string t2 = string.Join("", temp2);
                List<string> parts = new List<string>(staticArray) { t1, t2 };
                parts = parts.Where(n => !(n.StartsWith("0") && n.Length > 1)).ToList();
                permArray.Add(parts.Select(n => Int64.Parse(n)).ToArray());

                pointer++;
                //const parts = [...staticArray, t1, t2];
            }
            staticCurrentSplitPointer++;
        }
        return permArray;
    }
    static List<long[]> splitDigits2(long num)
    {
        List<long[]> permArray = new List<long[]>();
        string[] digitsArray = num.ToString().ToCharArray().Select(x => x.ToString()).ToArray();
        List<string> currentArray = digitsArray.ToList();
        List<string> staticArray = new List<string>();
        int staticCurrentSplitPointer = 0;

        while (staticCurrentSplitPointer < digitsArray.Length - 1)  // Make sure pointer stays valid
        {
            staticArray = digitsArray[0..staticCurrentSplitPointer].ToList();
            currentArray = digitsArray[staticCurrentSplitPointer..digitsArray.Length].ToList();

            int pointer = 1;
            while (pointer < currentArray.Count)
            {
                List<string> temp1 = currentArray.ToArray()[0..pointer].ToList();
                List<string> temp2 = currentArray.ToArray()[pointer..currentArray.Count].ToList();
                string t1 = string.Join("", temp1);
                string t2 = string.Join("", temp2);
                List<string> parts = new List<string>(staticArray) { t1, t2 };
                parts = parts.Where(n => !(n.StartsWith("0") && n.Length > 1)).ToList();
                permArray.Add(parts.Select(n => Int64.Parse(n)).ToArray());

                pointer++;
            }
            staticCurrentSplitPointer++;
        }
        return permArray;
    }
}


