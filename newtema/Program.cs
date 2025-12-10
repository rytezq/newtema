using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace newtema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char letter = 'a';
            char digit = '2';
            char symbol = '$';

            char heart = '\u2665';
            Console.WriteLine(heart);

            char.IsLetter('H');
            char.IsDigit('3');
            char.ToLower('H');
            char.ToUpper('a');

            string name = "Damon";
            string group = "223 СИС";
            string emptyString = " ";
            Console.WriteLine(name + group + emptyString);
            Console.WriteLine($"Студент {name}, обучается в группе {group}");

            int len = group.Length;
            char firstLetter = name[0];

            string sentence = "Кот сидит на трубе";
            int position = sentence.IndexOf("сидит");
            bool contains = sentence.Contains("на");

            bool start = sentence.StartsWith("Кот");
            bool end = sentence.EndsWith("трубе");

            string mixed = "ПриВет";
            string lower = mixed.ToLower();
            Console.WriteLine(lower);
            Console.WriteLine(mixed.ToLower());

            string withSpaces = "    text    ";
            Console.WriteLine(withSpaces);
            Console.WriteLine(withSpaces.Trim());
            Console.WriteLine(withSpaces.TrimStart());
            Console.WriteLine(withSpaces.TrimEnd());

            string original = "Я люблю яблоки";
            string replaced = original.Replace("яблоки", "груши");
            Console.WriteLine(original);
            Console.WriteLine(replaced);

            string kanzTovars = "карандаш, ручка, линейка, тетрадь";
            string[] kanzTovArray = kanzTovars.Split(',');

            string[] words = { "Привет", "223", "группа" };
            string sentence1 = string.Join(" ", words);
            string sentence2 = string.Join(", ", words);
            Console.WriteLine(sentence1);
            Console.WriteLine(sentence2);

            StringBuilder sd = new StringBuilder();
            sd.Append("Hello");
            sd.Append(" ");
            sd.Append("world!!");

            sd.Insert(6, "lol");
            sd.Replace("lol", " kek");
            string finalstring = sd.ToString();
            Console.WriteLine(finalstring);

        }
    }
}
