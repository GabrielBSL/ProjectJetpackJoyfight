using Main.MapGeneration.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Main.MapGeneration.Utils
{
    public class CycleFinder
    {
        private static List<int[]> _cycles;

        private static void TravelThroughTheGraph(int currentNode, Dictionary<int, List<int>> graphPath, int[] currentPath, int lastNode)
        {
            List<int> foundCycle = new List<int>();
            bool cycleFound = false;

            //Debug.Log("node: " + currentNode);
            //string nodesPassed = "";

            foreach (int node in currentPath)
            {
                if (currentNode == node)
                {
                    cycleFound = true;
                }
                if (cycleFound)
                {
                    foundCycle.Add(node);
                }
            }

            //Debug.Log("node path: " + nodesPassed);
            if (cycleFound)
            {
                if (!IsCycleInList(foundCycle))
                {
                    _cycles.Add(foundCycle.ToArray());
                }

                return;
            }

            int[] newCurrentPath = new int[currentPath.Length + 1];
            currentPath.CopyTo(newCurrentPath, 0);
            newCurrentPath[newCurrentPath.Length - 1] = currentNode;

            foreach (int node in graphPath[currentNode])
            {
                if (node == lastNode)
                {
                    continue;
                }

                TravelThroughTheGraph(node, graphPath, newCurrentPath, currentNode);
            }
        }

        private static bool IsCycleInList(List<int> foundCycle)
        {
            return _cycles.Any(c => c.Length == foundCycle.Count && c.All(foundCycle.Contains));
        }

        public static List<int[]> FindCycles(List<Vector2Int> connections)
        {
            _cycles = new List<int[]>();
            Dictionary<int, List<int>> path = new Dictionary<int, List<int>>();

            for (int i = 0; i < connections.Count; i++)
            {
                if (!path.ContainsKey(connections[i].x))
                {
                    path[connections[i].x] = new List<int>();
                }
                if (!path.ContainsKey(connections[i].y))
                {
                    path[connections[i].y] = new List<int>();
                }

                path[connections[i].x].Add(connections[i].y);
                path[connections[i].y].Add(connections[i].x);
            }

            /*
            foreach (var pathKey in path.Keys)
            {
                string connectTo = "";

                Debug.Log("Node " + pathKey + " connects to " + path[pathKey].Count + " nodes:");

                foreach (int node in path[pathKey])
                {
                    connectTo += node.ToString() + " ";
                }

                Debug.Log(connectTo);
            }
            */

            TravelThroughTheGraph(0, path, new int[0], -1);
            return _cycles.OrderBy(c => c.Length).ToList();
        }
    }
}
