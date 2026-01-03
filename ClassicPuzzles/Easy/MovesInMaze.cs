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
    static List<string> lines = new List<string>();
    static void Main(string[] args)
    {
        string[] inputs = Console.ReadLine().Split(' ');
        int w = int.Parse(inputs[0]);
        int h = int.Parse(inputs[1]);

        for (int i = 0; i < h; i++)
        {
            string ROW = Console.ReadLine();
            lines.Add(ROW);
        }

        //print grid
        for (int i = 0; i < h; i++)
        {
            Console.Error.WriteLine(lines[i]);
        }
        Console.Error.WriteLine();
        Console.Error.WriteLine($"grid [2,1] : {lines[2][1]}, grid [1,2] : {lines[1][2]}");
        Console.Error.WriteLine();

        var startingPos = GetStartingPos();

        var startingNode = new TreeNode(startingPos.Item1, startingPos.Item2, 0, '0', null);


        //BuildTree1(startingNode);
        BuildTree2(new List<TreeNode>() {startingNode});


        for (int i = 0; i < h; i++)
        {
            Console.WriteLine(lines[i]);
        }
    }

    //need to check path by sizes, first all paths of size 1, then from these points again paths of size 1 etc

    static void BuildTree2(List<TreeNode> nodes)
    {
        int height = lines.Count;
        int width = lines[0].Length;

        var nextNodes = new List<TreeNode>();

        foreach(var node in nodes) //check next cells foreach node
        {
            if(lines[node.Line][node.Column] == 'Z') //longest possible path
                return;

            //check up
            var nextCellLine = node.Line == 0 ? height-1 : node.Line-1;    //get up cell line
            CheckNextPath2(nextCellLine, node.Column, node, nextNodes);

            //check down
            nextCellLine = node.Line == height-1 ? 0 : node.Line+1;    //get down cell line
            CheckNextPath2(nextCellLine, node.Column, node, nextNodes);

            //check left
            var nextCellColumn = node.Column == 0 ? width-1 : node.Column-1;    //get left cell column
            CheckNextPath2(node.Line, nextCellColumn, node, nextNodes);

            //check right
            nextCellColumn = node.Column == width-1 ? 0 : node.Column+1;    //get up right cell column
            CheckNextPath2(node.Line, nextCellColumn, node, nextNodes);
        }

        if(nextNodes.Count>0)
            BuildTree2(nextNodes);
    }

    static void CheckNextPath2(int nextLine, int nextColumn, TreeNode currentNode, List<TreeNode> nextNodes)
    {   
        if(lines[nextLine][nextColumn] != '#')
        {
            var newNode = new TreeNode(nextLine, nextColumn, currentNode.Value+1, GetNextChar(currentNode.ValueAsChar), currentNode);
            
            if(currentNode.IsNewPointAlreadyInPath(nextLine, nextColumn))    //Need to check that we don't loop / go backto a point already in the path
                return;

            if(lines[nextLine][nextColumn] != '.' && newNode.Value > GetValueFromChar(lines[nextLine][nextColumn])) //if the cell is already valid for another path and we find a shorter path
                return;

            ChangeGridValue(nextLine, nextColumn, newNode.ValueAsChar);
            currentNode.NextPoints.Add(newNode);
            nextNodes.Add(newNode);
        }
    }



    //old way, not good because we build the tree in maximum depth first
    static void BuildTree1(TreeNode node)
    {
        int height = lines.Count;
        int width = lines[0].Length;

        if(lines[node.Line][node.Column] == 'Z') //longest possible path
            return;

        //check up
        var nextCellLine = node.Line == 0 ? height-1 : node.Line-1;    //get up cell line
        CheckNextPath(nextCellLine, node.Column, node);

        //check down
        nextCellLine = node.Line == height-1 ? 0 : node.Line+1;    //get down cell line
        CheckNextPath(nextCellLine, node.Column, node);

        //check left
        var nextCellColumn = node.Column == 0 ? width-1 : node.Column-1;    //get left cell column
        CheckNextPath(node.Line, nextCellColumn, node);

        //check right
        nextCellColumn = node.Column == width-1 ? 0 : node.Column+1;    //get up right cell column
        CheckNextPath(node.Line, nextCellColumn, node);
    }

    static void CheckNextPath(int nextLine, int nextColumn, TreeNode currentNode)
    {   

        if(lines[nextLine][nextColumn] != '#')
        {

            var newNode = new TreeNode(nextLine, nextColumn, currentNode.Value+1, GetNextChar(currentNode.ValueAsChar), currentNode);
           
           if(currentNode.IsNewPointAlreadyInPath(nextLine, nextColumn))    //Need to check that we don't loop / go backto a point already in the path
                return;

            if(lines[nextLine][nextColumn] != '.' && newNode.Value > GetValueFromChar(lines[nextLine][nextColumn])) //if the cell is already valid for another path and we find a shorter path
                return;

            Console.Error.WriteLine($"lines[nextLine][nextColumn] != '.': {lines[nextLine][nextColumn] != '.' }, newNode.Value: {newNode.Value} > oldValue: {GetValueFromChar(lines[nextLine][nextColumn])}");
            ChangeGridValue(nextLine, nextColumn, newNode.ValueAsChar);
            Console.Error.WriteLine($"newValue {lines[nextLine][nextColumn]}");
            currentNode.NextPoints.Add(newNode);
            BuildTree1(newNode);
        }
    }

    static char GetNextChar(char value)
    {
        if(('0' <= value && value < '9') || ('A' <= value && value < 'Z'))
            value++;
        else if(value == '9')
            value = 'A';

        return value;
    }

    static int GetValueFromChar(char value)
    {
        int res = 0;
        if('0' <= value && value < '9')
            res = (int)value - 48;
        else if('A' <= value && value <= 'Z')
            res = (int)value - 65 + 10;

        return res;
    }

    static void ChangeGridValue(int line, int column, char newValue)
    {
        var sb = new StringBuilder(lines[line]);
        sb[column] = newValue;
        lines[line] = sb.ToString();
    }


    static Tuple<int,int> GetStartingPos()
    {
        var width = lines[0].Length;

        Tuple<int, int> res = new Tuple<int, int>(0,0);

        for(int i = 0; i < lines.Count; i++)
            for(int j = 0; j<width; j++)
                if(lines[i][j] == 'S')
                {
                    res = new Tuple<int, int>(i,j);
                    ChangeGridValue(i, j, '0');
                    break;
                }
        return res;
    }
}

class TreeNode
{
    public int Line {get;set;}
    public int Column {get;set;}

    public int Value {get;set;}
    public char ValueAsChar {get;set;}

    public TreeNode PreviousNode {get;set;}

    public TreeNode(int line, int column, int value, char valueAsChar, TreeNode previousNode)
    {
        Line=line;
        Column = column;
        Value = value;
        ValueAsChar = valueAsChar;
        PreviousNode = previousNode;
        if(previousNode != null)
            Path.Add(new Point(PreviousNode.Line, PreviousNode.Column));
    }
    public List<TreeNode> NextPoints {get; private set;} = new List<TreeNode>();

    public List<Point> Path {get; private set;} = new List<Point>();

    public bool IsNewPointAlreadyInPath(int line, int column)
    {
        return Path.Exists(x => x.Line == line && x.Column == column);
    }
}

class Point
{
    public int Line {get;set;}
    public int Column {get;set;}

    public Point(int line, int column)
    {
        Line=line;
        Column = column;
    }
}