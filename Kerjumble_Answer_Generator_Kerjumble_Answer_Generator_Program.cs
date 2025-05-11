using System.Text.Json;

namespace Kerjumble_Answer_Generator;
public static class ListExtensions
{
    private static Random rng = new Random();

    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1); // Get a random index between 0 and n
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Generating Questions");
        string filename = "definitions2.json";
        string questionsFilename = "questionsEdited.json";
        List<Question> questionList = new List<Question>();
        foreach (Definition d in importList(filename))
        { //making Qs
            questionList.Add(new Question(d.word, d.type, d.definition));
        }
        //make questionList into JSON file;
        using (StreamWriter sw = new StreamWriter(questionsFilename))
        {
            questionList.Shuffle();
            string json = JsonSerializer.Serialize(questionList, new JsonSerializerOptions { WriteIndented = true }); 
            sw.Write(json);
        }
        Console.WriteLine("Written Q's to " + questionsFilename);
        questionList[120].display();
    }
    static List<Definition> importList(string fn) {
        List<Definition> definitions = new List<Definition>();
        string jsonString = File.ReadAllText(fn);
        List<Definition> definitions1 = JsonSerializer.Deserialize<List<Definition>>(jsonString);
        if (definitions1 == null) {
            Console.WriteLine("Twere Null");
            return definitions;
        }
        return definitions1;
    }

    class Question {
        public string word { get; }
        public string type { get; }
        public string[] definitions { get; }

        public Question(string w, string t, string d) {
            word = w;
            type = t;
            definitions = generateShuffledDefinitions(d,7);
        }

        private string[] generateShuffledDefinitions(string definition, int n) {
            string[] defs = new string[n];
            defs[0] = definition;
            do
            {
                for (int i = 1; i < n; i++)
                {
                    defs[i] = shuffler(defs[i - 1]);
                }
            } while (checkNoRepeats(defs));
            return defs;
        }
        private bool checkNoRepeats(string[] defs) {
            for (int i = 0; i < defs.Length; i++)
            {
                for (int j = i+1; j < defs.Length; j++)
                {
                    if (defs[i] == defs[j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public void display() {
            Console.WriteLine(word);
            Console.WriteLine(type);
            foreach (var item in definitions)
            {
                Console.WriteLine(item);
            }
        }

        static string shuffler(string sentence)
        {
            if (string.IsNullOrEmpty(sentence))
            {
                Console.WriteLine("Warning: Tried to shuffle a null or empty sentence.");
                return "";
            }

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
    }
    class Definition
    {
        public string word { get; set; }
        public string type { get; set; }
        public string definition { get; set; }
    }
    public static string joinListToString(List<string> list)
    {
        string sentence = "";
        for (int i = 0; i < list.Count - 1; i++)
        {
            sentence += list[i] + " ";
        }
        sentence += list[list.Count - 1];
        return sentence;
    }
}

