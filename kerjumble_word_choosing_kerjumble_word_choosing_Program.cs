using System.Text.Json;

namespace kerjumble_word_choosing;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        string questionsFilename = "definitions2.json";
        List <Definition> list1 = importList("definitions.json");
        List<Definition> list2 = new List<Definition>();
        char inp = '7';
        int counter = 0;
        foreach (var item in list1)
        {
            Console.WriteLine(counter + "/" + list1.Count());
            item.display();
            inp = Console.ReadKey().KeyChar;
            if (inp == 'y')
            {
                list2.Add(item);
            }
            counter++;
            Console.Clear();
        }
        Console.WriteLine("Now press enter to write this to the file");
        Console.ReadLine();
        using (StreamWriter sw = new StreamWriter(questionsFilename))
        {
            string json = JsonSerializer.Serialize(list2, new JsonSerializerOptions { WriteIndented = true });
            sw.Write(json);
        }
        Console.WriteLine("Written D's to " + questionsFilename);
    }
    static List<Definition> importList(string fn)
    {
        List<Definition> definitions = new List<Definition>();
        string jsonString = File.ReadAllText(fn);
        List<Definition> definitions1 = JsonSerializer.Deserialize<List<Definition>>(jsonString);
        if (definitions1 == null)
        {
            Console.WriteLine("Twere Null");
            return definitions;
        }
        return definitions1;
    }
    class Definition
    {
        public string word { get; set; }
        public string type { get; set; }
        public string definition { get; set; }
        public Definition() { }
        public Definition(string w, string t, string d) {
            word = w;
            type = t;
            definition = d;
        }
        public void display() {
            Console.WriteLine(word);
            Console.WriteLine(type);
            Console.WriteLine(definition);
        }
    }   
}

