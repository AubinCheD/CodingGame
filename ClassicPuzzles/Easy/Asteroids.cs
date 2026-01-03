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
        inputs = Console.ReadLine().Split(' ');
        int W = int.Parse(inputs[0]);
        int H = int.Parse(inputs[1]);
        int T1 = int.Parse(inputs[2]);
        int T2 = int.Parse(inputs[3]);
        int T3 = int.Parse(inputs[4]);

        Console.Error.WriteLine($"W: {W}, H: {H}, T1: {T1}, T2: {T2}, T3: {T3}");


        var picture1 = new List<string>();
        var picture2 = new List<string>();
        var picture3 = new List<string>();


        var matrix1 = new char[W,H]; //row, column
        var matrix2 = new char[W,H]; //row, column
        var matrix3 = new char[W,H]; //row, column
        for(int i=0; i<matrix3.GetLength(0); i++)
            for(int j=0; j<matrix3.GetLength(1); j++)
                matrix3[i,j] = '.';

        for (int i = 0; i < H; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            string firstPictureRow = inputs[0];
            string secondPictureRow = inputs[1];
            picture1.Add(firstPictureRow);
            picture2.Add(secondPictureRow);
        }

        PrintPicture(picture1);
        PrintPicture(picture2);

        FillMatrix(matrix1, picture1);
        FillMatrix(matrix2, picture2);

        FillNextMatrix(matrix1, matrix2, matrix3, T1, T2, T3);
        PrintFinalMatrix(matrix3);
    }

    static void FillNextMatrix(char[,] matrix1, char[,] matrix2, char[,] matrix3, int t1, int t2, int t3)
    {
        var nextPositions = GetNextAsteroidPositions(matrix1, matrix2, t1, t2, t3);
        foreach(var key in nextPositions.Keys)
        {   
            Console.Error.WriteLine($"{key}, x: {nextPositions[key].Item1}, y: {nextPositions[key].Item2}, Mx: {matrix3.GetLength(0)}, My: {matrix3.GetLength(1)}");
            if(nextPositions[key].Item1>=matrix3.GetLength(0) || nextPositions[key].Item2>=matrix3.GetLength(1) || nextPositions[key].Item1<0 || nextPositions[key].Item2<0)
                continue;
            var value = matrix3[nextPositions[key].Item1, nextPositions[key].Item2];
            if(value == '.' || key < value)
            {
                matrix3[nextPositions[key].Item1, nextPositions[key].Item2] = key;
                Console.Error.WriteLine($"{matrix3[nextPositions[key].Item1, nextPositions[key].Item2]}, x: {nextPositions[key].Item1}, y: {nextPositions[key].Item2}");
            }

        }
    }

    static Dictionary<char, Tuple<int,int>> GetNextAsteroidPositions(char[,] matrix1, char[,] matrix2, int t1, int t2, int t3)
    {
        var asteroidsPositionT1 = GetInitialAsteroidPositions(matrix1);
        var asteroidsPositionT2 = GetInitialAsteroidPositions(matrix2);

        var res = new Dictionary<char, Tuple<int,int>>();

        foreach(var key in asteroidsPositionT1.Keys)
        {
            var speedX = (decimal)(asteroidsPositionT2[key].Item1 - asteroidsPositionT1[key].Item1)/(decimal)(t2-t1);
            var speedY = (decimal)(asteroidsPositionT2[key].Item2 - asteroidsPositionT1[key].Item2)/(decimal)(t2-t1);
            var newX = (int)Math.Floor((decimal)asteroidsPositionT2[key].Item1 + speedX*(t3-t2));
            var newY = (int)Math.Floor((decimal)asteroidsPositionT2[key].Item2 + speedY*(t3-t2));

            Console.Error.WriteLine($"{key}, speedX: {speedX}, speedY: {speedY}, newX: {newX}, newY: {newY}");

            res.Add(key, new Tuple<int, int>(newX,newY));
        }
        return res;
    }

    static Dictionary<char, Tuple<int,int>> GetInitialAsteroidPositions(char[,] matrix)
    {
        var res = new Dictionary<char, Tuple<int,int>>();
        for(int i=0; i<matrix.GetLength(0); i++)
            for(int j=0; j<matrix.GetLength(1); j++)
                if(matrix[i,j] != '.' && !res.ContainsKey(matrix[i,j]))
                    res.Add(matrix[i,j], new Tuple<int, int>(i,j));
        return res;
    }

    static void PrintPicture(List<string> picture)
    {
        Console.Error.WriteLine();
        foreach(var line in picture)
            Console.Error.WriteLine(line);
    }

    static void PrintMatrix(char[,] matrix)
    {
        Console.Error.WriteLine();
        for(int i=0; i<matrix.GetLength(0); i++)
        {
            var line = "";
            for(int j=0; j<matrix.GetLength(1); j++)
            {
                line += matrix[i,j];
            }
            Console.Error.WriteLine(line);
        }
    }

    static void PrintFinalMatrix(char[,] matrix)
    {
        Console.Error.WriteLine();
        for(int i=0; i<matrix.GetLength(0); i++)
        {
            var line = "";
            for(int j=0; j<matrix.GetLength(1); j++)
            {
                line += matrix[i,j];
            }
            Console.WriteLine(line);
        }
    }

    static void FillMatrix(char[,] matrix, List<string> picture)
    {
        for(int i=0; i<picture.Count; i++)
            for(int j=0; j<picture[i].Length; j++)
                matrix[i,j] = picture[i][j];
    }
}