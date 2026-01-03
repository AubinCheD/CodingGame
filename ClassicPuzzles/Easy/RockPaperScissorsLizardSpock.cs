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

        var players = new List<Player>();

        for (int i = 0; i < N; i++)
        {
            string[] inputs = Console.ReadLine().Split(' ');
            int NUMPLAYER = int.Parse(inputs[0]);
            string SIGNPLAYER = inputs[1];

            players.Add(new Player(NUMPLAYER, SIGNPLAYER));
        }

        var duels = new List<Duel>();

        for(int i=0; i<players.Count; i+=2)
            duels.Add(new Duel(players[i], players[i+1]));


        while(duels.Count>0)
        {
            Console.Error.WriteLine();
            foreach(var duel in duels)
            {
                duel.Play();
                Console.Error.WriteLine(duel);
            }

            if(duels.Count == 1)
                break;

            var winners = new List<Player>();
            foreach(var duel in duels)
                winners.Add(duel.Winner);

            var tempDuels = new List<Duel>();
            for(int i=0; i<winners.Count; i+=2)
                tempDuels.Add(new Duel(winners[i], winners[i+1]));
            duels = tempDuels;
        }

        var lastDuel = duels[0];
        var winner = lastDuel.Winner;

        Console.Error.WriteLine(lastDuel);

        Console.WriteLine(winner.Number);

        var losers = "";
        foreach(var duel in winner.Duels)
            losers += $"{duel.GetOpponent(winner).Number} ";

        Console.WriteLine(losers.TrimEnd());
    }
}


class Player
{
    public int Number {get; set;}
    public string Move {get; set;}

    public List<Duel> Duels {get; private set;} = new List<Duel>();

    public Player(int number, string move)
    {
        Number = number;
        Move = move;
    }


}

class Duel
{
    public Player Player1 {get; set;}
    public Player Player2 {get; set;}

    public Player Winner {get; private set;}

    public Duel(Player player1, Player player2)
    {
        Player1 = player1;
        Player2 = player2;
    }

    public Player GetOpponent(Player player)
    {
        if(player.Number == Player1.Number) return Player2;
        return Player1;
    }

    public void Play()
    {
        switch(Player1.Move)
        {
            case "R":
                if(Player2.Move == "C" || Player2.Move == "L")
                    Winner = Player1;
                else if(Player2.Move == "P" || Player2.Move == "S")
                    Winner = Player2;
                else 
                    Winner = Player1.Number < Player2.Number ? Player1 : Player2;
                break; 
            case "P":
                if(Player2.Move == "R" || Player2.Move == "S")
                    Winner = Player1;
                else if(Player2.Move == "C" || Player2.Move == "L")
                    Winner = Player2;
                else 
                    Winner = Player1.Number < Player2.Number ? Player1 : Player2;
                break;
            case "C":
                if(Player2.Move == "P" || Player2.Move == "L")
                    Winner = Player1;
                else if(Player2.Move == "S" || Player2.Move == "R")
                    Winner = Player2;
                else 
                    Winner = Player1.Number < Player2.Number ? Player1 : Player2;
                break;
            case "L":
                if(Player2.Move == "S" || Player2.Move == "P")
                    Winner = Player1;
                else if(Player2.Move == "R" || Player2.Move == "C")
                    Winner = Player2;
                else 
                    Winner = Player1.Number < Player2.Number ? Player1 : Player2;
                break;
            case "S":
                if(Player2.Move == "C" || Player2.Move == "R")
                    Winner = Player1;
                else if(Player2.Move == "L" || Player2.Move == "P")
                    Winner = Player2;
                else 
                    Winner = Player1.Number < Player2.Number ? Player1 : Player2;
                break;
        }

        Winner.Duels.Add(this);
    }

    public override string ToString()
    {
        return $"Duel => Player {Player1.Number} vs Player {Player2.Number}, {Player1.Move} vs {Player2.Move}, Winner is Player {Winner.Number}";
    }
}