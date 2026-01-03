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
        string MESSAGE = Console.ReadLine();

        Console.Error.WriteLine($"Message: {MESSAGE}");
        string messageBinary = "";

        foreach(var letter in MESSAGE)
        {
            var letterBinary = Convert.ToString((char)letter, 2);
            letterBinary = CompleteTo7bits(letterBinary);
            messageBinary += letterBinary;
        }

        var messageBinaryInGroupsOfZerosAndOnes = new List<string>();
        int i = 0;
        while(i < messageBinary.Length)
        {
            var group = "";
            var groupNumber = messageBinary[i];
            while(i < messageBinary.Length && groupNumber == messageBinary[i])
            {
                group += groupNumber;
                i++;
            }
            messageBinaryInGroupsOfZerosAndOnes.Add(group);
        }

        string result = "";
        foreach(var msg in messageBinaryInGroupsOfZerosAndOnes)
        {
            if(msg[0] == '0')
                result+= $"00 {msg} ";
            else
                result+= $"0 {new String('0', msg.Length)} ";
        }

        Console.WriteLine(result.TrimEnd());
    }

    static string CompleteTo7bits(string binaryString)
    {
        if(binaryString.Length < 7)
            binaryString = new String('0', 7-binaryString.Length)+ binaryString;
        return binaryString;
    }
}