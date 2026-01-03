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
        int nbFloors = int.Parse(inputs[0]); // number of floors
        int width = int.Parse(inputs[1]); // width of the area
        int nbRounds = int.Parse(inputs[2]); // maximum number of rounds
        int exitFloor = int.Parse(inputs[3]); // floor on which the exit is found
        int exitPos = int.Parse(inputs[4]); // position of the exit on its floor
        int nbTotalClones = int.Parse(inputs[5]); // number of generated clones
        int nbAdditionalElevators = int.Parse(inputs[6]); // ignore (always zero)
        int nbElevators = int.Parse(inputs[7]); // number of elevators


        Console.Error.WriteLine($"nbFloors {nbFloors}, width: {width}, nbRounds : {nbRounds}, exitFloor : {exitFloor}, exitPos : {exitPos}, nbTotalClones : {nbTotalClones}, nbElevators : {nbElevators}");


        var elevators = new List<Tuple<int,int>>(); //Floor, Pos
        for (int i = 0; i < nbElevators; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            int elevatorFloor = int.Parse(inputs[0]); // floor on which this elevator is found
            int elevatorPos = int.Parse(inputs[1]); // position of the elevator on its floor
            elevators.Add(new Tuple<int, int>(elevatorFloor, elevatorPos));
        }

        // game loop
        while (true)
        {
            inputs = Console.ReadLine().Split(' ');
            int cloneFloor = int.Parse(inputs[0]); // floor of the leading clone
            int clonePos = int.Parse(inputs[1]); // position of the leading clone on its floor
            string direction = inputs[2]; // direction of the leading clone: LEFT or RIGHT

            Console.Error.WriteLine($"floor {cloneFloor}, pos: {clonePos}, direction : {direction}");

            if(cloneFloor == -1 && clonePos == -1 && direction == "NONE")
                Console.WriteLine("WAIT");


            else if(elevators.Exists(x => x.Item1 == cloneFloor)) //floor has an elevator
            {
                Console.Error.WriteLine("CASE 1");
                var elevatorPos = elevators.First(x => x.Item1 == cloneFloor).Item2;
                Console.Error.WriteLine($"elevatorPos {elevatorPos}");

                if(direction=="RIGHT")
                {
                    Console.Error.WriteLine("CASE 1.1");
                    if(clonePos<=elevatorPos)
                        Console.WriteLine("WAIT");
                    else
                        Console.WriteLine("BLOCK");
                }
                else if(direction=="LEFT")
                {
                    Console.Error.WriteLine("CASE 1.2");
                    if(elevatorPos<=clonePos)
                        Console.WriteLine("WAIT");
                    else
                        Console.WriteLine("BLOCK");
                }
                else
                    Console.WriteLine("BLOCK"); 
            }
            else if(cloneFloor == exitFloor)
            {
                Console.Error.WriteLine("CASE 2");
                if(direction=="RIGHT")
                {
                    Console.Error.WriteLine("CASE 2.1");
                    if(clonePos<=exitPos)
                        Console.WriteLine("WAIT");
                    else
                        Console.WriteLine("BLOCK");
                }
                else if(direction=="LEFT")
                {
                    Console.Error.WriteLine("CASE 2.2");
                    if(exitPos<=clonePos)
                        Console.WriteLine("WAIT");
                    else
                        Console.WriteLine("BLOCK");
                }
                else
                    Console.WriteLine("BLOCK"); 
            }
            else
            {
                Console.Error.WriteLine("CASE 3");
                if(direction=="RIGHT" && clonePos < width - 1)
                    Console.WriteLine("WAIT");
                else if(direction=="LEFT" && clonePos > 0)
                    Console.WriteLine("WAIT");
                else
                    Console.WriteLine("BLOCK");
            }

        }
    }
}