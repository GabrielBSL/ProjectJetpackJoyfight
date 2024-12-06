using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Main.MapGeneration.Room
{
    [System.Serializable]
    public class RoomInfo
    {
        [SerializeField] private Vector2Int[] edges;
        [SerializeField] private RoomOpening[] roomOpenings;

        //private Dictionary<RoomInfo, ConnectionInfo> _connectionInfo;

        private Dictionary<RoomInfo, Dictionary<Vector2Int, List<int>>> _connectionsInfo = new Dictionary<RoomInfo, Dictionary<Vector2Int, List<int>>>();
        private Dictionary<RoomInfo, Dictionary<Vector2Int, List<Vector2Int>>> _connectionExtentions = new Dictionary<RoomInfo, Dictionary<Vector2Int, List<Vector2Int>>>();
        private Dictionary<int, Vector2Int> _corridorPositions = new Dictionary<int, Vector2Int>();
        private Dictionary<Vector2Int, int> _extremes;

        public Vector2Int[] Edges { get { return edges; } }
        public RoomOpening[] RoomOpenings { get {  return roomOpenings; } }

        public void SaveConnectionInfo(RoomInfo connectedRoom, Vector2Int connectedRoomPosition, Vector2Int connectedRoomDirection, int[] distances, List<Vector2Int> foundCorridorPositions)
        {
            if (!_connectionsInfo.ContainsKey(connectedRoom)) 
            {
                _connectionsInfo[connectedRoom] = new Dictionary<Vector2Int, List<int>>();
                _connectionExtentions[connectedRoom] = new Dictionary<Vector2Int, List<Vector2Int>>();
            } 

            List<Vector2Int> correspondentCorridorPositions = foundCorridorPositions.Where(pos => _corridorPositions.ContainsValue(pos)).ToList();
            List<Vector2Int> newCorridorPositions = foundCorridorPositions.Except(correspondentCorridorPositions).ToList();
            List<int> corridorPositionIndexes = _corridorPositions.Where(pair => correspondentCorridorPositions.Contains(pair.Value)).Select(index => index.Key).ToList();

            foreach (var newCorridorPos in newCorridorPositions)
            {
                corridorPositionIndexes.Add(_corridorPositions.Count);
                _corridorPositions[_corridorPositions.Count] = newCorridorPos;
            }

            for (int i = 0; i < distances.Length; i++)
            {
                Vector2Int nonExtendedPosition = connectedRoomPosition + (connectedRoomDirection * distances[0]);
                Vector2Int correctedPosition = connectedRoomPosition + (connectedRoomDirection * distances[i]);

                if(i == 0)
                {
                    _connectionsInfo[connectedRoom][correctedPosition] = corridorPositionIndexes;
                }
                else
                {
                    if (!_connectionExtentions[connectedRoom].ContainsKey(nonExtendedPosition))
                    {
                        _connectionExtentions[connectedRoom][nonExtendedPosition] = new List<Vector2Int>();
                    }

                    _connectionExtentions[connectedRoom][nonExtendedPosition].Add(correctedPosition);
                }
            }
        }

        public int Extreme(Vector2Int direction) 
        {
            if(direction != Vector2Int.up &&  direction != Vector2Int.down && direction != Vector2Int.left && direction != Vector2Int.right) 
            {
                return int.MaxValue;
            }

            if(_extremes != null) 
            {
                return _extremes[direction];
            }

            _extremes = new Dictionary<Vector2Int, int>();

            _extremes[Vector2Int.up] = int.MinValue;
            _extremes[Vector2Int.right] = int.MinValue;
            _extremes[Vector2Int.down] = int.MaxValue;
            _extremes[Vector2Int.left] = int.MaxValue;

            for(int i = 0; i < edges.Length; i++) 
            {
                _extremes[Vector2Int.up] = edges[i].y > _extremes[Vector2Int.up] ? edges[i].y : _extremes[Vector2Int.up];
                _extremes[Vector2Int.right] = edges[i].x > _extremes[Vector2Int.right] ? edges[i].x : _extremes[Vector2Int.right];
                _extremes[Vector2Int.down] = edges[i].y < _extremes[Vector2Int.down] ? edges[i].y : _extremes[Vector2Int.down];
                _extremes[Vector2Int.left] = edges[i].x < _extremes[Vector2Int.left] ? edges[i].x : _extremes[Vector2Int.left];
            }

            return _extremes[direction];
        }

        public Vector2Int Center()
        {
            float floatAverageX = (float)edges.Average(ex => ex.x);
            float floatAverageY = (float)edges.Average(ey => ey.y);

            int averageX = Mathf.FloorToInt(floatAverageX);
            int averageY = Mathf.FloorToInt(floatAverageY);

            return new Vector2Int(averageX, averageY);
        }

        public List<Vector2Int> GetConnectionPositions(RoomInfo room)
        {
            return _connectionsInfo[room].Keys.ToList();
        }

        public List<Vector2Int> GetConnectionExtentions(RoomInfo room, Vector2Int nonExtendedPosition) 
        {
            return _connectionExtentions[room][nonExtendedPosition];
        }

        internal List<Vector2Int> GetConnectionPositions()
        {
            return _connectionsInfo.Values.SelectMany(dic => dic.Keys).ToList();
        }
    }
}