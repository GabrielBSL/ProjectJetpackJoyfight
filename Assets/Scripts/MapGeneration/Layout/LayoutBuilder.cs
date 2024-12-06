using Main.MapGeneration.Graph;
using Main.MapGeneration.Room;
using Main.MapGeneration.Room.Corridor;
using Main.MapGeneration.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Main.MapGeneration.Layout
{
    public static class LayoutBuilder
    {
        private static int _maxLayoutPerturbTries = 30;

        public static LayoutMap GenerateLayout(DungeonGraph graph)
        {
            int i = 0;
            List<LayoutMap> sublayouts = new List<LayoutMap>();
            sublayouts.Add(new LayoutMap());

            while (i < graph.BuildOrder.Count)
            {
                LayoutMap newSublayout = DefineSublayout(sublayouts[sublayouts.Count - 1], graph.RoomNodes(), graph.Connections(), graph.CorridorPack(), graph.BuildOrder[i]);

                if(newSublayout != null)
                {
                    sublayouts.Add(newSublayout);
                    i++;
                }
                else
                {
                    sublayouts.RemoveAt(i);
                    i--;

                    if(i < 0)
                    {
                        break;
                    }
                }
            }

            if(sublayouts.Count > 0)
            {
                return sublayouts[sublayouts.Count - 1];
            }

            return null;
        }

        private static LayoutMap DefineSublayout(LayoutMap currentLayout, List<RoomPack> roomPacks, List<Vector2Int> connections, CorridorPack corridors, int[] nodeIndexes)
        {
            LayoutMap resultLayout;

            for (int i = 0; i < _maxLayoutPerturbTries; i++)
            {
                resultLayout = PerturbCurrentLayout(currentLayout, roomPacks, connections, corridors, nodeIndexes);
            }

            return null;
        }

        private static LayoutMap PerturbCurrentLayout(LayoutMap currentLayout, List<RoomPack> roomPacks, List<Vector2Int> connections, CorridorPack corridors, int[] nodeIndexes)
        {
            //Rooms of the current build order are not placed yet
            if (currentLayout.GetWorldRoomById(nodeIndexes[0]).Equals(default(WorldRoom)))
            {

            }

            return null;
        }

        private static Vector2Int DefinePositionToRoom(RoomObject newRoom, int roomId, LayoutMap currentLayout, List<Vector2Int> connections)
        {
            if(currentLayout.Rooms.Count == 0)
            {
                return Vector2Int.zero;
            }

            List<Vector2Int> relevantConnections = connections.Where(c => c.x == roomId || c.y == roomId).ToList();
            List<int> relevantIds = new List<int>();
            List<WorldRoom> roomsToConnect = new List<WorldRoom>();

            foreach (Vector2Int connection in relevantConnections)
            {
                if (connection.x == roomId) relevantIds.Add(connection.y);
                else if (connection.y == roomId) relevantIds.Add(connection.x);
            }

            foreach (int id in relevantIds)
            {
                WorldRoom connectedWorldRoom = currentLayout.GetWorldRoomById(id);

                if (!connectedWorldRoom.Equals(default(WorldRoom)))
                {
                    roomsToConnect.Add(connectedWorldRoom);
                }
            }

            List<Vector2Int> validPositions = new List<Vector2Int>();

            foreach (WorldRoom roomToConnect in roomsToConnect)
            {
                List<Vector2Int> connectionPositions = roomToConnect.room.Info.GetConnectionPositions(newRoom.Info);

                foreach (var position in connectionPositions)
                {
                    if (CheckIfRoomPositionIsValid(newRoom, position, currentLayout))
                    {
                        validPositions.Add(position);
                    }
                }
            }

            return Vector2Int.zero;
        }

        private static bool CheckIfRoomPositionIsValid(RoomObject room, Vector2Int position, LayoutMap currentLayout)
        {
            foreach (WorldRoom worldRoom in currentLayout.Rooms) 
            {
                if(RoomCheck.IsRoomsDistantEnoughForAnyInteraction(room, position, worldRoom.room, worldRoom.position))
                {
                    continue;
                }
                if(RoomCheck.IsRoomsSuperimposing(room, position, worldRoom.room, worldRoom.position))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
