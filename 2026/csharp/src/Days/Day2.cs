using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Threading.Tasks;

namespace AdventOfCode
{
    public class Day2 : BasicPuzzle
    {
        private string waypoints = "roygbv";
        internal Dictionary<string, int> BuildDistanceMatrix()
        {
            Dictionary<string, int> distanceMatrix = new Dictionary<string, int>();
            char[] wayPointArray = waypoints.ToCharArray();
            int totalWaypoints = wayPointArray.Length;
            for (int i = 0; i < wayPointArray.Length; i++)
            {
                for (int j = 1; j <= wayPointArray.Length; j++)
                {
                    distanceMatrix[wayPointArray[i].ToString() + wayPointArray[(i+j) % totalWaypoints].ToString()] = j;
                    Console.WriteLine(wayPointArray[i].ToString() + wayPointArray[(i+j) % totalWaypoints].ToString() + ": " + j);
                }
            }
            return distanceMatrix;
        } 
        protected override string InternalSolve1(string[] input)
        {
            var distanceMatrix = BuildDistanceMatrix();
            char lastPos = 'r';
            int totalDistance = 0;
            foreach(char nextPos in input[0].ToCharArray())
            {
                totalDistance += distanceMatrix[lastPos.ToString() + nextPos.ToString()];
                lastPos = nextPos;
            }
            return totalDistance.ToString();
        }
        protected override string InternalSolve2(string[] input)
        {
            return "";
        }
    }
}