using Main.MapGeneration.Room;
using UnityEngine;

namespace Main.MapGeneration.Layout
{
    public struct WorldRoom
    {
        public int id;
        public int[] connectedRoomsId;
        public RoomObject room;
        public Vector2Int position;
    }
}
