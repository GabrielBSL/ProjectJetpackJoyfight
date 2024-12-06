using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.MapGeneration.Room.Corridor 
{
    public class CorridorObject : MonoBehaviour
    {
        [SerializeField] private CorridorInfo corridorInfo;

        [Header("Debug")]
        [SerializeField] private bool drawCorridorLines;
        [SerializeField] private Color corridorBordersColor;
        [SerializeField] private Color corridorOpeningsColor;

        public CorridorInfo Info { get {  return corridorInfo; } }

        private void OnDrawGizmos()
        {
            if (!drawCorridorLines) 
            {
                return;
            }

            Vector2 corridorPosition = transform.position;
            Gizmos.color = corridorBordersColor;

            if (corridorInfo.Orientation == CorridorOrientation.Horizontal)
            {
                Gizmos.DrawLine(corridorPosition, new Vector2(corridorPosition.x + corridorInfo.Lenght, corridorPosition.y));
                Gizmos.DrawLine(new Vector2(corridorPosition.x, corridorPosition.y + corridorInfo.Opening),
                    new Vector2(corridorPosition.x + corridorInfo.Lenght, corridorPosition.y + corridorInfo.Opening));

                Gizmos.color = corridorOpeningsColor;
                Gizmos.DrawLine(corridorPosition, new Vector2(corridorPosition.x, corridorPosition.y + corridorInfo.Opening));
                Gizmos.DrawLine(new Vector2(corridorPosition.x + corridorInfo.Lenght, corridorPosition.y),
                    new Vector2(corridorPosition.x + corridorInfo.Lenght, corridorPosition.y + corridorInfo.Opening));
            }
            else 
            {
                Gizmos.DrawLine(corridorPosition, new Vector2(corridorPosition.x, corridorPosition.y + corridorInfo.Lenght));
                Gizmos.DrawLine(new Vector2(corridorPosition.x + corridorInfo.Opening, corridorPosition.y),
                    new Vector2(corridorPosition.x + corridorInfo.Opening, corridorPosition.y + corridorInfo.Lenght));

                Gizmos.color = corridorOpeningsColor;
                Gizmos.DrawLine(corridorPosition, new Vector2(corridorPosition.x + corridorInfo.Opening, corridorPosition.y));
                Gizmos.DrawLine(new Vector2(corridorPosition.x, corridorPosition.y + corridorInfo.Lenght),
                    new Vector2(corridorPosition.x + corridorInfo.Opening, corridorPosition.y + corridorInfo.Lenght));
            }
        }
    }
}