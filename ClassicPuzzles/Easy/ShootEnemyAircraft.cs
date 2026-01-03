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

        var rows = new List<string>();

        for (int i = 0; i < n; i++)
        {
            string line = Console.ReadLine();
            Console.Error.WriteLine(line);
            rows.Add(line);
        }

        var canonXPos = rows.Last().IndexOf('^');
        int rowSize = rows.First().Length;

        var planes = new List<Plane>();
        for(int i=0; i<n-1; i++)
            for(int j=0; j<rowSize; j++)
            {
                if(rows[i][j] == '<')
                    planes.Add(new Plane(j,i,-1));
                if(rows[i][j] == '>')
                    planes.Add(new Plane(j,i,1));
            }

        bool finished = false;

        while(!finished)
        {
            var shoot = false;
            foreach(var plane in planes)
            {
                if(n-plane.Y == Math.Abs(canonXPos - plane.X))
                {
                    shoot =true;
                    plane.MissileLaunched = true;
                    plane.NbTurnBeforeBeingShot = (n+1)-plane.Y; //n+1 because missile will appear next turn at position Y=n while plane while move +1 (or -1) along X axis
                    break;
                }
            }

            planes.ForEach(x => x.NextTurn());
            for(int i=planes.Count-1; i>=0;i--)
            {
                if(planes[i].MissileLaunched && planes[i].NbTurnBeforeBeingShot == 0 || planes[i].X < 0 || planes[i].X > rowSize-1)
                    planes.RemoveAt(i);
            }
            if(planes.Count == 0)
                finished = true;
            
            if(shoot)
                Console.WriteLine("SHOOT");
            if(!shoot && !planes.All(x => x.MissileLaunched))
                Console.WriteLine("WAIT");
        }
    }

    class Plane
    {
        public Plane(int x, int y, int dir)
        {
            X=x;Y=y;Direction=dir;
        }
        public int X {get;set;}
        public int Y {get;set;}
        public int Direction {get;set;} //-1 or 1

        public bool MissileLaunched = false;
        public int NbTurnBeforeBeingShot = 0;

        public void NextTurn()
        {
            X += Direction;
            if(MissileLaunched)
                NbTurnBeforeBeingShot --;
        }
    }
}