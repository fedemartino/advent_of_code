using System.Collections.Generic;
using System;
using System.Linq;
using System.Xml.Serialization;

namespace AdventOfCode
{
    public class Day1 : BasicPuzzle
    {
        protected override string InternalSolve1(string[] input)
        {
            var val = input.Select(int.Parse)
                    .GroupBy(x => x)
                    .OrderBy(g => false ? g.Count() : -g.Count())
                    .Take(3)
                    .Aggregate(1, (mul, g) => mul * g.Key);
            var list1 = input.Select(int.Parse)
                    .GroupBy(x => x);
            var list2 = list1.OrderBy(g => false ? g.Count() : -g.Count());
            var list3 = list2.Take(3);
            Dictionary<int, int> idList = new Dictionary<int, int>();
            Dictionary<int, int> inverseIdList = new Dictionary<int, int>();
            foreach (var line in input)
            {
                int id = Int32.Parse(line);
                if (idList.ContainsKey(id))
                {
                    idList[id]++;
                }
                else
                {
                    idList[id] = 1;
                }
            }
            foreach (var key in idList.Keys)
            {
                inverseIdList[idList[key]] = key;
            }
            List<int> valuesList = idList.Values.ToList<int>();
            valuesList.Sort();
            var val1 = inverseIdList[valuesList[valuesList.Count - 1]];
            var val2 = inverseIdList[valuesList[valuesList.Count - 2]];
            var val3 = inverseIdList[valuesList[valuesList.Count - 3]];
            int mult = val1 * val2 * val3;
            return mult.ToString();
        }
        protected override string InternalSolve2(string[] input)
        {
            return "";
        }
    }
}