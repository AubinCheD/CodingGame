using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Solution
{
    static void Main(string[] args)
    {
        int N = int.Parse(Console.ReadLine());

        var cells = new List<Cell>();

        for (int i = 0; i < N; i++)
        {
            string[] inputs = Console.ReadLine().Split(' ');
            string operation = inputs[0];
            string arg1 = inputs[1];
            string arg2 = inputs[2];

            cells.Add(new Cell(operation, arg1, arg2));
        }

        ComputeValues(cells);
        for (int i = 0; i < N; i++)
        {
            Console.WriteLine(cells[i].Value.Value);
        }
    }
    
    static void ComputeValues(List<Cell> cells)
    {
        foreach(var cell in cells)
        {
            ComputeValueForOneCell(cell, cells);
        }
    }

    static int ComputeValueForOneCell(Cell cell, List<Cell> cells)
    {
            if(cell.Value.HasValue)
                return cell.Value.Value;

            var arg1Value = 0;
            var arg2Value = 0;

            if(cell.Operation == "VALUE" && cell.Arg1IsRef) //case: arg1 is a ref and arg2 == '_';
                cell.Value = ComputeValueForOneCell(cells[cell.Arg1], cells);

            else
            {
                if(!cell.Arg1IsRef) arg1Value = cell.Arg1;
                else
                    arg1Value = ComputeValueForOneCell(cells[cell.Arg1], cells);
                if(!cell.Arg2IsRef) arg2Value = cell.Arg2;
                else
                    arg2Value = ComputeValueForOneCell(cells[cell.Arg2], cells);

                if(cell.Operation == "ADD")
                    cell.Value = arg1Value + arg2Value;
                if(cell.Operation == "SUB")
                    cell.Value = arg1Value - arg2Value;
                if(cell.Operation == "MULT")
                    cell.Value = arg1Value * arg2Value;
            }

            return cell.Value.Value;
    }

    class Cell
    {
        public Cell(string op, string arg1, string arg2)
        {
            Operation = op;
            Arg1String = arg1;
            Arg2String = arg2;
            Print();
            CheckForReferenceArguments();
        }

        public string Operation {get;set;}
        public int Arg1 {get;set;}
        public int Arg2 {get;set;}

        private string Arg1String {get;set;}
        private string Arg2String {get;set;}

        public bool Arg1IsRef {get;set;} = false;
        public bool Arg2IsRef {get;set;} = false;

        public int? Value {get;set;}

        private void CheckForReferenceArguments()
        {
            var numberRegex = new Regex("^-?[0-9]+");
            var referenceRegex = new Regex(@"\$[0-9]+");

            if(Arg2String == "_" && Operation == "VALUE")
            {
                if(!referenceRegex.IsMatch(Arg1String))
                    Value = Int32.Parse(Arg1String);
                else
                { 
                    Arg1 = Int32.Parse(Arg1String.Substring(1)); 
                    Arg1IsRef = true; 
                }
                return;
            }

            if(numberRegex.IsMatch(Arg1String)) Arg1 = Int32.Parse(Arg1String);
            else if(referenceRegex.IsMatch(Arg1String)) { Arg1 = Int32.Parse(Arg1String.Substring(1)); Arg1IsRef = true; }
            if(numberRegex.IsMatch(Arg2String)) Arg2 = Int32.Parse(Arg2String);
            else if(referenceRegex.IsMatch(Arg2String)) { Arg2 = Int32.Parse(Arg2String.Substring(1)); Arg2IsRef = true; }
        }

        private void Print()
        {
            Console.Error.WriteLine($"Operation: {Operation}, Arg1String: {Arg1String}, Arg1: {Arg1}, Arg2String: {Arg2String}, Arg2: {Arg2}");
        }
    }
}