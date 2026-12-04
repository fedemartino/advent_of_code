using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
                    //Console.WriteLine(wayPointArray[i].ToString() + wayPointArray[(i+j) % totalWaypoints].ToString() + ": " + j);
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
            Dictionary<char, List<char>> furthestWaypoint = new Dictionary<char, List<char>>();
            char[] wayPointArray = "vbgyor".ToCharArray();
            int totalWaypoints = wayPointArray.Length;
            for (int i = 0; i < wayPointArray.Length; i++)
            {
                char currentWaypoint = wayPointArray[i];
                furthestWaypoint[currentWaypoint] = new List<char>();
                for (int j = 0; j < wayPointArray.Length; j++)
                {
                    furthestWaypoint[currentWaypoint].Add(wayPointArray[(i+j) % totalWaypoints]);
                }
                Console.WriteLine(currentWaypoint + ": " + string.Join(", ", furthestWaypoint[currentWaypoint]));
            }
            char lastPos = 'r';
            var originalProgram = input[0];
            Dictionary<char, int> totalWaypointCount = new Dictionary<char, int>();
            foreach(char nextPos in originalProgram)
            {
                if (totalWaypointCount.ContainsKey(nextPos))
                {
                    totalWaypointCount[nextPos]++;
                }
                else
                {
                    totalWaypointCount[nextPos] = 1;
                }
            }
            string newProgram = "";
            for (int i=0; i<originalProgram.Length; i++)
            {
                bool foundNext = false;
                int j = 0;
                while (!foundNext)
                {
                    char furthestWaypointFromCurrent = furthestWaypoint[lastPos][j];
                    if (totalWaypointCount.ContainsKey(furthestWaypointFromCurrent) && totalWaypointCount[furthestWaypointFromCurrent] > 0)
                    {
                        newProgram += furthestWaypointFromCurrent;
                        totalWaypointCount[furthestWaypointFromCurrent]--;
                        lastPos = furthestWaypointFromCurrent;
                        foundNext = true;
                    }
                    else
                    {
                        j++;
                    }
                }
            }

            return InternalSolve1(new string[] { newProgram });
        }
    }
}