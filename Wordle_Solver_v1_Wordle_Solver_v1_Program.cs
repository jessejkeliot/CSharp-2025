using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Wordle_Solver_v1
{
    class Program
    {

        static void Main(string[] args)
        {
            string textFilePath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/5letterwords2023.txt";
            List<string> PossibleWords = ConvertTxt(textFilePath);

            textFilePath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/wordle-answers-alphabetical.txt";
            List<string> answers = ConvertTxt(textFilePath);

            bool backtesting = true; //change to true to initiate backtesting
            if (backtesting)
            {
                List<string> unadded = new List<string>();
                string[] startingWordsArray = { "crate", "slart", "salet", "crane", "drone", "adieu", "audio" };
                double[] startingWordAverages = new double[startingWordsArray.Length];

                for (int x = 0; x < startingWordsArray.Length; x++)
                {
                    int avCount = 0;
                    string start = startingWordsArray[x];
                    for (int i = answers.Count - 1; i >= 0; i--)
                    {
                        int g = WordleGame(start, PossibleWords, answers[i]);
                        if (g > 6)
                        {
                            unadded.Add(answers[i]);
                        }
                        else
                        {
                            avCount += g;
                        }
                    }
                    double average = Convert.ToDouble(avCount) / Convert.ToDouble(answers.Count);
                    startingWordAverages[x] = average;
                }
                Console.WriteLine("Printing failures");
                foreach (var item in unadded)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine($"There are {unadded.Count} failures");
                for (int i = 0; i < startingWordsArray.Length; i++)
                {
                    Console.WriteLine($"Average score for starting word: {startingWordsArray[i]} is {startingWordAverages[i]}");
                }

                
            }
            string inputWord;
            char[] lettercolours = new char[5];
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            LetterInfo[] LetterInfoArray = new LetterInfo[26];
            GivenLetterInfo[] inputColoursArray = new GivenLetterInfo[5];

            for (int i = 0; i < 26; i++)
            {
                LetterInfoArray[i] = new LetterInfo(alphabet[i], 0, 3, new List<int>(), new List<int>()); //letter, min, max, colour, (cant be?), (must be)
            } //sets defualt for all letters of the alphabet
            while (PossibleWords.Count > 1)
            {
                AskForWord();
                inputWord = GetMainMenuChoice();
                lettercolours = GetWordleOutput();
                for (int i = 0; i < 5; i++) { inputColoursArray[i] = new GivenLetterInfo(inputWord[i], lettercolours[i]); }
                //Set LetterInfo values accordingly.
                LetterInfoArray = UpdateLetterInfo(LetterInfoArray, inputColoursArray);
                foreach (var item in LetterInfoArray)
                {
                    item.Display();
                }
                PossibleWords = EfficientFilterWordList(PossibleWords, LetterInfoArray);
                Console.WriteLine(PossibleWords[0]);
            }
        }

        //Wordle game

        public static int WordleGame(string startWord, List<string> possibleWordList, string answer)
        {
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            LetterInfo[] LetterInfoArray = new LetterInfo[26];
            for (int i = 0; i < 26; i++)
            {
                LetterInfoArray[i] = new LetterInfo(alphabet[i], 0, 3, new List<int>(), new List<int>());
            }
            string userInput;
            string returnedColours;
            GivenLetterInfo[] inputColoursArray = new GivenLetterInfo[5];
            userInput = startWord;
            int round = 1;
            do
            {
                round++;
                returnedColours = GetWordleResult(userInput, answer);
                for (int i = 0; i < 5; i++)
                {
                    inputColoursArray[i] = new GivenLetterInfo(userInput[i], returnedColours[i]);
                }
                LetterInfoArray = UpdateLetterInfo(LetterInfoArray, inputColoursArray);
                possibleWordList = EfficientFilterWordList(possibleWordList, LetterInfoArray);
                if (possibleWordList.Count == 0)
                {
                    round = 100;
                    Console.WriteLine("failed");
                    userInput = answer;
                }
                else
                {
                    userInput = possibleWordList[0];
                }

            } while (userInput != answer);
            return round;
        }

        static string GetWordleResult(string uInput, string answer)
        {
            string[] colours = new string[5];
            List<char> answerList = answer.ToCharArray().ToList();
            List<char> yellowList = new List<char>();
            List<int> yellowIndexList = new List<int>();
            List<char> greenList = new List<char>();
            List<int> greenIndexList = new List<int>();
            for (int i = 0; i < 5; i++)
            {
                if (uInput[i] == answer[i]) //when green
                {
                    colours[i] = "1";
                    greenList.Add(uInput[i]);
                    greenIndexList.Add(i);
                    answerList.Remove(uInput[i]);
                }

            }
            for (int x = 0; x < 5; x++)
            {
                if (answerList.Contains(uInput[x]) && uInput[x] != answer[x]) //when yellow
                {
                    colours[x] = "2";
                    yellowList.Add(uInput[x]);
                    yellowIndexList.Add(x);
                    answerList.Remove(uInput[x]);
                }
                else
                {
                    colours[x] = "3";
                }

            }
            for (int i = 0; i < 5; i++)
            {
                if (uInput[i] == answer[i]) //when green
                {
                    colours[i] = "1";
                }

            }
            string colourString = "";
            foreach (var item in colours)
            {

                colourString += item.ToString();

            }
            return colourString;
        }

        //Checks that the word contains the right number of each letter
        {
            //Console.WriteLine("starting stage 1");
            List<string> NewWordList = new List<string>();
            int ruleCount;
            foreach (var word in wordList)
            {
                ruleCount = 0;
                LetterInfo[] wordObj = ConvertWord(word, LetterInfoArray);
                foreach (var letterInfo in LetterInfoArray)
                {
                    int letterCount = 0;
                    foreach (var letter in wordObj)
                    {
                        if (letter.letter == letterInfo.letter)
                        {
                            letterCount++;
                        }
                    }
                    if (letterCount >= letterInfo.min && letterCount <= letterInfo.max)
                    {
                        ruleCount++;
                    }
                }
                //Console.WriteLine(ruleCount);
                if (ruleCount == 26)
                {
                    //Console.WriteLine(word);
                    NewWordList.Add(word);
                }
            }
            return FilterStage2(NewWordList, LetterInfoArray);
        }

        public static List<string> FilterStage2(List<string> wordList, LetterInfo[] LetterInfoArray)
        //Checks that the word has all the green letters in the right place
        {
            //Console.WriteLine("starting stage 2");
            List<string> NewWordList = new List<string>();
            foreach (var word in wordList)
            {
                int totalMust = 0;
                int countMust = 0;
                foreach (var ltrObj in LetterInfoArray)
                {
                    foreach (int must in ltrObj.mustBeArray)
                    {
                        totalMust++;
                        if (word[must] == ltrObj.letter)
                        {
                            countMust++;
                        }
                    }
                }
                if (totalMust == countMust)
                {
                    //Console.WriteLine("added " + word);
                    NewWordList.Add(word);
                }

            }
            return FilterStage3(NewWordList, LetterInfoArray);
        }
        public static List<string> FilterStage3(List<string> wordList, LetterInfo[] LetterInfoArray)
        //Checks if in the word it has any yellow letters that cant be in that place
        {
            //Console.WriteLine("starting stage 3");
            List<string> NewWordList = new List<string>();
            int ruleCount = 0;
            foreach (var word in wordList)
            {
                ruleCount = 0;
                LetterInfo[] wordObj = ConvertWord(word, LetterInfoArray);
                for (int i = 0; i < 5; i++)
                {
                    int cantLetters = 0;
                    foreach (var cant in wordObj[i].cannotBeArray)
                    {
                        if (i == cant)
                        {
                            //Console.WriteLine("yellow letter in wrong place");
                            cantLetters++;
                        }
                    }
                    if (cantLetters > 0)
                    {
                        ruleCount++;
                    }

                }
                if (ruleCount == 0)
                {
                    //Console.WriteLine(word);
                    NewWordList.Add(word);
                }
            }
            return NewWordList;
        }

        public static List<string> EfficientFilterWordList(List<string> list1, LetterInfo[] LetterInfoArray)
        {
            List<string> final = FilterStage1(list1, LetterInfoArray);
            //The new word list travels down the call stack
            //Console.WriteLine($"Possible Words: {final.Count}");
            if (final.Count == 1)
            {
                Console.WriteLine(final[0]);
            }
            else
            {
                foreach (var item in final)
                {
                    //Console.WriteLine(item);
                }
            }
            return final;
        }

        public static LetterInfo[] ConvertWord(string word, LetterInfo[] infoArray)
        {
            LetterInfo[] wordArray = new LetterInfo[5];
            for (int i = 0; i < 5; i++)
            {
                foreach (var item in infoArray)
                {
                    if (item.letter == word[i])
                    {
                        wordArray[i] = item;
                    }
                }
            }
            return wordArray;
        }
        public static LetterInfo[] UpdateLetterInfo(LetterInfo[] current, GivenLetterInfo[] wordleOutput)
        {
            LetterInfo[] NewLetterInfoArray = new LetterInfo[26]; //adding to this array
            int[] colourcounts = new int[3];
            //update each letters max and min values
            for (int f = 0; f < 26; f++)
            {
                LetterInfo currentInfo = current[f];
                colourcounts[0] = 0; colourcounts[1] = 0; colourcounts[2] = 0;
                //[0] = green, [1] = yellow, [2] = grey
                bool isIN = false;
                for (int i = 0; i < 5; i++)
                {
                    GivenLetterInfo currentPair = wordleOutput[i];
                    if (currentInfo.letter == currentPair.letter)
                    {
                        isIN = true;
                        if (currentPair.colour == '1') //Green letter
                        {
                            currentInfo.AddMustIndex(i);
                            //Adds the green index to the must be position
                            colourcounts[0] += 1;
                        }
                        if (currentPair.colour == '2') //Yellow letter
                        {
                            currentInfo.AddCantIndex(i);
                            //Adds the yellow index to the cannot be position
                            colourcounts[1] += 1;
                        }
                        if (currentPair.colour == '3') //Grey letter
                        {
                            colourcounts[2] += 1;
                        }
                    }

                }


                // Set the values only if that letter was in
                if (isIN)
                {
                    currentInfo.SetMin(colourcounts[0] + colourcounts[1]);
                    //Minimum is always the amount of yellows +greens

                    if (colourcounts[0] + colourcounts[1] == 0 && colourcounts[2] > 0)
                    //Maximum is 0 if there are greys with no yellow or greens
                    {
                        currentInfo.SetMax(0);
                    }

                    if (colourcounts[0] + colourcounts[1] > 0 && colourcounts[2] > 0)
                    //Maximum is just amount of yellows + greens if there are greys
                    {
                        int temp = colourcounts[0] + colourcounts[1];
                        currentInfo.SetMax(temp);
                    }
                    //Console.WriteLine($"finished {currentInfo.letter}");
                }
                NewLetterInfoArray[f] = currentInfo;

            }
            return NewLetterInfoArray;
        }
        public static void AskForWord()
        {
            Console.WriteLine("Word Inputted: ");
        }
        public static char[] GetWordleOutput()
        {
            char[] colours = new char[5];
            Console.WriteLine("Enter a string corresponding to the colours wordle returned");
            Console.WriteLine("e.g. 12333 for green yellow black black black");
            string inp = Console.ReadLine();
            for (int i = 0; i < 5; i++)
            {
                colours[i] = inp[i];
            }
            return colours;
        }
        public static string GetMainMenuChoice()
        {
            string Choice;
            Choice = Console.ReadLine();
            Console.WriteLine();
            return Choice;
        }
        public static List<string> ConvertTxt(string filepath)
        {
            string line;
            List<string> LargeList = new List<string>();
            try
            {
                StreamReader sr = new StreamReader(filepath);
                line = sr.ReadLine();
                while (line != null)
                {
                    LargeList.Add(line);
                    line = sr.ReadLine();//next line
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            finally
            {
                Console.WriteLine("");
            }
            return LargeList;
        }

    }
    class LetterInfo : Letter
    {
        public int min;
        public int max;
        public List<int> mustBeArray = new List<int>();
        public List<int> cannotBeArray = new List<int>();
        public LetterInfo(char l, int minimum, int maximum, List<int> cant, List<int> must)
        {
            letter = l;
            min = minimum;
            max = maximum;
            mustBeArray = must;
            cannotBeArray = cant;
            if (maximum > 5)
            {
                max = 5;
            }
            if (min < 0)
            {
                min = 0;
            }
        }
        public void SetMin(int mn)
        {
            min = mn;
        }
        public void SetMax(int mx)
        {
            max = mx;
        }
        public void AddCantIndex(int i)
        {
            bool allow = true;
            foreach (var item in cannotBeArray)
            {
                if (i == item)
                {
                    allow = false;
                }
            }
            if (allow) { cannotBeArray.Add(i); }

        }
        public void AddMustIndex(int i)
        {
            bool allow = true;
            foreach (var item in mustBeArray)
            {
                if (i == item)
                {
                    allow = false; // no duplicated items in the list
                }
            }
            if (allow) { mustBeArray.Add(i); }
        }
        public void RemoveMustItem(int i)
        {
            mustBeArray.Remove(i);
        }
        public void Display()
        {
            string muststr = "";
            string cantstr = "";
            foreach (var item in mustBeArray)
            {
                muststr += item;
            }
            foreach (var item in cannotBeArray)
            {
                cantstr += item;
            }
            Console.WriteLine($"{letter} : min {min}, max {max}, must {muststr}, cant {cantstr}");
        }
    }

    class GivenLetterInfo : Letter
    {
        public char colour; //grey = 3, yellow = 2, green = 1, unknown = 0
        public GivenLetterInfo(char l, char col)
        {
            letter = l;
            colour = col;
        }
    }
    abstract class Letter
    {
        public char letter;
    }
}

