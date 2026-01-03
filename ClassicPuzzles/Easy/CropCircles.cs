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
        var instructions = Console.ReadLine().Split(' ').ToList();
        var cropField = new string[25, 19]; //y,x

        foreach(var instruction in instructions)
            Console.Error.WriteLine($"instruction: {instruction}");

        for(int i = 0; i<cropField.GetLength(0); i++)
            for(int j = 0; j<cropField.GetLength(1); j++)
                cropField[i,j] = "{}";

        DrawCircles(cropField, instructions);
        PrintCropField(cropField);
    }


    static void DrawCircles(string[,] cropField, List<string> instructions)
    {
        foreach(var instruction in instructions)
        {
            bool plant = false;
            bool plantMow = false;

            var xCenter = 0;
            var yCenter = 0;
            var diameter = .0;

            var newInstruction = instruction;

            if(instruction.Contains("PLANTMOW"))
            {
                plantMow = true;
                newInstruction = instruction.Substring(8);
            }
            else if(instruction.Contains("PLANT"))
            {
                plant = true;
                newInstruction = instruction.Substring(5);
            }

            xCenter = newInstruction[0] - 97; //to get position of letter in alphabet
            yCenter = newInstruction[1] - 97;
            Double.TryParse(newInstruction.Substring(2), out diameter);

            for(int i=0; i<cropField.GetLength(0); i++)
            {
                for(int j = 0; j<cropField.GetLength(1); j++)
                {
                    if(IsPointInTheCircle(diameter, xCenter, yCenter, j, i))
                    {
                        if(plant) cropField[i,j] = "{}";
                        else if(plantMow) cropField[i,j] = cropField[i,j] == "{}" ? "  " : "{}";
                        else cropField[i,j] = "  ";
                    } 
                }
            }

        }
    }

    static bool IsPointInTheCircle(double diameter, int xCenter, int yCenter, int xPoint, int yPoint)
    {
        var distanceBetweenPointAndCenter = Math.Sqrt(Math.Pow(xPoint - xCenter, 2) + Math.Pow(yPoint - yCenter, 2));
        return distanceBetweenPointAndCenter <= diameter/2;
    }

    static void PrintCropField(string[,] cropField)
    {
        string result = "";
        for(int i=0; i<cropField.GetLength(0); i++)
        {
            for(int j = 0; j<cropField.GetLength(1); j++)
            {
                result += cropField[i,j];
            }
             result += "\n";
        }
        result.TrimEnd('\r','\n');
        Console.WriteLine(result.Substring(0, result.Length-1));
    }
}