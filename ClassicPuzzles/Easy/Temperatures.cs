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
        int n = int.Parse(Console.ReadLine()); // the number of temperatures to analyse
        string[] inputs = Console.ReadLine().Split(' ');

        if(n == 0){
            Console.WriteLine(0);
            return;
        }

        int closest = int.Parse(inputs[0]);
        Console.Error.WriteLine($"t: {closest}");
        Console.Error.WriteLine($"closest: {closest}");
        for (int i = 1; i < n; i++)
        {
            int t = int.Parse(inputs[i]);// a temperature expressed as an integer ranging from -273 to 5526
            Console.Error.WriteLine($"t: {t}");
            var diffT = Math.Abs(t);
            var diffClosest = Math.Abs(closest);
            if(t>0 && diffClosest == diffT)
                closest = t;
            if(diffT < diffClosest)
                closest = t;
            Console.Error.WriteLine($"closest: {closest}");
        }

        Console.WriteLine(closest);
    }
}