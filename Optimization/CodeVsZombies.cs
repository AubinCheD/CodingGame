using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/**
 * Save humans, destroy zombies!
 **/
class GameLoop
{
    private static List<Zombie> _zombies = new List<Zombie>();
    private static List<Human> _humans = new List<Human>();
    private static Player _player = null;

    static void Main(string[] args)
    {
        var gridWidth = 16000;
        var gridHeight = 9000;

        // game loop
        while (true)
        {
            GetInputs();
            PrintInputs();
            Console.Error.WriteLine($"");


            _humans.OrderBy(x => x.DistanceToPlayer);

            //need to run to the closest human that will not be attacked by zombies before player arrives
            //need to calc nb of turns left before first zombie/player arrive to human
            //need to know from zombie movement to which human he is going

            //ToImprove : If (humanToProtect is no longer targeted, go kill other zombies)
            //If only one zombie left or they are far away from at least 1 human, go kill them
            //if(one of the humans to protect has a lot of humans around him, protect the one with most humans around (in a 2000 circle))
            if(_humans.Any())
            {
                Human humanToProtect = _humans.First();
                for(int i=0;i<_humans.Count;i++)
                {
                    Console.Error.WriteLine($"{_humans[i].NbTurnsBeforePlayerCanArrive}, {_humans[i].NbTurnsBeforeZombieArrives}, {_humans[i].DistanceToPlayer}, {humanToProtect.DistanceToPlayer}");
                    if(_humans[i].IsFocusedByZombie && _humans[i].NbTurnsBeforePlayerCanArrive<_humans[i].NbTurnsBeforeZombieArrives && _humans[i].NbOtherHumansInRadius >= humanToProtect.NbOtherHumansInRadius/*&& _humans[i].DistanceToPlayer <= humanToProtect.DistanceToPlayer*/)
                    {
                        humanToProtect = _humans[i];
                    }
                }
                Console.WriteLine($"{humanToProtect.X} {humanToProtect.Y}");
            }
            else
                Console.WriteLine($"{_zombies.First().X} {_zombies.First().Y}"); // Your destination coordinates

        }
    }

    public static int CalcDistance(Character a, Character b)
    {   
        return (int)Math.Sqrt(Math.Pow(b.X - a.X,2) + Math.Pow(b.Y - a.Y,2));
    }

    private static void PrintInputs()
    {
        Console.Error.WriteLine($"Player : [{_player.X},{_player.Y}]");
        foreach(var h in _humans) Console.Error.WriteLine($"Human : [{h.X},{h.Y}], PlayerTurns: {h.NbTurnsBeforePlayerCanArrive}, ZombieTurns: {h.NbTurnsBeforeZombieArrives}, Focused: {h.IsFocusedByZombie}");
        foreach(var z in _zombies) Console.Error.WriteLine($"Zombie : [{z.X},{z.Y}] -> [{z.NextX},{z.NextY}]");
        Console.Error.WriteLine();
    }


