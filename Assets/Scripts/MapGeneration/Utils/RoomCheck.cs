using Main.MapGeneration.Room;
using UnityEngine;

namespace Main.MapGeneration.Utils
{
    public static class RoomCheck
    {
        private static int _lineSuperimposingCheckMaxIteration = 100;

        public static bool IsRoomsDistantEnoughForAnyInteraction(RoomObject firstRoom, Vector2Int firstRoomPos, RoomObject secondRoom, Vector2Int secondRoomPos) 
        {
            if(firstRoom.Info.Extreme(Vector2Int.right) + firstRoomPos.x < secondRoom.Info.Extreme(Vector2Int.left) + secondRoomPos.x) 
            {
                return true;
            }
            else if (firstRoom.Info.Extreme(Vector2Int.left) + firstRoomPos.x > secondRoom.Info.Extreme(Vector2Int.right) + secondRoomPos.x)
            {
                return true;
            }
            else if (firstRoom.Info.Extreme(Vector2Int.up) + firstRoomPos.y < secondRoom.Info.Extreme(Vector2Int.down) + secondRoomPos.y)
            {
                return true;
            }
            else if (firstRoom.Info.Extreme(Vector2Int.down) + firstRoomPos.y > secondRoom.Info.Extreme(Vector2Int.up) + secondRoomPos.y)
            {
                return true;
            }

            return false;
        }

        public static bool IsRoomsSuperimposing(RoomObject firstRoom, Vector2Int firstRoomPos, RoomObject secondRoom, Vector2Int secondRoomPos) 
        {
            Vector2Int[] firstRoomEdges = firstRoom.Info.Edges;
            int firstEdgeAmount = firstRoomEdges.Length;

            Vector2Int[] secondRoomEdges = secondRoom.Info.Edges;
            int secondEdgeAmout = secondRoomEdges.Length;

            for (int i = 0; i < secondEdgeAmout; i++)
            { 
                Vector2Int firstLineEdge = secondRoom.Info.Edges[i] + secondRoomPos;
                Vector2Int secondLineEdge = secondRoom.Info.Edges[(i+1) % secondEdgeAmout] + secondRoomPos;

                var lineSuperimposingResult = IsLineSuperimposingRoom(firstRoom, firstRoomPos, firstLineEdge, secondLineEdge);

                if (lineSuperimposingResult.Item1)
                {
                    //Debug.Log("In " + secondRoomPos + ", line " + firstLineEdge + " to " + secondLineEdge + " is superimposing room in " + lineSuperimposingResult.Item2 + " position");
                    return true;
                }
            }

            //This is for the case for two identical rooms in the same position
            //It wouldn'd detect colision because none of either rooms have wall points inside the other
            //So a special check is done to see if the center of the room is inside the other.
            Vector2Int centerSecondRoom = secondRoom.Info.Center();
            if (IsPointInsideRoom(firstRoom, firstRoomPos, centerSecondRoom + secondRoomPos))
            {
                return true;
            }

            return false;
        }

        private static (bool, Vector2Int) IsLineSuperimposingRoom(RoomObject roomObject, Vector2Int roomPosition, Vector2Int firstEdge, Vector2Int secondEdge)
        {
            Vector2Int direction = secondEdge - firstEdge;
            direction = direction.x != 0 ? direction / Mathf.Abs(direction.x) : direction / Mathf.Abs(direction.y);

            Vector2Int currentPointPosition = firstEdge;
            int iterationCount = 0;
            do
            {
                if(!IsPointDistantEnoughToNotBeInsideRoom(roomObject, roomPosition, currentPointPosition) &&
                    IsPointInsideRoom(roomObject, roomPosition, currentPointPosition))
                {
                    //Debug.Log(currentPointPosition + " is inside room");
                    return (true, currentPointPosition);
                }

                currentPointPosition += direction;
                iterationCount++;
            }
            while (currentPointPosition != secondEdge && iterationCount <= _lineSuperimposingCheckMaxIteration);

            return (false, Vector2Int.zero);
        }

        public static bool IsPointInsideRoom(RoomObject roomToCheck, Vector2Int roomPosition, Vector2Int pointPosition) 
        {
            if(IsPointInsideWall(roomToCheck, roomPosition, pointPosition))
            {
                return false;
            }

            int extremeX = roomToCheck.Info.Extreme(Vector2Int.right);
            Vector2Int adjacentWallDirection = Vector2Int.zero;

            bool insidePastIteration = false;
            bool wallIntersectionSequence = false;

            int wallsCrossed = 0;

            while (pointPosition.x <= extremeX + 1) 
            {
                if(IsPointInsideWall(roomToCheck, roomPosition, pointPosition)) 
                {
                    if (insidePastIteration) 
                    {
                        wallIntersectionSequence = true;
                    }
                    else
                    {
                        insidePastIteration = true;
                        adjacentWallDirection = IsPointInsideWall(roomToCheck, roomPosition, pointPosition + Vector2Int.up) ? Vector2Int.up : Vector2Int.down;
                    }
                }

                else
                {
                    if(insidePastIteration)
                    {
                        if(wallIntersectionSequence)
                        {
                            Vector2Int otherAdjacentWallDirection = IsPointInsideWall(roomToCheck, roomPosition, pointPosition + Vector2Int.left + Vector2Int.up) ? Vector2Int.up : Vector2Int.down;

                            if(adjacentWallDirection != otherAdjacentWallDirection)
                            {
                                wallsCrossed++;
                            }
                        }
                        else
                        {
                            wallsCrossed++;
                        }
                    }

                    insidePastIteration = false;
                    wallIntersectionSequence = false;
                }

                pointPosition += Vector2Int.right;
            }

            return wallsCrossed % 2 != 0;
        }

        private static bool IsPointInsideWall(RoomObject roomToCheck, Vector2Int roomPosition, Vector2Int pointPosition)
        {
            Vector2Int[] roomEdges = roomToCheck.Info.Edges;
            pointPosition -= roomPosition;

            for(int i = 0; i < roomEdges.Length; i++) 
            {
                int nextI = (i + 1) % roomEdges.Length;
                Vector2Int direction = roomEdges[i] - roomEdges[nextI];

                if(direction.x == 0) 
                {
                    if (roomEdges[i].x != pointPosition.x)
                    {
                        continue;
                    }

                    if(pointPosition.y >= Mathf.Min(roomEdges[i].y, roomEdges[nextI].y) && pointPosition.y <= Mathf.Max(roomEdges[i].y, roomEdges[nextI].y)) 
                    {
                        return true;
                    }
                }
                else
                {
                    if (roomEdges[i].y != pointPosition.y)
                    {
                        continue;
                    }

                    if (pointPosition.x >= Mathf.Min(roomEdges[i].x, roomEdges[nextI].x) && pointPosition.x <= Mathf.Max(roomEdges[i].x, roomEdges[nextI].x))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IsPointDistantEnoughToNotBeInsideRoom(RoomObject roomToCheck, Vector2Int roomPosition, Vector2Int pointPosition) 
        {
            if (pointPosition.x < roomToCheck.Info.Extreme(Vector2Int.left) + roomPosition.x)
            {
                return true;
            }
            else if (pointPosition.x > roomToCheck.Info.Extreme(Vector2Int.right) + roomPosition.x)
            {
                return true;
            }
            else if (pointPosition.y < roomToCheck.Info.Extreme(Vector2Int.down) + roomPosition.y)
            {
                return true;
            }
            else if (pointPosition.y > roomToCheck.Info.Extreme(Vector2Int.up) + roomPosition.y)
            {
                return true;
            }

            return false;
        }
    }
}
