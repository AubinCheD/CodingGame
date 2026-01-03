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
        int n = int.Parse(Console.ReadLine());

        var lines = new List<string>();
        for (int i = 0; i < n; i++)
        {
            string m = Console.ReadLine();
            lines.Add(m);
        }

        PrintLines(lines);

        var positionsOfLettersA = GetPositionOfLetterA(lines);

        var paths = new List<TestPathFromA>();
        foreach(var positionsOfA in positionsOfLettersA)
        {
            paths.Add(BuildTree(lines, positionsOfA));
        }

        TestPathFromA correctPath = paths.FirstOrDefault();

        foreach(var path in paths)
        {
            if(CheckTree(path.Tree))
            {
                correctPath = path;
                break;
            }
        }

        PrintFinalGrid(correctPath.Tree, n);
    }


    static TestPathFromA BuildTree(List<string> lines, Tuple<int,int> positionsOfA)
    {
        var testPath = new TestPathFromA(positionsOfA.Item1, positionsOfA.Item2);

        char currentLetter = 'a';
        int currentLine = positionsOfA.Item1;
        int currentColumn = positionsOfA.Item2;

        BuildTreeRecursive(lines, testPath.Tree);

        CheckTree(testPath.Tree);

        return testPath;
    }

    //il faut pouvoir remonter l'arbre sur les erreurs ou supprimer les lettres de la grille, détruire le node père ?

    static void BuildTreeRecursive(List<string> lines, TreeNode node)
    {
        Console.Error.WriteLine($"CurrentLetter: {node.Letter}, Coord: [{node.Line_coord},{node.Column_coord}] NextLetter: {(char)(node.Letter + 1)}");
        if(node.Letter == 'z')
            return;

        char nextLetter = (char)(node.Letter + 1);

        //check up
        if(node.Line_coord>0 && lines[node.Line_coord-1][node.Column_coord] == nextLetter) 
        {
            var newNode = new TreeNode((char)nextLetter, node.Line_coord-1, node.Column_coord, node);
            node.NextLetters.Add(newNode);
            BuildTreeRecursive(lines, newNode);
        }
        //check down
        else if(node.Line_coord<lines.Count-1 && lines[node.Line_coord+1][node.Column_coord] == nextLetter) 
        {
            var newNode = new TreeNode((char)nextLetter, node.Line_coord+1, node.Column_coord, node);
            node.NextLetters.Add(newNode);
            BuildTreeRecursive(lines, newNode);
        }
        //check left
        else if(node.Column_coord>0 && lines[node.Line_coord][node.Column_coord-1] == nextLetter) 
        {
            var newNode = new TreeNode((char)nextLetter, node.Line_coord, node.Column_coord-1, node);
            node.NextLetters.Add(newNode);
            BuildTreeRecursive(lines, newNode);
        }
        //check right
        else if(node.Column_coord<lines.Count-1 && lines[node.Line_coord][node.Column_coord+1] == nextLetter) 
        {
            var newNode = new TreeNode((char)nextLetter, node.Line_coord, node.Column_coord+1, node);
            node.NextLetters.Add(newNode);
            BuildTreeRecursive(lines, newNode);
        }
        //no next letter, dead end
        else
        {
            //DestroyBranch(node);
        }
    }

    static void DestroyBranch(TreeNode deadEndNode)
    {
        if(deadEndNode != null || deadEndNode.PreviousLetter != null || deadEndNode.PreviousLetter.NextLetters.Count == 1)
            return;

        deadEndNode.PreviousLetter.NextLetters.Remove(deadEndNode);
        DestroyBranch(deadEndNode.PreviousLetter);
    }

    static bool CheckTree(TreeNode tree)
    {
        var currentNode = tree;
        while(currentNode != null && tree.Letter < 'z')
        {
            if(currentNode.Letter == 'z')
                return true;
            Console.Error.WriteLine($"{currentNode?.Letter}: [{currentNode?.Line_coord},{currentNode?.Column_coord}],  Children: {currentNode?.NextLetters?.Count}");
            currentNode = currentNode?.NextLetters?.FirstOrDefault();
        }
        return false;
    }

    static List<Tuple<int,int>> GetPositionOfLetterA(List<string> lines)
    {
        var res = new  List<Tuple<int,int>>();
        for(int i=0; i<lines.Count; i++) //x=
        {
           for(int j=0; j<lines.Count; j++)
           {
                if(lines[i][j] == 'a')
                    res.Add(new Tuple<int,int>(i, j));
           } 
        }

        foreach(var tup in res)
            Console.Error.WriteLine($"({tup.Item1},{tup.Item2})");
        return res;
    }

    static void PrintLines(List<string> lines)
    {
        Console.Error.WriteLine();
        foreach(var line in lines)
            Console.Error.WriteLine(line);
        Console.Error.WriteLine();
    }

    static void PrintFinalGrid(TreeNode tree, int gridSize)
    {
        Console.Error.WriteLine($"gridSize: {gridSize}");
        var grid = new List<string>();
        for(int i=0; i<gridSize; i++)
            grid.Add(new string('-', gridSize));
        
        var currentNode = tree;
        while(currentNode != null && tree.Letter < 'z')
        {
            StringBuilder sb = new StringBuilder(grid[currentNode.Line_coord]);
            sb[currentNode.Column_coord] = currentNode.Letter;
            grid[currentNode.Line_coord] = sb.ToString();

            currentNode = currentNode?.NextLetters.FirstOrDefault();
        }

        foreach(var line in grid)
            Console.WriteLine(line);                                                                 ////// UNCOMMENT
    }
}



class TestPathFromA
{
    public TreeNode Tree {get; set;}
    public bool PathIsCorrect {get;set;}

    public TestPathFromA(int line_A, int column_A)
    {
        Tree = new TreeNode('a', line_A, column_A, null);
    }
}

class TreeNode
{
    public char Letter {get;set;}

    public int Line_coord {get; set;}
    public int Column_coord {get; set;}

    public TreeNode PreviousLetter {get;set;}

    public List<TreeNode> NextLetters {get; private set;} = new List<TreeNode>();

    public TreeNode(char letter, int line_coord, int column_coord, TreeNode previousLetter)
    {
        Letter = letter;
        Line_coord = line_coord;
        Column_coord = column_coord;
        PreviousLetter = previousLetter;
    }
}