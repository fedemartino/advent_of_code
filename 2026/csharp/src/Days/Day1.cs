using System.Collections.Generic;
using System;
using System.Linq;
using System.Xml.Serialization;

namespace AdventOfCode
{
    class Crate
    {
        public int Id { get; set; }
        public int Count { get; set; }
    }
    public class Day1 : BasicPuzzle
    {
        protected override string InternalSolve1(string[] input)
        {
            List<Crate> crateList = GetCrateList(input, true);
            return (crateList[0].Id * crateList[1].Id * crateList[2].Id).ToString();
        }
        protected override string InternalSolve2(string[] input)
        {
            List<Crate> crateList = GetCrateList(input, false);
            return (crateList[0].Id * crateList[1].Id * crateList[2].Id).ToString();;
        }
        internal List<Crate> GetCrateList(string[] input, bool descending)
        {
            Dictionary<int, Crate> idList = new Dictionary<int, Crate>();
            
            foreach (var line in input)
            {
                int id = Int32.Parse(line);
                if (idList.ContainsKey(id))
                {
                    idList[id].Count++;
                }
                else
                {
                    idList[id] = new Crate { Id = id, Count = 1 };
                }
            }
                
            List<Crate> crateList = idList.Values.ToList();
            crateList.Sort((a, b) => descending ? b.Count.CompareTo(a.Count) : a.Count.CompareTo(b.Count));
            return crateList;
        }
    }
}