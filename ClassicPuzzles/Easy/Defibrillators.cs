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
        string LON = Console.ReadLine();
        string LAT = Console.ReadLine();
        int N = int.Parse(Console.ReadLine());

        var debrillators = new List<Defibrillator>(); 

        for (int i = 0; i < N; i++)
        {
            string DEFIB = Console.ReadLine();
            var split = DEFIB.Split(';');
            Console.Error.WriteLine(Convert.ToDouble(split[4].Replace(',','.')));
            debrillators.Add(new Defibrillator(split[0], split[1], split[2], split[3], Convert.ToDouble(split[4].Replace(',','.')), Convert.ToDouble(split[5].Replace(',','.'))));
        }

        var closestDefib = GetClosestDefib(Convert.ToDouble(LON.Replace(',','.')), Convert.ToDouble(LAT.Replace(',','.')), debrillators);

        Console.WriteLine(closestDefib?.Name);
    }

    class Defibrillator
    {
        public Defibrillator(string id, string name, string address, string phoneNumber, double longitude, double latitude)
        {
            ID= id;
            Name = name;
            Address = address;
            PhoneNumber = phoneNumber;
            Longitude = longitude;
            Latitude = latitude;
        }
        public string ID {get; set;}
        public string Name {get; set;}
        public string Address {get; set;}
        public string PhoneNumber {get; set;}
        public double Longitude {get; set;}
        public double Latitude {get; set;}

    }

    static Defibrillator GetClosestDefib(double longitudeUser, double latitudeUser, List<Defibrillator> debrillators)
    {
        if(debrillators.Count == 0)
            return null;
        var closestDefib = debrillators[0];
        var closestDistance = ComputeDistance(longitudeUser, latitudeUser, closestDefib);
        for(int i=1; i<debrillators.Count; i++)
        {
            var distance = ComputeDistance(longitudeUser, latitudeUser, debrillators[i]);
            if(distance < closestDistance)
            {
                closestDefib = debrillators[i];
                closestDistance = distance;
            }
        }
        return closestDefib;
    }

    static double ComputeDistance(double longitudeUser, double latitudeUser, Defibrillator defib)
    {
        var x = (longitudeUser - defib.Longitude)*Math.Cos((latitudeUser+defib.Latitude)/2);
        var y = latitudeUser - defib.Latitude;
        return Math.Sqrt(Math.Pow(x,2)+Math.Pow(y,2))*6371;
    }
}