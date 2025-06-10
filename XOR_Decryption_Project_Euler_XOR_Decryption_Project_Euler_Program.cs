namespace XOR_Decryption_Project_Euler;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello!");
        char[] alphabet = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
        StreamReader sr = new StreamReader("0059_cipher.txt");
        string text = File.ReadAllText("0059_cipher.txt");
        IEnumerable<int> numEnum = text.Split(",").Select(x => int.Parse(x));
        List<int> numList = numEnum.ToList();
        IEnumerable<char> charList = numList.Select(x => Convert.ToChar(x));
        for (int a = 0; a < 26; a++)
        {
            for (int b = 0; b < 26; b++)
            {
                for (int c = 0; c < 26; c++)
                {
                    char[] guessKey = { alphabet[a], alphabet[b], alphabet[c] };
                    int[] newIntList = new int[numList.Count()];

                    for (int i = 0; i < numList.Count(); i++)
                    {
                        newIntList[i] = numList[i] ^ guessKey[i % 3];
                    }
                    char[] newCharList = newIntList.Select(x => Convert.ToChar(x)).ToArray();
                    for (int i = 0; i < numList.Count() - 2; i++)
                    {
                        string sub = new string(newCharList, i, 3);
                        if (sub == "the")
                        {
                            Console.WriteLine($"FOUND one match: {new string(guessKey)}");

                        }
                    }
                }
            }
        }
        string key = "exp";
        int[] dnumlist = new int[numList.Count];
        int count = 0;
        for (int i = 0; i < numList.Count; i++)
        {
            dnumlist[i] = numList[i] ^ key[i % 3];
            count += dnumlist[i];
            Console.Write(Convert.ToChar(dnumlist[i]));
        }
        Console.WriteLine();
        Console.WriteLine(count);
    }
}