    private static void GetInputs()
    {
        var inputs = Console.ReadLine().Split(' ');
        int x = int.Parse(inputs[0]);
        int y = int.Parse(inputs[1]);
        Console.Error.WriteLine($"Parsing: Player : [{x},{y}]");
        _player = new Player(0, x, y);

        var newHumans = new List<Human>();
        int humanCount = int.Parse(Console.ReadLine());
        for (int i = 0; i < humanCount; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            int humanId = int.Parse(inputs[0]);
            int humanX = int.Parse(inputs[1]);
            int humanY = int.Parse(inputs[2]);

            var human = new Human(humanId, humanX, humanY);
            human.CalcDistanceToPlayer(_player);
            newHumans.Add(human);
        }
        _humans = newHumans;

        var newZombies = new List<Zombie>();
        int zombieCount = int.Parse(Console.ReadLine());
        for (int i = 0; i < zombieCount; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            int zombieId = int.Parse(inputs[0]);
            int zombieX = int.Parse(inputs[1]);
            int zombieY = int.Parse(inputs[2]);
            int zombieXNext = int.Parse(inputs[3]);
            int zombieYNext = int.Parse(inputs[4]);

            newZombies.Add(new Zombie(zombieId, zombieX, zombieY, zombieXNext, zombieYNext));
        }
        _zombies = newZombies;

        //Calculate Nb humans within a 2000px radius of given human
        _humans.ForEach(x => x.CalcNbHumansWihtinRadius(_humans, _player.ShootingRadius));


        //Calculate Nb Turns before zombie arrives to each human
        foreach(var zombie in _zombies)
        {
            Console.Error.WriteLine();
            var (a,b) = zombie.GetStraightLineEquation(zombie.X,zombie.Y,zombie.NextX,zombie.NextY);
            var minDistance = double.PositiveInfinity;
            Console.Error.WriteLine($"y={a}X+{b}");
            Human targetedHuman = null;//within a radius of 20
            foreach(var h in _humans)
                Console.Error.WriteLine($"Human : [{h.X},{h.Y}]");
            foreach(var human in _humans)
            {
                Console.Error.WriteLine($"human.ID: {human.Id}, human.Y-20: {human.Y-20}, a*human.X+b: {a*human.X+b}, human.Y+20: {human.Y+20}");

                if(human.Y-20 <= a*human.X+b && a*human.X+b <= human.Y+20)
                {
                    var distance = CalcDistance(zombie, human);
                    if(distance < minDistance)
                    {
                        minDistance= distance;
                        targetedHuman = human;
                    }
                }
            }
            if(targetedHuman != null)
            {
                targetedHuman.IsFocusedByZombie = true; //modified in the liste ?
                targetedHuman.CalcNbTurnsBeforeZombieArrives(minDistance, zombie);
                var h = _humans.First(x => x.Id == targetedHuman.Id);
                Console.Error.WriteLine($"targetedHuman : [{targetedHuman.X},{targetedHuman.Y}], PlayerTurns: {targetedHuman.NbTurnsBeforePlayerCanArrive}, ZombieTurns: {targetedHuman.NbTurnsBeforeZombieArrives}, Focused: {targetedHuman.IsFocusedByZombie}");
                Console.Error.WriteLine($"targetedHuman In List: [{h.X},{h.Y}], PlayerTurns: {h.NbTurnsBeforePlayerCanArrive}, ZombieTurns: {h.NbTurnsBeforeZombieArrives}, Focused: {h.IsFocusedByZombie}");
            }
        }
        Console.Error.WriteLine();
    }
}

public class Character 
{
    public Character(int id, int x, int y)
    {
        Id=id;X=x;Y=y;
    }

    public int Id {get; set;}
    public int X {get; set;}
    public int Y {get; set;}

    public double DistanceToPlayer;

    public virtual void CalcDistanceToPlayer(Player player)
    {
       DistanceToPlayer = GameLoop.CalcDistance(this, player);//Math.Sqrt(Math.Pow(player.X - X,2) + Math.Pow(player.Y - Y,2));
    }

    public Tuple<double,double> GetStraightLineEquation(int x0, int y0, int x1, int y1) //y = ax + b => returns (a,b)
    {
        var a = (y1-y0)/(double)(x1-x0);
        var b = y0-a*x0;
        Console.Error.WriteLine($"GetStraightLineEquation: y={a}X+{b}, [x0,y0]=[{x0},{y0}], [x1,y1]=[{x1},{y1}]");
        return new Tuple<double, double>(a,b);
    }
}

public class MovingCharacter : Character
{
    public MovingCharacter(int id, int x, int y, int nextX, int nextY) : base(id, x, y)
    {
        NextX = nextX; NextY = nextY;
    }

    public int NextX {get; set;}
    public int NextY {get; set;}

    public virtual int Speed {get;set;}
}


public class Human : Character
{
    public Human(int id, int x, int y) : base(id, x, y){}

