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
        string[] inputs = Console.ReadLine().Split(' ');
        int W = int.Parse(inputs[0]);
        int H = int.Parse(inputs[1]);

        var allLines = new List<string>();
        var linesWithoutLabels = new List<string>();

        var topLabels = new List<string>();
        var bottomLabels = new List<string>();

        for (int i = 0; i < H; i++)
        {
            string line = Console.ReadLine();
            Console.Error.WriteLine(line);

            allLines.Add(line);
            if(i == 0) topLabels.AddRange(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            if(i == H-1) bottomLabels.AddRange(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            if(i!=0 && i!=H-1) linesWithoutLabels.Add(line);
        }


        //translate to matrix for readability
        Console.Error.WriteLine();
        var matrixRowSize = linesWithoutLabels.Count;
        var matrixColumnSize = topLabels.Count;

        var matrix = new int[matrixRowSize, matrixColumnSize];

        int rowIndex=0;
        foreach(var line in linesWithoutLabels)
        {
            var lineElements = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            int columnIndex = 0;

            foreach(var element in lineElements)
            {
                if(columnIndex>matrixColumnSize-1)
                    continue;
                if(element == "|") 
                {
                    matrix[rowIndex, columnIndex] = 0;
                    columnIndex++;
                }
                else //case element == "|--|"
                {
                    matrix[rowIndex, columnIndex] = 1;
                    matrix[rowIndex, columnIndex+1] = -1;
                    columnIndex += 2;
                }
            }

            rowIndex++;
        }

        Console.Error.WriteLine();
        for(int i = 0; i<matrixRowSize; i++)
        {
            var line = "(";
            for(int j=0; j<matrixColumnSize; j++)
            {
                if(matrix[i,j] == 0 || matrix[i,j] == 1)
                    line += $" {matrix[i,j]}";
                else
                    line += $"{matrix[i,j]}";
                if(j<matrixColumnSize-1)
                    line += ",";
            }
            line += ")";

            Console.Error.WriteLine(line);
        }

        //computeResults
        Console.Error.WriteLine();
        var results = new List<string>();

        for(int j=0; j<matrixColumnSize; j++)
        {
            var startingLabel = topLabels[j];
            int pathColumnIndex = j;
            for(int i = 0; i<matrixRowSize; i++)
                pathColumnIndex += matrix[i,pathColumnIndex];
                
            var endingLabel = bottomLabels[pathColumnIndex];

            Console.WriteLine($"{startingLabel}{endingLabel}");
        }
    }



    // A  B  C                     
    // |  |  |                     (0, 0, 0)
    // |--|  |                     (1,-1, 0)
    // |  |--|           -->       (0, 1,-1)
    // |  |--|       Matrix Form   (0, 1,-1)
    // |  |  |                     (0, 0, 0)
    // 1  2  3
}