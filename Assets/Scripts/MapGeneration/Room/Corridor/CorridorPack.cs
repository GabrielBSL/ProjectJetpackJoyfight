using System.Linq;
using UnityEngine;

namespace Main.MapGeneration.Room.Corridor
{
    [CreateAssetMenu(menuName = "Map Generation/Room/Corridor/CorridorPack", fileName = "SO_Map_CorridorPack")]
    public class CorridorPack : ScriptableObject
    {
        [SerializeField] private CorridorObject[] corridors;

        public CorridorObject[] Corridors { get { return corridors; } }

        public int[] AvailableLenghts(CorridorOrientation orientation, int downLeftSocket, int upRightSocket) 
        {
            CorridorObject[] availableCorridors = corridors.Where(c => c.Info.Orientation == orientation && 
                                                                  c.Info.DownLeftSocket == downLeftSocket && 
                                                                  c.Info.UpRightSocket == upRightSocket).ToArray();

            int[] lenghts = availableCorridors.Select(ac => ac.Info.Lenght).ToArray();
            return lenghts;
        }
    }
}