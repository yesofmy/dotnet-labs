using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a word: ");
        string word = Console.ReadLine() ?? "";

        int count = 0;

        Console.WriteLine("Positions of the letter 'i':");

        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == 'i' || word[i] == 'I')
            {
                count++;
                Console.WriteLine(i + 1);
            }
        }

        Console.WriteLine($"Number of letters 'i': {count}");
    }
}
