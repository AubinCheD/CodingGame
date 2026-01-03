using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Solution
{
    static void Main(string[] args)
    {
        int N = int.Parse(Console.ReadLine());

        var resistors = new Dictionary<string,double>(); //name, value

        for (int i = 0; i < N; i++)
        {
            string[] inputs = Console.ReadLine().Split(' ');
            string name = inputs[0];
            int R = int.Parse(inputs[1]);

            if(!resistors.ContainsKey(name))
                resistors.Add(name, R);
        }

        Console.Error.WriteLine("indexesOfOpenParenthesis: ");
        foreach(var key in resistors.Keys)
            Console.Error.WriteLine($"{key}, {resistors[key]}");
        Console.Error.WriteLine("");

        string circuit = Console.ReadLine();

        Console.Error.WriteLine($"circuit: {circuit}");

        var circuitPieces = circuit.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        var numberOfOpenParentheses = circuitPieces.Count(x => x == "(");;
        var numberOfOpenBrackets = circuitPieces.Count(x => x == "[");

        Console.Error.WriteLine("indexesOfOpenParenthesis: ");
        circuitPieces.ForEach(x => Console.Error.Write($"{x},"));
        Console.Error.WriteLine("");

        //solve dumb way
        SolveDumbWay(circuitPieces, resistors);

        //solve recursively

        //solve with tree

        Console.WriteLine(Math.Round(Double.Parse(circuitPieces[0]), 1).ToString("#.0"));
    }

    static List<string> GetSubCircuit(List<string> circuit)//there may be more than 2 members within parenthesis
    {
        //if(circuit.Count == 4), there is no subcircuit
        return null;
    }



    static void SolveDumbWay(List<string> circuitPieces, Dictionary<string,double> resistors)
    {
        //dumb way (no graphs)
        while(circuitPieces.Count()>1)
        {
            //find all "simple" brakets or parentheses
            var indexesOfOpenParenthesis = GetIndexesOfStringInList("(", circuitPieces);
            var indexesOfCloseParenthesis = GetIndexesOfStringInList(")", circuitPieces);

            var indexesOfOpenBracket = GetIndexesOfStringInList("[", circuitPieces);
            var indexesOfCloseBracket = GetIndexesOfStringInList("]", circuitPieces);

            var numberOfOpenParentheses = circuitPieces.Count(x => x == "(");;
            var numberOfOpenBrackets = circuitPieces.Count(x => x == "[");

            if(numberOfOpenParentheses>0)
                ComputeSeries(circuitPieces, resistors);
            if(numberOfOpenBrackets>0)
                ComputeBrackets(circuitPieces, resistors);

            Console.Error.Write("New Circuit: ");
            circuitPieces.ForEach(x => Console.Error.Write($"{x} "));
            Console.Error.WriteLine();
        }
    }

    static void ComputeSeries(List<string> circuitPieces, Dictionary<string,double> resistors)
    {
        var indexesOfOpenParenthesis = GetIndexesOfStringInList("(", circuitPieces);
        for(int i=0; i<indexesOfOpenParenthesis.Count; i++)
        {
            var indexOfOpenParenthesis = indexesOfOpenParenthesis[i];
            var k=indexOfOpenParenthesis+1;
            var illegalCharacterFoundBeforeEndParenthesis = false;
            int indexOfCloseParenthesis = 0; 
            while(!illegalCharacterFoundBeforeEndParenthesis && k<circuitPieces.Count)
            {
                if(circuitPieces[k] == ")")
                {
                    indexOfCloseParenthesis = k;
                    break;
                }
                if(circuitPieces[k] == "(" || circuitPieces[k] == "[" || circuitPieces[k] == "]") illegalCharacterFoundBeforeEndParenthesis = true;
                k++;
            }
            Console.Error.WriteLine($"indexOfCloseParenthesis: {indexOfCloseParenthesis}");
            if(!illegalCharacterFoundBeforeEndParenthesis)
            {
                var resistance = .0;
                for(int p=indexOfOpenParenthesis+1; p<indexOfCloseParenthesis; p++)
                {
                    if(!resistors.ContainsKey(circuitPieces[p]))
                    {
                        resistance+=double.Parse(circuitPieces[p]);
                        Console.Error.WriteLine($"circuitPieces[p]: {double.Parse(circuitPieces[p])}");
                    }
                    else
                        resistance+=resistors[circuitPieces[p]];
                }
                circuitPieces[indexOfOpenParenthesis] = resistance.ToString();
                for(int p=indexOfCloseParenthesis; p>=indexOfOpenParenthesis+1; p--) //remove in inverse order because indexes change
                    circuitPieces.RemoveAt(p);
                break;
            }
        }
    }

    static void ComputeBrackets(List<string> circuitPieces, Dictionary<string,double> resistors)
    {
        var indexesOfOpenBracket = GetIndexesOfStringInList("[", circuitPieces);
        for(int i=0; i<indexesOfOpenBracket.Count; i++)
        {
            var indexOfOpenBracket = indexesOfOpenBracket[i];
            var k=indexOfOpenBracket+1;
            var illegalCharacterFoundBeforeEndBracket = false;
            int indexOfCloseBracket = 0;

            Console.Error.WriteLine($"indexOfOpenBracket: {indexOfOpenBracket}");

            while(!illegalCharacterFoundBeforeEndBracket && k<circuitPieces.Count)
            {
                if(circuitPieces[k] == "]") 
                {
                    indexOfCloseBracket = k;
                    break;
                }
                if(circuitPieces[k] == "[" || circuitPieces[k] == "(" || circuitPieces[k] == ")") illegalCharacterFoundBeforeEndBracket = true;
                k++;
            }
            Console.Error.WriteLine($"indexOfCloseBracket: {indexOfCloseBracket}");
            if(!illegalCharacterFoundBeforeEndBracket)
            {
                var resistance = .0;
                for(int p=indexOfOpenBracket+1; p<indexOfCloseBracket; p++)
                {
                    if(!resistors.ContainsKey(circuitPieces[p]))
                    {
                        resistance+=1.0/double.Parse(circuitPieces[p]);
                        Console.Error.WriteLine($"circuitPieces[p]: {double.Parse(circuitPieces[p])}");
                    }
                    else
                        resistance+=1.0/resistors[circuitPieces[p]];
                }
                circuitPieces[indexOfOpenBracket] = (1.0/resistance).ToString();
                for(int p=indexOfCloseBracket; p>=indexOfOpenBracket+1; p--) //remove in inverse order because indexes change
                    circuitPieces.RemoveAt(p);
                break;
            }
        }
    }

    static List<int> GetIndexesOfStringInList(string s, List<string> strings)
    {
        var res = new List<int>();
        for(int i=0; i<strings.Count; i++)
            if(strings[i] == s)
                res.Add(i);
        return res;
    }

}


class TreeNode<T>
{
    private readonly T _value;
    private readonly List<TreeNode<T>> _children = new List<TreeNode<T>>();

    public TreeNode(T value)
    {
        _value = value;
    }

    public TreeNode<T> this[int i]
    {
        get { return _children[i]; }
    }

    public TreeNode<T> Parent { get; private set; }

    public T Value { get { return _value; } }

    public ReadOnlyCollection<TreeNode<T>> Children
    {
        get { return _children.AsReadOnly(); }
    }

    public TreeNode<T> AddChild(T value)
    {
        var node = new TreeNode<T>(value) {Parent = this};
        _children.Add(node);
        return node;
    }

    public TreeNode<T>[] AddChildren(params T[] values)
    {
        return values.Select(AddChild).ToArray();
    }

    public bool RemoveChild(TreeNode<T> node)
    {
        return _children.Remove(node);
    }

    public void Traverse(Action<T> action)
    {
        action(Value);
        foreach (var child in _children)
            child.Traverse(action);
    }

    public IEnumerable<T> Flatten()
    {
        return new[] {Value}.Concat(_children.SelectMany(x => x.Flatten()));
    }
}