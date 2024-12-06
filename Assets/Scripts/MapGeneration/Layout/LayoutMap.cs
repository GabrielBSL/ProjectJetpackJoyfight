using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.MapGeneration.Layout
{
    public class LayoutMap
    {
        private List<WorldRoom> _rooms;
        public List<WorldRoom> Rooms { get {  return _rooms; } }

        public WorldRoom GetWorldRoomById(int idToSearch)
        {
            return _rooms.Find(wr => wr.id == idToSearch);
        }
    }
}