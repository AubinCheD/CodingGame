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
        string streamOfConsciousness = Console.ReadLine();
        int bustThreshold = int.Parse(Console.ReadLine());

        Console.Error.WriteLine($"thoughts: {streamOfConsciousness}");
        Console.Error.WriteLine($"bustThreshold: {bustThreshold}");

        var cardsAndValues = new Dictionary<char,int>();
        var cardsAlreadyPlayed = new Dictionary<char,int>();
        cardsAndValues.Add('A',1);
        cardsAlreadyPlayed.Add('A',0);
        for(int i = 2; i<10; i++)
        {
            cardsAndValues.Add(i.ToString().First(),i);
            cardsAlreadyPlayed.Add(i.ToString().First(),0);
        }
        cardsAndValues.Add('T',10);
        cardsAndValues.Add('J',10);
        cardsAndValues.Add('Q',10);
        cardsAndValues.Add('K',10);
        cardsAlreadyPlayed.Add('J',0);
        cardsAlreadyPlayed.Add('Q',0);
        cardsAlreadyPlayed.Add('K',0);
        cardsAlreadyPlayed.Add('T',0);


        var thoughts = streamOfConsciousness.Split('.');
        var usefulThoughts = new List<string>();

        foreach(var thought in thoughts)
        {
            var useful = true;
            foreach(var letter in thought)
            {
                if(!cardsAndValues.ContainsKey(letter))
                    useful = false;
            }
            if(useful)
                usefulThoughts.Add(thought);
        }

        foreach(var thought in usefulThoughts)
        {
            foreach(var letter in thought)
                cardsAlreadyPlayed[letter]++;
        }

        //calc probability
        int remainingCards = 52;
        cardsAlreadyPlayed.Keys.ToList().ForEach(x => remainingCards-=cardsAlreadyPlayed[x]);
        int numberOfCardsBelowThreshold = 0;
        foreach(var key in cardsAlreadyPlayed.Keys)
            if(cardsAndValues[key]<bustThreshold)
                numberOfCardsBelowThreshold+=(4-cardsAlreadyPlayed[key]);
        
        Console.Error.WriteLine($"remainingCards: {remainingCards}");
        Console.Error.WriteLine($"numberOfCardsBelowThreshold: {numberOfCardsBelowThreshold}");

        Console.WriteLine($"{Math.Round((double)numberOfCardsBelowThreshold/remainingCards*100)}%");
    }
}