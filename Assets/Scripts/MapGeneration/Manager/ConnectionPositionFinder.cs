using Main.MapGeneration.Graph;
using Main.MapGeneration.Room;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Main.MapGeneration.Manager
{
    public class ConnectionPositionFinder
    {
        public static void CreateConnections(DungeonGraph graph)
        {
            List<(RoomObject, RoomObject)> createdConnections = new List<(RoomObject, RoomObject)>();

            List<RoomPack> roomObjects = graph.RoomNodes();
            List<Vector2Int> connections = graph.Connections();

            for (int i = 0; i < roomObjects.Count; i++)
            {
                RoomObject[] rooms = roomObjects[i].Rooms;
                List<int> connectedPackIds = new List<int>();

                foreach (Vector2Int connection in connections)
                {
                    if(connection.x == i) connectedPackIds.Add(connection.y);
                    else if(connection.y == i) connectedPackIds.Add(connection.x);
                }

                string packs = "";
                for (int j = 0; j < connectedPackIds.Count; j++)
                {
                    packs += connectedPackIds[j] + " ";
                }

                for (int j = 0; j < connectedPackIds.Count; j++)
                {
                    RoomObject[] otherRooms = roomObjects[connectedPackIds[j]].Rooms;

                    for (int k = 0; k < rooms.Length; k++)
                    {
                        for (int l = 0; l < otherRooms.Length; l++)
                        {
                            bool combinationAlreadyDone = createdConnections.Any(cc => (cc.Item1 == rooms[k] && cc.Item2 == otherRooms[l]) || 
                                                                                        (cc.Item2 == rooms[k] && cc.Item1 == otherRooms[l]));
                            
                            if (combinationAlreadyDone)
                            {
                                continue;
                            }

                            ConnectionGenerator.GenerateConnections(rooms[k], otherRooms[l], graph.CorridorPack());
                            createdConnections.Add((rooms[k], otherRooms[l]));
                        }
                    }
                }
            }
        }
    }
}