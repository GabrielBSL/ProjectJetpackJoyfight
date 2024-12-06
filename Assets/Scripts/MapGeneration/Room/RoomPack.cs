using UnityEngine;

namespace Main.MapGeneration.Room
{
    [CreateAssetMenu(menuName = "Map Generation/Room/RoomPack", fileName = "SO_Map_RoomPack")]
    public class RoomPack : ScriptableObject
    {
        [SerializeField] private RoomObject[] rooms;

        public RoomObject[] Rooms { get { return rooms; } }
    }
}