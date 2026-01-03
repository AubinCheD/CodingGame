using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 * ---
 * Hint: You can use the debug stream to print initialTX and initialTY, if Thor seems not follow your orders.
 **/
class Player
{
    static void Main(string[] args)
    {
        string[] inputs = Console.ReadLine().Split(' ');
        int lightX = int.Parse(inputs[0]); // the X position of the light of power
        int lightY = int.Parse(inputs[1]); // the Y position of the light of power
        int initialTX = int.Parse(inputs[2]); // Thor's starting X position
        int initialTY = int.Parse(inputs[3]); // Thor's starting Y position

        // game loop
        while (true)
        {
            int remainingTurns = int.Parse(Console.ReadLine()); // The remaining amount of turns Thor can move. Do not remove this line.

            int diffX = lightX - initialTX;
            int diffY = lightY - initialTY;

            //diffY>0 = 'S'  diffX>0 = 'E'
            if(diffX>0 && diffY>0)
            {
                Console.WriteLine("SE"); initialTX++; initialTY++;
            }
            else if (diffX>0 && diffY==0) {Console.WriteLine("E"); initialTX++;}
            else if (diffX>0 && diffY<0)
            {
                Console.WriteLine("NE");initialTX++;initialTY--;
            }
            else if (diffX==0 && diffY>0) {Console.WriteLine("S");initialTY++;}
            //else if (diffX==0 && diffY==0) {Console.WriteLine("SE");}
            else if (diffX==0 && diffY<0) {Console.WriteLine("N");initialTY--;}
            else if (diffX<0 && diffY>0)
            {
                Console.WriteLine("SW");initialTX--; initialTY++;
            }
            else if (diffX<0 && diffY==0) {Console.WriteLine("W");initialTX--;}
            else if (diffX<0 && diffY<0)
            {
                Console.WriteLine("NW");initialTX--; initialTY--;
            }

            // A single line providing the move to be made: N NE E SE S SW W or NW

        }
    }
}