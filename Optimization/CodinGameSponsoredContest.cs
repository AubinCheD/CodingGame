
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
class Player
{
    static void Main(string[] args)
    {
        int firstInitInput = int.Parse(Console.ReadLine());
        int secondInitInput = int.Parse(Console.ReadLine());
        int numberOfPoints = int.Parse(Console.ReadLine()); // = number of 2 digit lines

        var history = new History(firstInitInput, secondInitInput, numberOfPoints);
        CharInputs chars = null;
        List<Point> points = null;
        char action = ' ';

        Console.Error.WriteLine($"Init values: [{firstInitInput}, {secondInitInput}, {numberOfPoints}]\n---------------------------------------\n");

        int loopNb = 0;
        // game loop
        while (true)
        {
            loopNb++;
            points = new List<Point>();

            //Either '#' or '_'
            char firstInput = Console.ReadLine().First();
            char secondInput = Console.ReadLine().First();
            char thirdInput = Console.ReadLine().First();
            char fourthInput = Console.ReadLine().First();

            chars = new CharInputs(firstInput, secondInput, thirdInput, fourthInput);

            for (int i = 0; i < numberOfPoints; i++)
            {
                string[] inputs = Console.ReadLine().Split(' ');
                int fifthInput = int.Parse(inputs[0]);
                int sixthInput = int.Parse(inputs[1]);

                points.Add(new Point(fifthInput, sixthInput));
            }

            if(loopNb == 60)
                Console.Error.WriteLine(history);

            action = PickActionRandom();
            Console.WriteLine(action);

            history.AddHistoryTurn(chars, points, action);


        }
    }

    //try each letter independently and analyse turn entries
    static char PickActionRandom()
    {
        var generator = new Random();
        var nb = generator.Next(5);
        char res = 'A';
        if(nb==0) return 'A';
        else if(nb==1) res = 'B';
        else if(nb==2) res =  'C';
        else if(nb==3) res =  'D';
        else if(nb==4) res =  'E';
        return res;
    }
}

class History
{
    public int InitValue1 {get;set;}
    public int InitValue2 {get;set;}
    public int NumberOfPoints {get;set;}

    public List<CharInputs> CharactersHistory {get; private set;} = new List<CharInputs>();
    
    public List<List<Point>> PointsHistory {get; private set;} = new List<List<Point>>();

    public List<char> ActionsHistory {get; private set;} = new List<char>();

    public History(int initValue1, int initValue2, int numberOfPoints) 
    {
        InitValue1 = initValue1;
        InitValue2 = initValue2;
        NumberOfPoints = numberOfPoints;
        for(int i =0; i<NumberOfPoints; i++)
            PointsHistory.Add(new List<Point>());
    }

    public void AddHistoryTurn(CharInputs chars, List<Point> points, char action)
    {
        CharactersHistory.Add(chars);
        for(int i=0; i<NumberOfPoints; i++)
            PointsHistory[i].Add(points[i]);
        ActionsHistory.Add(action);
    }
    
    public override string ToString() 
    { 
        string temp = $"[{InitValue1},{InitValue2},{NumberOfPoints}], Actions: {ActionsHistory.Count}, Chars: {CharactersHistory.Count}, Points: {PointsHistory.Count} -> length {PointsHistory[0].Count},\n";
        string res = "";

        if(ActionsHistory.Count>0)
        {
            res += $"{ActionsHistory[0]} -> {CharactersHistory[0]}";
            foreach(var list in PointsHistory)
                res += $" -> {list[0]}";
            res += "\n";
        }

        for(int i=1; i<ActionsHistory.Count; i++)
        {
            res += $"{ActionsHistory[i]}";
            
            if(CharactersHistory[i].One != CharactersHistory[0].One || 
                CharactersHistory[i].Two != CharactersHistory[0].Two ||
                    CharactersHistory[i].Three != CharactersHistory[0].Three ||
                        CharactersHistory[i].Four != CharactersHistory[0].Four)
                            res += $" -> {CharactersHistory[i]}";
            else
                res += " ->          ";

            foreach(var list in PointsHistory)
            {
                if(list[i].X != list[i-1].X || list[i].Y != list[i-1].Y)
                    res += $" -> {list[i]}";
                else
                    res += $" ->        ";
            }
            res += "\n";
        }

        return temp + res; 
    }
}

class CharInputs
{
   public char One {get;set;}
   public char Two {get;set;}
   public char Three {get;set;}
   public char Four {get;set;}

   public CharInputs(char a, char b, char c, char d) {One=a; Two=b; Three=c; Four=d;}

   public override string ToString() 
    { 
        return $"[{One} {Two} {Three} {Four}]";
    }
}

class Point
{
    public int X {get;set;}
    public int Y {get;set;}
    public Point(int x, int y) { X = x; Y = y; }

    public override string ToString() 
    { 
        var resX = X>9? $"{X}" : $" {X}";
        var resY = Y>9? $"{Y}" : $" {Y}";

        return $"[{resX},{resY}]"; 
    }
}