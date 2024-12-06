using UnityEngine;

namespace Main.MapGeneration.Room.Corridor
{
    [System.Serializable]
    public class CorridorInfo
    {
        [Header("Geral")]
        [SerializeField] private CorridorOrientation _orientation;
        [SerializeField] private int _lenght;
        [SerializeField] private int _openingSize;

        [Header("Socket")]
        [SerializeField] private int _downLeftSocket;
        [SerializeField] private int _upRightSocket;

        public CorridorOrientation Orientation { get { return _orientation; } }
        public int Opening {  get { return _openingSize; } }
        public int Lenght {  get { return _lenght; } }
        public int DownLeftSocket {  get { return _downLeftSocket; } }
        public int UpRightSocket {  get { return _upRightSocket; } }
    }
}
