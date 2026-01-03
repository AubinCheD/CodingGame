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
        int w = int.Parse(Console.ReadLine());
        int h = int.Parse(Console.ReadLine());

        var matrix = new List<List<char>>();

        for (int i = 0; i < h; i++)
        {
            var line = Console.ReadLine();
            matrix.Add(new List<char>());
            foreach(var c in line)
                matrix[i].Add(c);
            Console.Error.WriteLine(line);
        }

        Console.Error.Write("\n\n");
        PrintGrid(matrix);

        var mines = GetMines(matrix);
        BuildGridTips(matrix, mines);

        PrintGridFinal(matrix);
    }

    static void PrintGrid(List<List<char>> grid)
    {
        for(int i=0; i<grid.Count; i++)
        {
            for(int j=0; j<grid[i].Count; j++)
                Console.Error.Write(grid[i][j]);
            Console.Error.Write('\n');
        }
        Console.Error.Write("\n\n");
    }

    static void PrintGridFinal(List<List<char>> grid)
    {
        for(int i=0; i<grid.Count; i++)
        {
            for(int j=0; j<grid[i].Count; j++)
                Console.Write(grid[i][j]);
            Console.Write('\n');
        }
    }

    static List<Cell> GetMines(List<List<char>> grid)
    {
        var mines = new List<Cell>();
        for(int i=0; i<grid.Count; i++)
            for(int j=0; j<grid[i].Count; j++)
                if(grid[i][j] == 'x')
                    mines.Add(new Cell(i,j));
        return mines;
    }

    static void BuildGridTips(List<List<char>> grid, List<Cell> mines)
    {
        foreach(var mine in mines)
        {
            //top left
            if(mine.Line != 0 && mine.Column != 0 && grid[mine.Line-1][mine.Column-1] != 'x')
                grid[mine.Line-1][mine.Column-1] = grid[mine.Line-1][mine.Column-1] == '.' ? '1' : ++grid[mine.Line-1][mine.Column-1];
            //top
            if(mine.Line != 0 && grid[mine.Line-1][mine.Column] != 'x')
                grid[mine.Line-1][mine.Column] = grid[mine.Line-1][mine.Column] == '.' ? '1' : ++grid[mine.Line-1][mine.Column];
            //top right
            if(mine.Line != 0 && mine.Column != grid[0].Count-1 && grid[mine.Line-1][mine.Column+1] != 'x')
                grid[mine.Line-1][mine.Column+1] = grid[mine.Line-1][mine.Column+1] == '.' ? '1' : ++grid[mine.Line-1][mine.Column+1];
            //right
            if(mine.Column != grid[0].Count-1 && grid[mine.Line][mine.Column+1] != 'x')
                grid[mine.Line][mine.Column+1] = grid[mine.Line][mine.Column+1] == '.' ? '1' : ++grid[mine.Line][mine.Column+1];
            //bottom right
            if(mine.Line != grid.Count-1 && mine.Column != grid[0].Count-1 && grid[mine.Line+1][mine.Column+1] != 'x')
                grid[mine.Line+1][mine.Column+1] = grid[mine.Line+1][mine.Column+1] == '.' ? '1' : ++grid[mine.Line+1][mine.Column+1];
            //bottom
            if(mine.Line != grid.Count-1 && grid[mine.Line+1][mine.Column] != 'x')
                grid[mine.Line+1][mine.Column] = grid[mine.Line+1][mine.Column] == '.' ? '1' : ++grid[mine.Line+1][mine.Column];
            //bottom left
            if(mine.Line != grid.Count-1 && mine.Column != 0 && grid[mine.Line+1][mine.Column-1] != 'x')
                grid[mine.Line+1][mine.Column-1] = grid[mine.Line+1][mine.Column-1] == '.' ? '1' : ++grid[mine.Line+1][mine.Column-1];
            //left
            if(mine.Column != 0 && grid[mine.Line][mine.Column-1] != 'x')
                grid[mine.Line][mine.Column-1] = grid[mine.Line][mine.Column-1] == '.' ? '1' : ++grid[mine.Line][mine.Column-1];
        }

        foreach(var mine in mines)
            grid[mine.Line][mine.Column] = '.';
    }
}

class Cell
{
    public int Line {get;set;}
    public int Column {get;set;}

    public Cell(int line, int column)
    {
        Line = line;
        Column = column;
    }
}