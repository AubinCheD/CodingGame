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
        string result = "";

        string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        string operation = Console.ReadLine();
        int shift = int.Parse(Console.ReadLine());
        var rotors = new List<string>();
        for (int i = 0; i < 3; i++)
            rotors.Add(Console.ReadLine());
        string message = Console.ReadLine();

        
        if(operation == "ENCODE")
        {
            //shift
            foreach(var letter in message)
            {
                int alphabetPosition = alphabet.IndexOf(letter);
                int newAlphabetPosition = (alphabetPosition + shift)%26;
                shift++;
                result+=alphabet.ElementAt(newAlphabetPosition);
            }

            foreach(var rotor in rotors)
            {
                var newResult = "";
                foreach(var letter in result)
                {
                    int alphabetPosition = alphabet.IndexOf(letter);
                    newResult += rotor.ElementAt(alphabetPosition);
                }
                result = newResult;
            }
        }
        else
        {
            rotors.Reverse();
            result = message;
            var newResult = "";
            foreach(var rotor in rotors)
            {
                newResult = "";
                foreach(var letter in result)
                {
                    int rotorPosition = rotor.IndexOf(letter);
                    newResult += alphabet.ElementAt(rotorPosition);
                }
                result = newResult;
            }

            //unshift
            newResult = "";
            foreach(var letter in result)
            {
                int alphabetPosition = alphabet.IndexOf(letter);
                int newAlphabetPosition = (alphabetPosition - shift)%26;
                if(newAlphabetPosition<0) newAlphabetPosition+=26;
                shift++;
                newResult+=alphabet.ElementAt(newAlphabetPosition);
            }
            result = newResult;
        }


        Console.WriteLine(result);
    }
}