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
        string row1 = Console.ReadLine();
        string row2 = Console.ReadLine();
        string row3 = Console.ReadLine();
        string allButtonsPressed = Console.ReadLine();

        Console.Error.WriteLine(row1);
        Console.Error.WriteLine(row2);
        Console.Error.WriteLine(row3);
        Console.Error.WriteLine(allButtonsPressed);
        Console.Error.WriteLine();

        var lines = new List<string>() {row1,row2,row3};

        var matrix = GetMatrix(lines);

        PrintGrid(matrix);

        foreach(char buttonPressed in allButtonsPressed)
            RunOperation(matrix, buttonPressed);
    

        Console.WriteLine(GetLastButtonPressed(matrix));
    }

    static char GetLastButtonPressed(List<List<int>> matrix)
    {
        string buttons = "123456789";
        foreach(var button in buttons)
        {
            var cloneMatrix = CloneMatrix(matrix);
            RunOperation(cloneMatrix, button);

            var res= CheckMatrix(cloneMatrix);

            if(CheckMatrix(cloneMatrix))
                return button;
        }
        return '0';
    }

    static void RunOperation(List<List<int>> matrix, char buttonPressed)
    {
        List<Cell> cellsToModify = null;
        switch (buttonPressed)
        {
            case '1':
                cellsToModify = new List<Cell>() {new Cell(0,0), new Cell(0,1), new Cell(1,0), new Cell(1,1)};
                break;
            case '3':
                cellsToModify = new List<Cell>() {new Cell(1,0), new Cell(2,0), new Cell(1,1), new Cell(2,1)};
                break;
            case '7':
                cellsToModify = new List<Cell>() {new Cell(0,1), new Cell(1,1), new Cell(0,2), new Cell(1,2)};
                break;
            case '9':
                cellsToModify = new List<Cell>() {new Cell(1,1), new Cell(2,1), new Cell(1,2), new Cell(2,2)};
                break;
                
            case '2':
                cellsToModify = new List<Cell>() {new Cell(0,0), new Cell(1,0), new Cell(2,0)};
                break;
            case '4':
                cellsToModify = new List<Cell>() {new Cell(0,0), new Cell(0,1), new Cell(0,2)};
                break;
            case '6':
                cellsToModify = new List<Cell>() {new Cell(2,0), new Cell(2,1), new Cell(2,2)};
                break;
            case '8':
                cellsToModify = new List<Cell>() {new Cell(0,2), new Cell(1,2), new Cell(2,2)};
                break;


            case '5':
                cellsToModify = new List<Cell>() {new Cell(1,0), new Cell(0,1), new Cell(1,2), new Cell(2,1), new Cell(1,1)};
                break;

        }

        foreach(var cell in cellsToModify)
        {
            matrix[cell.Column][cell.Line] *= -1;
        }

        Console.Error.WriteLine($"Button => {buttonPressed}");
        PrintGrid(matrix);
    }

    static bool CheckMatrix(List<List<int>> matrix)
    {
        var row1 = new List<int>(){1,1,1};
        var row2 = new List<int>(){1,-1,1};
        var row3 = new List<int>(){1,1,1};

        var correctMatrix = new List<List<int>>() {new List<int>(){1,1,1}, new List<int>(){1,-1,1}, new List<int>(){1,1,1} };
        
        for(int i=0; i<3; i++)
            for(int j=0; j<3;j++)
                if(matrix[i][j] != correctMatrix[i][j])
                    return false;
        return true;
    }


    //Lit = * = 1, Unlit = ~ = -1
    static List<List<int>> GetMatrix(List<string> lines)
    {
        var matrix = new List<List<int>>();
        foreach(var line in lines)
        {
            var lineWithoutSpace = RemoveWhitespace(line);
            var matrixLine = new List<int> {0,0,0};
            for(int i=0; i<lineWithoutSpace.Length; i++)
            {
                if(lineWithoutSpace[i] == '*')
                    matrixLine[i] = 1;
                else
                    matrixLine[i] = -1;
            }
            matrix.Add(matrixLine);
        }
        return matrix;
    }

    static List<List<int>> CloneMatrix(List<List<int>> matrix)
    {
        var newMatrix = new List<List<int>>();
        foreach(var line in matrix)
            newMatrix.Add(new List<int>(line));
        return newMatrix;
    }

    static string RemoveWhitespace(string input)
    {
        return new string(input.ToCharArray()
            .Where(c => !Char.IsWhiteSpace(c))
            .ToArray());
    }

    static void PrintGrid(List<List<int>> matrix)
    {
        foreach(var line in matrix)
        {
            for(int i=0; i<3; i++)
            {
                if(line[i] == -1)
                    Console.Error.Write('~');
                else
                    Console.Error.Write('*');
            }
            Console.Error.Write('\n');
        }
        Console.Error.Write('\n');
    }
}

class Cell
{
    public int Line{get;set;}
    public int Column{get;set;}

    public Cell(int line, int column)
    {
        Line= line;
        Column = column;
    }
}