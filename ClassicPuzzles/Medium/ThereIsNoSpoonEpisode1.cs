using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/**
 * Don't let the machines win. You are humanity's last hope...
 **/
class Player
{
    static void Main(string[] args)
    {
        var initTime = DateTime.Now;
        int width = int.Parse(Console.ReadLine()); // the number of cells on the X axis
        int height = int.Parse(Console.ReadLine()); // the number of cells on the Y axis

        Console.Error.WriteLine($"height : {height}, width: {width}");

        int x1,y1,x2,y2,x3,y3 = -1;
        
        var lines = new List<string>();
        for (int i = 0; i < height; i++)
        {
            var line = Console.ReadLine();
            lines.Add(line); // width characters, each either 0 or .
            Console.Error.WriteLine(line);
        }

        for (int i = 0; i < height; i++) //row => y
        {
            for(int j=0; j<width; j++) //column => x
            {
                x2 = y2 = x3 =y3 = -1;
                if(lines[i][j] == '0')//node
                {
                    Console.Error.WriteLine($"Node : {j}, {i}");
                    x1 = j; y1 = i;
                    for(int k = j+1; k<width; k++)
                        if(lines[i][k] == '0') {x2 = k; y2 = i; Console.Error.WriteLine($"rigthNode : {k}, {i}"); break;}
                    for(int k = i+1; k<height; k++)
                        if(lines[k][j] == '0') {x3 = j; y3 =k; Console.Error.WriteLine($"bottomNode : {j}, {k}"); break;}
                    Console.WriteLine($"{x1} {y1} {x2} {y2} {x3} {y3}");
                }
            }
        }


        Console.Error.WriteLine((DateTime.Now - initTime).TotalMilliseconds);
    }
}