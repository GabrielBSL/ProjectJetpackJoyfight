using UnityEngine;

namespace Utils.References
{
    public static class Position
    {
        public static Vector2 GetFinalLinePointInAngle(Vector2 initial, float angle)
        {
            float angleInRadians = Mathf.Deg2Rad * angle;
            float deltaX = Mathf.Cos(angleInRadians);
            float deltaY = Mathf.Sin(angleInRadians);

            return new Vector2(initial.x + deltaX, initial.y + deltaY);
        }
    }
}
