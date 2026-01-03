using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Solution
{
    static void Main(string[] args)
    {
        int L = int.Parse(Console.ReadLine());
        int H = int.Parse(Console.ReadLine());

        Console.Error.WriteLine($"L :  {L}");
        Console.Error.WriteLine($"H :  {H}");

        string T = Console.ReadLine();
        string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ?";
        var asciiArtByLetter = new Dictionary<char, List<string>>(); //ex: 'A' and the list of rows for letter A in ascii art
        var ROWs = new List<string>();
        var rowsSplittedByLetter = new List<List<string>>();
        for (int i = 0; i < H; i++)
        {
            var row = Console.ReadLine();
            ROWs.Add(row);
            rowsSplittedByLetter.Add(GetAsciiForOneRowByLetter(row, L, 0).ToList());
        }

        //get ascii art for each letter
        for(int i = 0; i<letters.Length; i++)
        {   
            for (int j = 0; j < H; j++)
            {
                if(!asciiArtByLetter.ContainsKey(letters[i]))
                    asciiArtByLetter.Add(letters[i], new List<string>() {rowsSplittedByLetter[j][i]});
                else
                    asciiArtByLetter[letters[i]].Add(rowsSplittedByLetter[j][i]);
            }
        }

        Console.Error.WriteLine();
        for (int i = 0; i < H; i++)
        {
            Console.WriteLine(GetNthRowForResponse(T, i, L, 0, asciiArtByLetter));
        }
    }

    static IEnumerable<String> GetAsciiForOneRowByLetter(string row, int letterWidth, int numberOfCharsBetweenLetters)
    {
        int n = row.Length;
        int startingCharPos = 0;
        while(startingCharPos<n-1){
            var letter = row.Substring(startingCharPos, letterWidth);
            startingCharPos += letterWidth+numberOfCharsBetweenLetters;
            yield return letter;
        }
    }

    static string GetNthRowForResponse(string text, int rowNumber, int letterWidth,int numberOfCharsBetweenLetters, Dictionary<char, List<string>> asciiArtByLetter)
    {
        var row = "";
        text = text.ToUpper();
        foreach(char c in text)
        {
            if(65 <= c && c <=90)
                row += asciiArtByLetter[c][rowNumber];
            else
                row += asciiArtByLetter['?'][rowNumber];
            row += new String(' ', numberOfCharsBetweenLetters);
        }
        return row;
    }

    static void DisplayDictOfKeys(Dictionary<char, List<string>> asciiArtByLetter)
    {
        foreach(var key in asciiArtByLetter.Keys)
        {
            var asciiRows = asciiArtByLetter[key];
            Console.Error.WriteLine($"letter :  {key}");
            foreach(var row in asciiRows)
                Console.Error.WriteLine($"{row}");
        }
    }
}