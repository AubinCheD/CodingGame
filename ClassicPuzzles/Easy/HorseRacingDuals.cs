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
        int N = int.Parse(Console.ReadLine());
        var powers = new List<int>();
        for (int i = 0; i < N; i++)
        {
            int pi = int.Parse(Console.ReadLine());
            powers.Add(pi);
        }

        powers.Sort();

        if(powers.Count < 2)
            return;
        
        var minPowerDiff = powers[1] - powers [0];

        for(int i = 2; i< powers.Count; i++)
        {
            var powerDiff = powers[i] - powers [i-1];
            if(powerDiff < minPowerDiff)
                minPowerDiff = powerDiff;
        }

        Console.WriteLine(minPowerDiff);
    }
}