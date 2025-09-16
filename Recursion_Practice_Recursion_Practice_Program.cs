namespace Recursion_Practice;

class Program
{
    static void Main(string[] args)
    {
        int r = sumToN(100);
        Console.WriteLine(r);
    }
    //base case is 0;
    //recursive functino is n to 
    public static int sumToN(int n)
    {
        if (n == 0)
        {
            return 0;
        }
        else
        {
            return n + sumToN(n - 1);
        }
    }

}