    public int NbTurnsBeforePlayerCanArrive {get; set;}
    public int NbTurnsBeforeZombieArrives {get; set;}
    public bool IsFocusedByZombie {get;set;} = false;

    public int NbOtherHumansInRadius {get; set;}

    public override void CalcDistanceToPlayer(Player player)
    {
       base.CalcDistanceToPlayer(player);
       NbTurnsBeforePlayerCanArrive = (int)Math.Ceiling(DistanceToPlayer / player.Speed);
    }

    public void CalcNbHumansWihtinRadius(List<Human> humans, int radius)
    {
        foreach(var human in humans)
        {
            if(Id != human.Id)
            {
                var distance = GameLoop.CalcDistance(this, human);
                if(distance <= radius)
                    NbOtherHumansInRadius++;
            }
        }
    }

    public void CalcNbTurnsBeforeZombieArrives(double distanceToZombie, Zombie zombie)
    {
        NbTurnsBeforeZombieArrives = (int)Math.Ceiling(distanceToZombie / zombie.Speed);
        Console.Error.WriteLine($"CalcNbTurnsBeforeZombieArrives: distanceToZombie: {distanceToZombie}, NbTurnsBeforeZombieArrives: {NbTurnsBeforeZombieArrives}");
    }
}

public class Zombie : MovingCharacter
{
    public Zombie(int id, int x, int y, int nextX, int nextY) : base(id, x, y, nextX, nextY){}
    public override int Speed => 400;
}

public class Player : MovingCharacter
{
    public Player(int id, int x, int y) : base(id, x, y, 0, 0){}

    public override int Speed => 1000;
    public int ShootingRadius => 2000;

    public void CalcNextCoordinates(int desiredNextX, int desiredNextY, int gridWidth, int gridHeigth) //we supposed desiredNextX and desiredNextX are within bounds
    {
        var distance = Math.Sqrt(Math.Pow(desiredNextX - X,2) + Math.Pow(desiredNextY - Y,2));
        if(distance <= 1000) {NextX = desiredNextX; NextY = desiredNextY;}
        else //need to calculate the straight line equation (y = ax+b)
        {
            Console.Error.WriteLine($"X: {X}, desiredNextX: {desiredNextX}, Y: {Y}, desiredNextY: {desiredNextY}");
            var (a,b) = GetStraightLineEquation(X,Y,desiredNextX,desiredNextY);

            Console.Error.WriteLine($"a: {a}, b: {b}");

            //we want (newX,newY) such that distance between (X,Y) and (newX,newY) == 1000
            //Math.Sqrt(Math.Pow(newX - X,2) + Math.Pow(newY - Y,2)) == 1000; where newY = a*newX+b
            //this leads to looking for solution to a2*newX²+b2*newX+c2=0 whith a2,b2,c2 = :
            var a2 = 1+Math.Pow(a,2);
            var b2 = a*(b-Y) - 2*X;
            var c2 = Math.Pow(X,2) + Math.Pow(b-Y,2) - Math.Pow(1000,2);

            var delta = Math.Pow(b2,2) - 4*a2*c2;

            Console.Error.WriteLine($"a2: {a2}, b2: {b2}, c2: {c2}, delta: {delta}");

            if(delta<0)
                return;
            else
            {
                var newX1 = (int)Math.Floor((-b2+Math.Sqrt(delta))/(2*a2));
                var newX2 = (int)Math.Floor((-b2-Math.Sqrt(delta))/(2*a2));
                NextX = newX1 >= 0 ? newX1 : newX2;
                NextY = (int)Math.Floor(a*NextX+b);

                var d2 = Math.Sqrt(Math.Pow(NextX - X,2) + Math.Pow(NextY - Y,2));
                Console.Error.WriteLine($"NextX: {NextX}, NextY: {NextY}, d: {d2}, desiredNextX: {desiredNextX}, desiredNextY: {desiredNextY}");
            }
        }
    }
}