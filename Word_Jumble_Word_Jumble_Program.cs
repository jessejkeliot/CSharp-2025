using static Word_Jumble.Program;

namespace Word_Jumble;


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine();

        Console.ReadLine();
        Game g = new Game(6);
        g.start();
    }



    static string shuffler(string sentence)
    {
        List<string> sentenceList = sentence.Split(" ").ToList<string>();
        Random rnd = new Random();
        int index1 = rnd.Next(0, sentenceList.Count - 1);
        int index2 = rnd.Next(0, sentenceList.Count - 1);
        while (index1 == index2)
        {
            index2 += 1;
            index2 %= (sentenceList.Count - 1);
        }
        string temp = sentenceList[index2];
        sentenceList[index2] = sentenceList[index1];
        sentenceList[index1] = temp;

        return joinListToString(sentenceList);
    }

    static string shuffler(string sentence, int multiplier)
    {
        List<string> sentenceList = sentence.Split(" ").ToList<string>();
        Random rnd = new Random();
        for (int i = 0; i < multiplier; i++)
        {
            int index1 = rnd.Next(0, sentenceList.Count - 1);
            int index2 = rnd.Next(0, sentenceList.Count - 1);
            while (index1 == index2)
            {
                index2 += 1;
                index2 %= (sentenceList.Count - 1);
            }
            string temp = sentenceList[index2];
            sentenceList[index2] = sentenceList[index1];
            sentenceList[index1] = temp;
        }
        return joinListToString(sentenceList);
    }

    static sentenceAndPrevIndex uniqueShuffler(sentenceAndPrevIndex previous) {
        List<string> sentenceList = previous.sentence.Split(" ").ToList<string>();
        Random rnd = new Random();
        int index1 = rnd.Next(0, sentenceList.Count - 1);
        while (index1 != previous.index)
        {
            index1 = rnd.Next(0, sentenceList.Count - 1);
        }
        int index2 = rnd.Next(0, sentenceList.Count - 1);
        while (index1 == index2)
        {
            index2 += 1;
            index2 %= (sentenceList.Count - 1);
        }
        string temp = sentenceList[index2];
        sentenceList[index2] = sentenceList[index1];
        sentenceList[index1] = temp;

        sentenceAndPrevIndex returnobject;
        returnobject.index = index1;
        returnobject.sentence = joinListToString(sentenceList);
        return returnobject;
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


    class Game
    {
        private Definition solutionDefinition;
        private ShuffledMeaning puzzle;
        private int guessesLeft;

        public Game(int n)
        {
            guessesLeft = n;
            solutionDefinition = new Definition("notice", "The act of noting or observing; perception or attention", "verb");
            puzzle = new ShuffledMeaning(solutionDefinition, guessesLeft);
            start();
        }

        public void start()
        {
            bool completed = false;
            while (guessesLeft != 0 && !completed)
            {
                Console.WriteLine("Definition: \n");
                Console.WriteLine(puzzle.meaningsShuffled[guessesLeft - 1]);
                Console.WriteLine(solutionDefinition.kind);
                Console.WriteLine("What is the word?");
                string guess = Console.ReadLine();
                if (guess == solutionDefinition.word)
                {
                    completed = true;
                }
                guessesLeft--;
            }
            if (completed)
            {
                Console.WriteLine("Congrats you won!");
            }
            else
            {
                Console.WriteLine("Sorry you lost. Better luck next time bud!");
            }
            Console.WriteLine("Press enter to restart");
            Console.ReadLine();
            restart();
        }

        void showInformation()
        {
            Console.WriteLine();
        }

        void restart()
        {
            start();
        }
    }

    class Definition
    {
        public string word;
        public string meaning;
        public string kind;

        public Definition(string w, string m, string k)
        {
            word = w;
            meaning = m;
            kind = k;
        }
    }

    class ShuffledMeaning
    {
        public Definition definition;
        public List<string> meaningsShuffled;

        public ShuffledMeaning(Definition d, int nguesses)
        {
            Random rnd = new Random();
            definition = d;
            string originalmeaning = definition.meaning;
            List<string> jumblejourney = new List<string>();
            jumblejourney.Add(originalmeaning);
            //on the final guess you will have the original definition in front of you.
            for (int i = 0; i < nguesses; i++)
            {
                originalmeaning = shuffler(originalmeaning, 1);
                jumblejourney.Add(originalmeaning);
                //Console.WriteLine(originalmeaning);
            }
            meaningsShuffled = jumblejourney;
        }
    }

    public struct sentenceAndPrevIndex {
        public string sentence;
        public int index;

        public sentenceAndPrevIndex(string s, int i) {
            sentence = s;
            index = i;
        }


    }




}


//static sentenceAndPrevIndex uniqueShuffler(sentenceAndPrevIndex previous)
//{
//    List<string> sentenceList = previous.sentence.Split(" ").ToList<string>();
//    Random rnd = new Random();
//    int index1 = rnd.Next(0, sentenceList.Count - 1);
//    while (index1 != previous.index)
//    {
//        index1 = rnd.Next(0, sentenceList.Count - 1);
//    }
//    int index2 = rnd.Next(0, sentenceList.Count - 1);
//    while (index1 == index2)
//    {
//        index2 += 1;
//        index2 %= (sentenceList.Count - 1);
//    }
//    string temp = sentenceList[index2];
//    sentenceList[index2] = sentenceList[index1];
//    sentenceList[index1] = temp;

//    sentenceAndPrevIndex returnobject;
//    returnobject.index = index1;
//    returnobject.sentence = joinListToString(sentenceList);
//    return returnobject;
//}