using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        splitDigits(9801).ForEach(arr => Console.WriteLine(string.Join(", ", arr)));

        Console.WriteLine("Result: " + numberSplitting((long)Math.Pow(10, 4)));
    }

    static long euler(int n)
    {
        long count = 0;
        long limit = (long)Math.Pow(10, n);
        for (long index = 1; index < limit; index++)
        {
            count += f(index);
        }
        return count;
    }

    static long f(long num)
    {
        var result = new string(
            num.ToString()
                .Where(c => c != '0')
                .OrderBy(c => c)
                .ToArray()
        );
        return long.Parse(result);
    }

    static long digitFifthPowers()
    {
        Console.WriteLine("starting");
        long count = 0;
        long limit = (long)Math.Pow(10, 8);
        for (long index = 2; index < limit; index++)
        {
            long x = index.ToString()
                .Select(c => (long)Math.Pow(c - '0', 5))
                .Sum();

            if (x == index)
            {
                Console.WriteLine(index);
                count += index;
            }
        }
        return count;
    }

    static long numberSplitting(long N)
    {
        Console.WriteLine("starting numbersplitting");
        long count = 0;
        long limit = (long)Math.Sqrt(N);

        for (long x = 1; x <= limit; x++)
        {
            long sNumber = x * x;
            var splits = splitDigits(sNumber);
            foreach (var element in splits)
            {
                if (element.Sum() == x)
                {
                    count += sNumber;
                    Console.WriteLine($"Found one: {sNumber} [{string.Join(", ", element)}]");
                }
            }
        }

        Console.WriteLine("Finished");
        Console.WriteLine(count);
        return count;
    }

    static List<long[]> splitDigits(long num)
    {
        var permArray = new List<long[]>();
        var digitsArray = num.ToString().ToCharArray().Select(c => c.ToString()).ToArray();
        int maxNumSplits = digitsArray.Length - 1;

        List<string> currentArray = digitsArray.ToList();
        List<string> staticArray = new List<string>();
        int staticCurrentSplitPointer = 0;

        while (currentArray.Count > 1)
        {
            staticArray = digitsArray[0..staticCurrentSplitPointer].ToList();
            currentArray = digitsArray[staticCurrentSplitPointer..digitsArray.Length].ToList();

            int pointer = 1;
            while (pointer < currentArray.Count)
            {
                var temp1 = currentArray.GetRange(0, pointer);
                var temp2 = currentArray.GetRange(pointer, currentArray.Count - pointer);
                string t1 = string.Join("", temp1);
                string t2 = string.Join("", temp2);

                var parts = new List<string>(staticArray) { t1, t2 };
                parts = parts.Where(value => !(value.StartsWith("0") && value.Length > 1)).ToList();

                permArray.Add(parts.Select(long.Parse).ToArray());

                pointer++;
            }
            staticCurrentSplitPointer++;
        }
        return permArray;
    }
}

