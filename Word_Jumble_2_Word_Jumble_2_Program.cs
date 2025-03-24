using System.Collections.Generic;

namespace Word_Jumble_2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("You are playing Kerjumble maybe? I don't know the name yet");
        Meaning wdt = new Meaning("cat", "a sweet feline creature that is", "noun");
        Game game = new Game(6, wdt);
    }

    class Game
    {
        int guesses;
        Meaning wordplusmeaning;
        List<Tuple<int, int>> swapsList;
        string[] definitions;

        public Game(int g, Meaning m)
        {

            guesses = 6;
            wordplusmeaning = m;
            int nwords = wordplusmeaning.definition.Split(" ").Length;
            swapsList = generateSwapList(guesses, nwords);
            definitions = generateSwappedStrings(swapsList, m.definition);

            start();
        }

        private void start()
        {
            int guessesleft = guesses;
            Console.WriteLine("Starting game!\n");
            string guess = "";
            bool won = false;
            while (guessesleft > 0 && guess != wordplusmeaning.word)
            {
                string current = definitions[guessesleft - 1];
                string[] currentSplit = current.Split(" ");
                if (guessesleft != guesses)
                {
                    Console.WriteLine(currentSplit[swapsList[guessesleft].Item1]);
                    Console.WriteLine(currentSplit[swapsList[guessesleft].Item2]);
                }

                Console.WriteLine("What is the word\n");
                Console.WriteLine(wordplusmeaning.type);
                Console.WriteLine(definitions[guessesleft - 1]);
                bool guessValid = false;
                while (!guessValid) { 
                guess = Console.ReadLine();
                    guessValid = validateGuess(guess);
            }
                guessesleft--;
                if (guess == wordplusmeaning.word)
                {
                    won = true;
                }
                else
                {
                    Console.WriteLine("nope!\n");
                }
            }
            if (won) {
                Console.WriteLine("you took ");
                Console.Write(guesses - guessesleft);
            }
            else
            {
                Console.WriteLine("Almost!");
            }

        }

        public void displayAnswers() {
            for (int i = 0; i < guesses; i++)
            {
                string current = definitions[i];
                string[] currentSplit = current.Split(" ");
                if (i != 0)
                {
                    Console.WriteLine(currentSplit[swapsList[i].Item1]);
                    Console.WriteLine(currentSplit[swapsList[i].Item2]);
                }
                Console.WriteLine(definitions[i]);
                Console.WriteLine("\n");
            }
            foreach (var item in definitions)
            {
                Console.WriteLine(item);
            }
        }
    }

    class Meaning {
        public string word { get; set; }
        public string definition { get; set; }
        public string type { get; set; }

        public Meaning(string w, string d, string t) {
            word = w;
            definition = d;
            type = t;
        }

        public void displayWithoutWord() {
            //Where the lovely ui will go
            Console.WriteLine(word); //big letters
            Console.WriteLine(type);
            Console.WriteLine(definition);
        }
    }

    static bool validateGuess(string g) {
        return true;
    }


    static List<Tuple<int, int>> generateSwapList(int n, int nwords) {
        Random r = new Random();
        List<Tuple<int, int>> returnList = new List<Tuple<int, int>>();
        Tuple<int, int> previousTuple = Tuple.Create(0, 0);
        returnList.Add(previousTuple);
        int n1; int n2;
        for (int i = 0; i < n -1; i++)
        {
            do
            {
                n1 = r.Next(0, nwords - 1);
                n2 = r.Next(0, nwords - 1);
            }
            while (n1 == n2 || ((previousTuple.Item1 == n1 && previousTuple.Item1 == n2) || (previousTuple.Item1 == n2 && previousTuple.Item1 == n1)));
            Console.WriteLine(n1 ==n2);
            Console.WriteLine(n1);
            Console.WriteLine(n2);
            previousTuple = Tuple.Create(n1, n2);
            returnList.Add(previousTuple);
        }
        Console.WriteLine(returnList.Count);
        return returnList;
    }

    static string applySwap(string s, Tuple<int, int> swap) {
        string[] sentenceSplit = s.Split(" ");
        string s1 = sentenceSplit[swap.Item1];
        string s2 = sentenceSplit[swap.Item2];

        sentenceSplit[swap.Item1] = s2;
        sentenceSplit[swap.Item2] = s1;

        return joinListToString(sentenceSplit.ToList());
    }

    static string joinListToString(List<string> list)
    {
        string sentence = "";
        for (int i = 0; i < list.Count - 1; i++)
        {
            sentence += list[i] + " ";
        }
        sentence += list[list.Count - 1];
        return sentence;
    }
    static string[] generateSwappedStrings(List<Tuple<int, int>> swaps, string originalString) {
        int n = swaps.Count;
        string[] returnArray = new string[n];
        returnArray[0] = originalString;
        for (int i = 1; i < n; i++)
        {
            returnArray[i] = applySwap(returnArray[i - 1], swaps[i]);
        }
        return returnArray;
    }
}





