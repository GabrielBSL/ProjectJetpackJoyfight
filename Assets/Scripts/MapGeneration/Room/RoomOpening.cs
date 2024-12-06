using UnityEngine;

namespace Main.MapGeneration.Room
{
    [System.Serializable]
    public struct RoomOpening
    {
        public Vector2Int firstPoint;
        public Vector2Int lastPoint;
        public int openingSize;
        public int socket;

        [HideInInspector] public Vector2Int orientation;
    }
}
