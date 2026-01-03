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
        string[] inputs;
        inputs = Console.ReadLine().Split(' ');
        int W = int.Parse(inputs[0]); // width of the building.
        int H = int.Parse(inputs[1]); // height of the building.
        int N = int.Parse(Console.ReadLine()); // maximum number of turns before game over.
        inputs = Console.ReadLine().Split(' ');
        int X0 = int.Parse(inputs[0]);
        int Y0 = int.Parse(inputs[1]);

        var buildingLimitsTracker = new BuildingLimitsTracker(new Point(W-1,H-1), new BuildingLimits(0,W-1,0,H-1));
        var player = new Point(X0,Y0);
        Point previousPlayer = null;
        int loopNb = 0;

        Console.Error.WriteLine($"Initial values: [{W},{H}], {buildingLimitsTracker.InitialLimits}, Jumps: {N}, Player: {player}");

        // game loop
        while (true)
        {
            loopNb++;

            //PrintBuilding(W, H, player, previousPlayer);
            string bombDir = Console.ReadLine(); // the direction of the bombs from batman's current location (U, UR, R, DR, D, DL, L or UL)

            Console.Error.WriteLine($"Loop n°{loopNb} => BombDir: {bombDir}, Player: {player}, PreviousPlayer: {previousPlayer} --------------------------------------------\n");

            buildingLimitsTracker.SetNewLimits(player, bombDir);

            // the location of the next window Batman should jump to.
            previousPlayer = player;
            player = GetNextPlayerMove(buildingLimitsTracker);

            Console.WriteLine($"{player.X} {player.Y}");
        }
    }

    static void PrintBuilding(int W, int H, Point currentPlayer, Point previousPlayer)
    {
        string res = "";
        for(int i = 0; i<H; i++)
        {
            for(int j = 0; j<W; j++)
            {
                if(currentPlayer.X == j && currentPlayer.Y == i)
                    res += "P";
                else if(previousPlayer != null && previousPlayer.X == j && previousPlayer.Y == i)
                    res += "O";
                else
                    res += ".";
            }
            res +="\n";
        }
        Console.Error.WriteLine($"{res}\n\n");
    }

    static Point GetNextPlayerMove(BuildingLimitsTracker buildingLimitsTracker)
    {
        var limits = buildingLimitsTracker.CurrentLimits;
        
        var A = new Point(limits.Xmin, limits.Ymin);
        var B = new Point(limits.Xmax, limits.Ymax);

        var x = Math.Max(0, (int)Math.Round((A.X+B.X)/2m));
        var y = Math.Max(0, (int)Math.Round((A.Y+B.Y)/2m));

        //In case bomb is in the corner, makes us waste one less turn
        if(limits.BombDir == "U" && limits.Ymax == 3) y=1;
        else if(limits.BombDir == "D" && limits.Ymin == buildingLimitsTracker.InitialLimits.Y - 2) y=buildingLimitsTracker.InitialLimits.Y - 1;
        else if(limits.BombDir == "L" && limits.Xmax == 3) x=1;
        else if(limits.BombDir == "R" && limits.Xmin == buildingLimitsTracker.InitialLimits.Y - 2) x=buildingLimitsTracker.InitialLimits.X - 1;

        //General Case
        else if(limits.BombDir.Contains("U") && (y==A.Y || y==B.Y) && y>0) --y;
        else if(limits.BombDir.Contains("D") && (y==A.Y || y==B.Y) && y<buildingLimitsTracker.InitialLimits.Y) ++y;
        else if(limits.BombDir.Contains("L") && (x==A.X || x==B.X) && x>0) --x;
        else if(limits.BombDir.Contains("R") && (x==A.X || y==B.X) && x<buildingLimitsTracker.InitialLimits.X) ++x;

        var nextMove = new Point(x,y);

        Console.Error.WriteLine($"A: {A}, B: {B} => Middle {nextMove}");

        return nextMove;
    }
}

class BuildingLimitsTracker
{
    public Point InitialLimits {get;set;}
    public BuildingLimits CurrentLimits {get;set;}
    public BuildingLimits PreviousLimits {get;set;}

    public BuildingLimitsTracker(Point initialLimits, BuildingLimits currentLimits)
    {
        InitialLimits = initialLimits;
        CurrentLimits = currentLimits;
        PreviousLimits = null;
    }

    public void SetNewLimits(Point player, string bombDir)
    {
        PreviousLimits = CurrentLimits;

        BuildingLimits newLimits = null;

        switch(bombDir)
        {
            case "UL":
                newLimits = new BuildingLimits(PreviousLimits == null ? 0 : PreviousLimits.Xmin, player.X, PreviousLimits == null ? 0 : PreviousLimits.Ymin, player.Y, bombDir);
                break;
            case "U":
                newLimits = new BuildingLimits(player.X, player.X, PreviousLimits == null ? 0 : PreviousLimits.Ymin, player.Y, bombDir);
                break;
            case "UR":
                newLimits = new BuildingLimits(player.X, PreviousLimits == null ? InitialLimits.X : PreviousLimits.Xmax, PreviousLimits == null ? 0 : PreviousLimits.Ymin, player.Y, bombDir);
                break;
            case "R":
                newLimits = new BuildingLimits(player.X, PreviousLimits == null ? InitialLimits.X : PreviousLimits.Xmax, player.Y, player.Y, bombDir);
                break;
            case "DR":
                newLimits = new BuildingLimits(player.X, PreviousLimits == null ? InitialLimits.X : PreviousLimits.Xmax, player.Y, PreviousLimits == null ? InitialLimits.Y : PreviousLimits.Ymax, bombDir);
                break;
            case "D":
                newLimits = new BuildingLimits(player.X, player.X, player.Y, PreviousLimits == null ? InitialLimits.Y : PreviousLimits.Ymax, bombDir);
                break;
            case "DL":
                newLimits = new BuildingLimits(PreviousLimits == null ? 0 : PreviousLimits.Xmin, player.X, player.Y, PreviousLimits == null ? InitialLimits.Y : PreviousLimits.Ymax, bombDir);
                break;
            case "L":
                newLimits = new BuildingLimits(PreviousLimits == null ? 0 : PreviousLimits.Xmin, player.X, player.Y, player.Y, bombDir);
                break;
        }
        CurrentLimits = newLimits;
    }
}


class BuildingLimits
{
    public string BombDir {get;set;}

    public int Xmin {get;set;}
    public int Xmax {get;set;}
    public int Ymin {get;set;}
    public int Ymax {get;set;}

    public BuildingLimits(int xmin, int xmax, int ymin, int ymax, string bombDir = null)
    {
        Xmin = xmin; Xmax = xmax; Ymin = ymin; Ymax = ymax; BombDir = bombDir;
    }

    public override string ToString()
    {
        return $"[{Xmin},{Xmax}], [{Ymin},{Ymax}]";
    }
}

class Point
{
    public int X {get;set;}
    public int Y {get;set;}

    public Point(int x, int y) {X=x;Y=y;}

    public override string ToString()
    {
        return $"[{X},{Y}]";
    }
}