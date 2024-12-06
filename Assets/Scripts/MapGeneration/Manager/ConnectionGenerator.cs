using Main.MapGeneration.Room;
using Main.MapGeneration.Room.Corridor;
using Main.MapGeneration.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Main.MapGeneration.Manager
{
    public static class ConnectionGenerator
    {
        private static int _maxFirstValidIteractionLoop = 100;

        private static Dictionary<Vector2Int, Vector2Int[]> _pathTranslator = new Dictionary<Vector2Int, Vector2Int[]>()
        {
            {Vector2Int.up, new Vector2Int[] { Vector2Int.up, Vector2Int.right, Vector2Int.left} },
            {Vector2Int.right, new Vector2Int[] { Vector2Int.right, Vector2Int.down, Vector2Int.up} },
            {Vector2Int.down, new Vector2Int[] { Vector2Int.down, Vector2Int.left, Vector2Int.right} },
            {Vector2Int.left, new Vector2Int[] { Vector2Int.left, Vector2Int.up, Vector2Int.down} },
        };

        public static void GenerateConnections(RoomObject firstRoom, RoomObject secondRoom, CorridorPack corridors) 
        {
            FindConnections(firstRoom, secondRoom, corridors, Vector2Int.zero, Vector2Int.zero, Vector2Int.zero);

            if(firstRoom.gameObject != secondRoom.gameObject)
            {
                FindConnections(secondRoom, firstRoom, corridors, Vector2Int.zero, Vector2Int.zero, Vector2Int.zero);
            }
        }

        private static bool FindConnections(RoomObject fixedRoom, RoomObject movableRoom, CorridorPack corridors, Vector2Int initialPos, Vector2Int movableRoomPosition, Vector2Int currentDirection)
        {
            if (currentDirection ==  Vector2Int.zero) 
            {
                Vector2Int firstValidPos = GetFirstValidPosition(fixedRoom, movableRoom, Vector2Int.zero);
                Vector2Int initialDirection = Vector2Int.right;

                if(RoomCheck.IsRoomsSuperimposing(fixedRoom, Vector2Int.zero, movableRoom, firstValidPos + Vector2Int.right)) 
                { 
                    initialDirection = Vector2Int.up;
                }

                FindAndSaveConnectionPositions(fixedRoom, movableRoom, corridors, firstValidPos);
                return FindConnections(fixedRoom, movableRoom, corridors, firstValidPos, firstValidPos + initialDirection, initialDirection);
            }

            for(int i = 0; i < _pathTranslator[currentDirection].Length; i++) 
            {
                if(movableRoomPosition == initialPos) 
                {
                    return true;
                }

                if(RoomCheck.IsRoomsDistantEnoughForAnyInteraction(fixedRoom, Vector2Int.zero, movableRoom, movableRoomPosition) ||
                   RoomCheck.IsRoomsSuperimposing(fixedRoom, Vector2Int.zero, movableRoom, movableRoomPosition)) 
                {
                    return false;
                }

                FindAndSaveConnectionPositions(fixedRoom, movableRoom, corridors, movableRoomPosition);

                if (FindConnections(fixedRoom, movableRoom, corridors, initialPos, movableRoomPosition + _pathTranslator[currentDirection][i], _pathTranslator[currentDirection][i])) 
                {
                    return true;
                }
            }

            return false;
        }

        private static Vector2Int GetFirstValidPosition(RoomObject fixedRoom, RoomObject movableRoom, Vector2Int currentPos, int iteractionAmount = 0)
        {
            bool isColliding = RoomCheck.IsRoomsSuperimposing(fixedRoom, Vector2Int.zero, movableRoom, currentPos);

            if (iteractionAmount <= _maxFirstValidIteractionLoop && isColliding) 
            {
                return GetFirstValidPosition(fixedRoom, movableRoom, currentPos + Vector2Int.up, ++iteractionAmount);
            }

            return currentPos;
        }

        private static void FindAndSaveConnectionPositions(RoomObject fixedRoom, RoomObject movableRoom, CorridorPack corridors, Vector2Int movableRoomPosition)
        {
            RoomOpening[] fixedRoomOpenings = fixedRoom.Info.RoomOpenings;   
            RoomOpening[] movableRoomOpenigns = movableRoom.Info.RoomOpenings;

            for(int i = 0; i < fixedRoomOpenings.Length; i++) 
            {
                for (int j = 0; j < movableRoomOpenigns.Length; j++)
                {
                    if (fixedRoomOpenings[i].openingSize != movableRoomOpenigns[j].openingSize)
                    {
                        continue;
                    }

                    List<Vector2Int> intersectionPoints = GetOpeningsIntersectionPoints(fixedRoomOpenings[i], movableRoomOpenigns[j], movableRoomPosition);
                    if (intersectionPoints.Count - 1 < fixedRoomOpenings[i].openingSize)
                    {
                        continue;
                    }

                    if (fixedRoomOpenings[i].orientation == Vector2Int.zero)
                    {
                        SetOpeningOrientation(fixedRoom, i);
                        SetOpeningOrientation(movableRoom, j);
                    }

                    int intersectionIndexBegin = fixedRoomOpenings[i].openingSize;
                    int intersectionIndexEnd = intersectionPoints.Count;
                    int downLeftSocket = fixedRoomOpenings[i].socket;
                    int upRightSocket = movableRoomOpenigns[j].socket;
                    CorridorOrientation corridorOrientation = CorridorOrientation.Horizontal;

                    if (fixedRoomOpenings[i].orientation == Vector2Int.up)
                    {
                        intersectionIndexBegin = 0;
                        intersectionIndexEnd = intersectionPoints.Count - fixedRoomOpenings[i].openingSize;

                        corridorOrientation = CorridorOrientation.Vertical;
                    }
                    else if (fixedRoomOpenings[i].orientation == Vector2Int.down)
                    {
                        downLeftSocket = movableRoomOpenigns[j].socket;
                        upRightSocket = fixedRoomOpenings[i].socket;

                        corridorOrientation = CorridorOrientation.Vertical;
                    }
                    else if (fixedRoomOpenings[i].orientation == Vector2Int.left)
                    {
                        intersectionIndexBegin = 0;
                        intersectionIndexEnd = intersectionPoints.Count - fixedRoomOpenings[i].openingSize;

                        downLeftSocket = movableRoomOpenigns[j].socket;
                        upRightSocket = fixedRoomOpenings[i].socket;
                    }

                    int[] availableLenghts = corridors.AvailableLenghts(corridorOrientation, downLeftSocket, upRightSocket);

                    if(availableLenghts.Length == 0)
                    {
                        continue;
                    }

                    List<Vector2Int> validIntersectionPoints = intersectionPoints.GetRange(intersectionIndexBegin, intersectionIndexEnd - intersectionIndexBegin);
                    fixedRoom.Info.SaveConnectionInfo(movableRoom.Info, movableRoomPosition, fixedRoomOpenings[i].orientation, availableLenghts, validIntersectionPoints);
                }
            }
        }

        private static void SetOpeningOrientation(RoomObject referenceRoom, int openingIndex)
        {
            Vector2Int referenceOpeningDirection = referenceRoom.Info.RoomOpenings[openingIndex].firstPoint - referenceRoom.Info.RoomOpenings[openingIndex].lastPoint;
            Vector2Int firstPointPos = referenceRoom.Info.RoomOpenings[openingIndex].firstPoint;

            //If the opening is horizontal, i get the position of the first point, then check if the point above that is inside the room or not
            //if the point is inside, that means the openign goes down, if not, then the openign goes up.
            if (referenceOpeningDirection.x != 0) 
            {
                referenceRoom.Info.RoomOpenings[openingIndex].orientation = 
                    RoomCheck.IsPointInsideRoom(referenceRoom, Vector2Int.zero, firstPointPos + Vector2Int.up) ? Vector2Int.down : Vector2Int.up;
            }
            else
            {
                referenceRoom.Info.RoomOpenings[openingIndex].orientation = 
                    RoomCheck.IsPointInsideRoom(referenceRoom, Vector2Int.zero, firstPointPos + Vector2Int.right) ? Vector2Int.left : Vector2Int.right;
            }
        }

        private static List<Vector2Int> GetOpeningsIntersectionPoints(RoomOpening fixedRoomOpenign, RoomOpening movableRoomOpening, Vector2Int movableRoomPosition)
        {
            Vector2Int fixedOpeningDirection = fixedRoomOpenign.firstPoint - fixedRoomOpenign.lastPoint;
            Vector2Int movableOpeningDirection = movableRoomOpening.firstPoint - movableRoomOpening.lastPoint;
            List<Vector2Int> intersectionPoints = new List<Vector2Int>();

            //Openings with different directions, cannot have valid intersections
            if (fixedOpeningDirection.x != movableOpeningDirection.x && fixedOpeningDirection.y != movableOpeningDirection.y)
            {
                return intersectionPoints;
            }

            movableRoomOpening.firstPoint += movableRoomPosition;
            movableRoomOpening.lastPoint += movableRoomPosition;

            //Openings are horizontals
            if (fixedOpeningDirection.x != 0)
            {
                //Different Y positions, cannot intersect
                if (fixedRoomOpenign.firstPoint.y != movableRoomOpening.firstPoint.y)
                {
                    return intersectionPoints;
                }

                //Get the biggest x from the first point and the smallest x from the second point, returning the lenght of the intersection
                // |--------------------|
                //          |--------------------|
                //          |-----------| (intersection)
                int biggestXFirstPoint = Mathf.Max(fixedRoomOpenign.firstPoint.x, movableRoomOpening.firstPoint.x);
                int smallestXLastPoint = Mathf.Min(fixedRoomOpenign.lastPoint.x, movableRoomOpening.lastPoint.x);

                for (int i = biggestXFirstPoint; i <= smallestXLastPoint; i++) 
                {
                    intersectionPoints.Add(new Vector2Int(i, fixedRoomOpenign.firstPoint.y));
                }

                return intersectionPoints;
            }
            else 
            {
                //Different X positions, cannot intersect
                if (fixedRoomOpenign.firstPoint.x != movableRoomOpening.firstPoint.x)
                {
                    return intersectionPoints;
                }

                //Same logic as the X direction, but for Y
                int biggestYFirstPoint = Mathf.Max(fixedRoomOpenign.firstPoint.y, movableRoomOpening.firstPoint.y);
                int smallestYLastPoint = Mathf.Min(fixedRoomOpenign.lastPoint.y, movableRoomOpening.lastPoint.y);

                for (int i = biggestYFirstPoint; i <= smallestYLastPoint; i++)
                {
                    intersectionPoints.Add(new Vector2Int(fixedRoomOpenign.firstPoint.x, i));
                }

                return intersectionPoints;
            }
        }
    }
}