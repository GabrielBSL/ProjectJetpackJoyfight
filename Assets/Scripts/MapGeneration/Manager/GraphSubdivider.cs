using Main.MapGeneration.Graph;
using Main.MapGeneration.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

namespace Main.MapGeneration.Manager
{
    public static class GraphSubdivider
    {
        public static bool BreakGraphIntoSubgraphs(DungeonGraph graph)
        {
            List<int[]> cycles = CycleFinder.FindCycles(graph.Connections());
            /*
            Debug.Log("Cycles found: " + cycles.Count);

            for (int i = 0; i < cycles.Count; i++)
            {
                Debug.Log("Cycle " + i + ":");
                string cycleString = "";

                for (int j = 0; j < cycles[i].Length; j++)
                {
                    cycleString += cycles[i][j].ToString() + " ";
                }
                Debug.Log(cycleString);
            }
            */
            bool wasSuccessful = SetListOrderByPriority(cycles, graph);
            /*
            Debug.Log("Building order size: " + orderedList.Count);
            foreach (int[] cycle in orderedList)
            {
                string values = "";

                for(int i = 0; i < cycle.Length;i++)
                {
                    values += cycle[i].ToString() + " ";
                }
                Debug.Log(values);
            }
            */

            return wasSuccessful;
        }

        private static bool SetListOrderByPriority(List<int[]> cycles, DungeonGraph graph)
        {
            List<int[]> orderedList = new List<int[]>();
            bool breakSuccessful;

            if(cycles.Count > 0)
            {
                breakSuccessful = GetAdjacentCycles(orderedList, cycles, 0, new List<int>(), graph.Connections(), graph.RoomNodes().Count);
            }
            else
            {
                breakSuccessful = GetAdjacentNodes(orderedList, cycles, new List<int>(), graph.Connections(), graph.RoomNodes().Count);
            }

            if(breakSuccessful)
            {
                graph.BuildOrder = orderedList;
            }
            return breakSuccessful;
        }

        private static bool GetAdjacentCycles(List<int[]> orderedList, List<int[]> cycles, int cycleIndexToAdd, List<int> obtainedIndexes, List<Vector2Int> connections, int totalNodes)
        {
            orderedList.Add(cycles[cycleIndexToAdd]);
            obtainedIndexes = obtainedIndexes.Union(cycles[cycleIndexToAdd]).ToList();
            cycles.RemoveAt(cycleIndexToAdd);

            int smallestAdjacentCycleIndex;
            int smallestAdjacentCycleCount;

            do
            {
                smallestAdjacentCycleIndex = -1;
                smallestAdjacentCycleCount = 0;

                for (int i = 0; i < cycles.Count; i++)
                {
                    bool isAdjacent = false;
                    int notAdjacentNodesCount = 0;

                    for (int j = 0; j < cycles[i].Length; j++)
                    {
                        if (orderedList.Any(ol => ol.Contains(cycles[i][j])))
                        {
                            isAdjacent = true;
                        }
                        else
                        {
                            notAdjacentNodesCount++;
                        }
                    }

                    if (isAdjacent && notAdjacentNodesCount > smallestAdjacentCycleCount)
                    {
                        smallestAdjacentCycleCount = notAdjacentNodesCount;
                        smallestAdjacentCycleIndex = i;
                    }
                }

                if (smallestAdjacentCycleIndex != -1)
                {
                    int[] adjacentCycle = cycles[smallestAdjacentCycleIndex].Except(obtainedIndexes).ToArray();
                    orderedList.Add(adjacentCycle);
                    obtainedIndexes.AddRange(adjacentCycle);
                    cycles.RemoveAt(smallestAdjacentCycleIndex);
                }

            } while (smallestAdjacentCycleIndex != -1);

            return GetAdjacentNodes(orderedList, cycles, obtainedIndexes, connections, totalNodes);
        }

        private static bool GetAdjacentNodes(List<int[]> orderedList, List<int[]> cycles, List<int> obtainedIndexes, List<Vector2Int> connections, int totalNodes)
        {
            if (orderedList.Count == 0)
            {
                orderedList.Add(new int[1] {0});
                obtainedIndexes.Add(0);
            }
            List<int> adjacentIndexes;

            do
            {
                adjacentIndexes = new List<int>();

                foreach (Vector2Int connection in connections)
                {
                    int adjacentIndex = -1;

                    if (obtainedIndexes.Contains(connection.x) && !obtainedIndexes.Contains(connection.y)) adjacentIndex = connection.y;
                    else if (obtainedIndexes.Contains(connection.x) && !obtainedIndexes.Contains(connection.x)) adjacentIndex = connection.y;

                    // Get the smallest array index that contains the target index
                    int? smallestAdjacentCycleIndex = cycles
                        .Select((array, index) => new { array, index })
                        .Where(item => item.array.Contains(adjacentIndex))
                        .OrderBy(item => item.array.Length)
                        .Select(item => (int?)item.index)
                        .FirstOrDefault();

                    if (smallestAdjacentCycleIndex.HasValue)
                    {
                        return GetAdjacentCycles(orderedList, cycles, smallestAdjacentCycleIndex.Value, obtainedIndexes, connections, totalNodes);
                    }
                    else if (adjacentIndex != -1)
                    {
                        adjacentIndexes.Add(adjacentIndex);
                    }
                }

                if(adjacentIndexes.Count > 0)
                {
                    orderedList.Add(adjacentIndexes.ToArray());
                    obtainedIndexes.AddRange(adjacentIndexes);
                }
            } while(adjacentIndexes.Count > 0);

            //Will return true if the total of obtained indexes is equal to the total of graph nodes, indicating all nodes were mapped into the build sequence
            return obtainedIndexes.Count == totalNodes;
        }
    }
}
