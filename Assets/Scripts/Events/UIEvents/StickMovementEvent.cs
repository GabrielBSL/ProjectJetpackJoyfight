using UnityEngine;

namespace Main.Events.UI
{
    public class StickMovementEvent : EventData
    {
        public Vector2 direction;

        public StickMovementEvent(Vector2 direction)
        {
            this.direction = direction;
        }
    }
}