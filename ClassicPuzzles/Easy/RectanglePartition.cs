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
        string[] inputs;
        inputs = Console.ReadLine().Split(' ');
        int xLength = int.Parse(inputs[0]);
        int yLength = int.Parse(inputs[1]);
        int countX = int.Parse(inputs[2]);
        int countY = int.Parse(inputs[3]);

        var xPoints = new List<int>();
        var yPoints = new List<int>();

        inputs = Console.ReadLine().Split(' ');
        xPoints.Add(0);
        for (int i = 0; i < countX; i++)
        {
            xPoints.Add(int.Parse(inputs[i]));
        }
        xPoints.Add(xLength);
        yPoints.Add(0);
        inputs = Console.ReadLine().Split(' ');
        for (int i = 0; i < countY; i++)
        {
            yPoints.Add(int.Parse(inputs[i]));
        }
        yPoints.Add(yLength);


        Console.WriteLine(CalcSquares2(xPoints, yPoints));
    }



    static void PrintSquares(int xLength, int yLength, List<int> xPoints, List<int> yPoints)
    {
        //xLength+1 rows, yLength+1 columns to be drawed

        for(int i=0;i<yLength+1;i++)
        {
            var row = "";

            //first character on side
            if(yPoints.Contains(i)) row += i;
            else row += " ";

            foreach(int x in xPoints)
            {
                if(x!=0)
                {
                    if(yPoints.Contains(i)) row += new string('_', x);
                    else row += new string(' ', x);
                }

                if(i==0 && x!=0) row += x;
                else if(i==0 && x==0) row += " ";
                else row += "|";
            }

            Console.Error.WriteLine(row);

        }
    }

    static int CalcSquares(List<int> xPoints, List<int> yPoints)
    {
        int squareCount = 0;
        for(int yIndex=1; yIndex<yPoints.Count; yIndex++)
        {
            var yPoint = yPoints[yIndex];

            for(int yIndexTemp=0; yIndexTemp<yIndex; yIndexTemp++)
            {
                var yPointTemp = yPoints[yIndexTemp];
                var distanceY = yPoint - yPointTemp;

                for(int xIndex=1; xIndex<xPoints.Count; xIndex++)
                {
                    var xPoint = xPoints[xIndex];
                    for(int xIndexTemp=0; xIndexTemp<xIndex; xIndexTemp++)
                    {
                        var xPointTemp = xPoints[xIndexTemp];
                        var distanceX = xPoint - xPointTemp;

                        if(distanceX == distanceY) 
                        {
                            squareCount++;
                            // Console.Error.WriteLine($"Size: {distanceX}, x: {xPoint}, y: {yPoint}");
                        }
                    }
                }
            }
        }

        return squareCount;
    }


    //smarter way
    static int CalcSquares2(List<int> xPoints, List<int> yPoints)
    {
        var xSegments = new Dictionary<int,int>(); //List of all different segment sizes within x Axis  ex: [0,2,5,10] => [2,3,5,8,10] with their number of appearance
        var ySegments = new Dictionary<int,int>(); //List of all different segment sizes within x Axis  ex: [0,3,5] => [2,3,5] with their number of appearance

        //calc xSegments
        for(int xIndex=1; xIndex<xPoints.Count; xIndex++)
        {
            var xPoint = xPoints[xIndex];
            for(int xIndexTemp=0; xIndexTemp<xIndex; xIndexTemp++)
            {
                var xPointTemp = xPoints[xIndexTemp];
                var distanceX = xPoint - xPointTemp;

                if(!xSegments.ContainsKey(distanceX))
                    xSegments.Add(distanceX,1);
                else xSegments[distanceX]++;
            }
        }
        //calc ySegments
        for(int yIndex=1; yIndex<yPoints.Count; yIndex++)
        {
            var yPoint = yPoints[yIndex];
            for(int yIndexTemp=0; yIndexTemp<yIndex; yIndexTemp++)
            {
                var yPointTemp = yPoints[yIndexTemp];
                var distanceY = yPoint - yPointTemp;

                if(!ySegments.ContainsKey(distanceY))
                    ySegments.Add(distanceY,1);
                else ySegments[distanceY]++;
            }
        }

        int squareCount = 0;
        foreach(var xSegment in xSegments.Keys)
        {
            if(ySegments.ContainsKey(xSegment))
            {
                squareCount += xSegments[xSegment] * ySegments[xSegment];
            }
        }

        return squareCount;
    }


}