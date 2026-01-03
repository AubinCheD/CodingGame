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

        var myLists = new List<MyList>();

        for (int i = 0; i < n; i++)
        {
            string assignment = Console.ReadLine();
            Console.Error.WriteLine(assignment);
            myLists.Add(GetListFromAssignment(assignment));
        }
        string elementToPrint = Console.ReadLine();
        Console.Error.WriteLine(elementToPrint);

        Console.WriteLine(GetValue(elementToPrint, myLists));
    }

    static MyList GetListFromAssignment(string assignment)
    {
        var list = new MyList();

        var splitBracket = assignment.Split('[');

        list.Name = splitBracket.First();
        var numbers = assignment.Split('=').Last().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach(var n in numbers)
            list.Values.Add(int.Parse(n));

        var indexes = splitBracket.Last().Split(']').First().Split("..");
        list.StartIndex = int.Parse(indexes.First());
        list.EndIndex = int.Parse(indexes.Last());

        return list;
    }

    static int GetValue(string elementToPrint, List<MyList> lists)
    {
        var listName = elementToPrint.Split('[').First();

        var innerElement = elementToPrint.Substring(listName.Length + 1, elementToPrint.Length - (listName.Length + 2)) ;//+1 for the '[', +2 for both brackets : '[]'
        Console.Error.WriteLine($"innerElement: {innerElement}");
        var index = 0;
        if(!innerElement.Contains('['))
            index = int.Parse(innerElement);
        else
            index = GetValue(innerElement, lists);
        return lists.First(x => x.Name==listName).GetElement(index);
    }

    class MyList
    {
        public string Name {get;set;}
        public List<int> Values {get; private set;} = new List<int>();
        public int StartIndex {get;set;}
        public int EndIndex {get;set;}

        public int GetElement(int index)
        {
            return Values[index - StartIndex];
        }
    }
}