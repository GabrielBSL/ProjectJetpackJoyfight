using Main.MapGeneration.Room;
using Main.MapGeneration.Room.Corridor;
using System.Collections.Generic;
using UnityEngine;

namespace Main.MapGeneration.Graph
{
    [System.Serializable, CreateAssetMenu(menuName = "Map Generation/Graph/Dungeon Graph", fileName = "SO_Map_DungeonGraph")]
    public class DungeonGraph : ScriptableObject
    {
        [SerializeField] private List<RoomPack> roomNodes;
        [SerializeField] private CorridorPack corridorPack;
        [SerializeField] private List<Vector2Int> connections;
        
        public List<int[]> BuildOrder { get; set; }

        public List<Vector2Int> Connections() { return connections; }
        public List<RoomPack> RoomNodes() {  return roomNodes; }
        public CorridorPack CorridorPack() {  return corridorPack; }
    }
}