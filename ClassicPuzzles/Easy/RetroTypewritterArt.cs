using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Solution
{
    static void Main(string[] args)
    {
        string T = Console.ReadLine();

        var instructions = T.Split(' ');

        var result = "";
        var regexNumber = new Regex(@"\d+");
        var regexLetters = new Regex(@"\D");
        
        foreach(var instruction in instructions)
        {
            var characterSplit = regexNumber.Split(instruction);
            var numberSplit = regexLetters.Split(instruction);

            var number = numberSplit.FirstOrDefault(x => !string.IsNullOrEmpty(x));
            var numberInt = 0;
            if(number != null)
                Int32.TryParse(number, out numberInt);
            var character = characterSplit.FirstOrDefault(x => !string.IsNullOrEmpty(x));

            if(character == "nl")
                result += "\n";
            else if(character == "sp")
                result += new String(' ', numberInt);
            else if(character == "bS")
                result += new String('\\', numberInt);
            else if(character == "sQ")
                result += new String('\'', numberInt);
            else if(character == null)
            {
                Int32.TryParse(number.Substring(0, number.Length -1), out numberInt);
                var digit = instruction.Last();//case : only numbers
                result += new String(digit, numberInt);
            }
            else
                result += new String(character.First(), numberInt);
        }

        Console.WriteLine(result);
    }
}