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
        string[] inputs;
        int n = int.Parse(Console.ReadLine());
        int m = int.Parse(Console.ReadLine());
        var inputSignals = new List<Signal>();
        var logicalGates = new List<LogicalGate>();
        for (int i = 0; i < n; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            string inputName = inputs[0];
            string inputSignal = inputs[1];
            inputSignals.Add(new Signal(inputName, inputSignal));
            Console.Error.WriteLine($"inputName: {inputName}, inputSignal: {inputSignal}, length: {inputSignal.Length}");
        }
        for (int i = 0; i < m; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            string outputName = inputs[0];
            string type = inputs[1];
            string inputName1 = inputs[2];
            string inputName2 = inputs[3];
            logicalGates.Add(new LogicalGate(outputName, type, inputName1, inputName2));
            Console.Error.WriteLine($"outputName: {outputName}, type: {type}, inputName1: {inputName1}, inputName2: {inputName2}");
        }
        var signalLength = inputSignals[0].Representation.Length;
        foreach(var gate in logicalGates)
        {
            var ouputSignal = "";
            for(int i = 0; i<signalLength; i++)
            {
                var signalsNthPoints = new List<char>();
                var signal1 = inputSignals.First(x => x.Name == gate.Input1Name);
                var signal2 = inputSignals.First(x => x.Name == gate.Input2Name);
                signalsNthPoints.Add(signal1.Representation[i]);
                signalsNthPoints.Add(signal2.Representation[i]);

               ouputSignal += ComputeGate(gate.Type, signalsNthPoints);
            }

            Console.WriteLine($"{gate.Name} {ouputSignal}");
        }
    }

    class LogicalGate
    {
        public LogicalGate(string name, string type, string input1Name, string input2Name)
        {
            Name = name;
            Type = type;
            Input1Name = input1Name;
            Input2Name = input2Name;
        }

        public string Name {get;set;}
        public string Type {get;set;}
        public string Input1Name {get;set;}
        public string Input2Name {get;set;}
    }

    class Signal
    {
        public Signal(string name, string representation)
        {
            Name = name;
            Representation = representation;
        }

        public string Name {get;set;}
        public string Representation {get;set;}
    }


    static char ComputeGate(string gateType, List<char> inputSignalNthPoints)
    {
        var inputSignalNthPointsAsBool = new List<bool>();
        foreach(var sp in inputSignalNthPoints)
            inputSignalNthPointsAsBool.Add(sp == '-' ? true : false);

        bool result = false;

        if(gateType == "AND")
        {
            result = inputSignalNthPointsAsBool.All(x => x);
        }
        else if(gateType == "OR")
        {
            result = inputSignalNthPointsAsBool.Any(x => x);
        }
        else if(gateType == "XOR")
        {
            result = inputSignalNthPointsAsBool[0];
            for(int i = 1; i<inputSignalNthPointsAsBool.Count; i++)
                result = result ^ inputSignalNthPointsAsBool[i];

        }
        else if(gateType == "NAND") //true if at least 1 true and 1 false, false if all true
        {
            result = inputSignalNthPointsAsBool.Any(x => true) && inputSignalNthPointsAsBool.Any(x => !x);
        }
        else if(gateType == "NOR") //true if all false
        {
            result = inputSignalNthPointsAsBool.All(x => !x);
        }
        else if(gateType == "NXOR")
        {
            result = inputSignalNthPointsAsBool[0];
            for(int i = 1; i<inputSignalNthPointsAsBool.Count; i++)
                result = result ^ inputSignalNthPointsAsBool[i];
                result = !result;
        }

        return result ? '-' : '_';
    }
}