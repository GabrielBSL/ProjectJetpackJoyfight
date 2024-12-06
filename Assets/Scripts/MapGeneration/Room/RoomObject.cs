using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Main.MapGeneration.Room
{
    public class RoomObject : MonoBehaviour
    {
        [SerializeField] private RoomInfo roomInfo;

        [Header("Debug")]
        [SerializeField] private bool drawRoomLines;
        [SerializeField] private Color roomBordersColor;
        [SerializeField] private Color roomOpeningsColor;
        [SerializeField] private bool drawConnectionPoints;
        [SerializeField] private Color connectionPointColors;

        public RoomInfo Info { get { return roomInfo; } }

        private void OnDrawGizmos()
        {
            if(drawRoomLines) 
            {
                Gizmos.color = roomBordersColor;
                Vector2Int[] edges = roomInfo.Edges;
                Vector2 roomPosition = transform.position;

                for (int i = 0; i < edges.Length; i++)
                {
                    int next = (i + 1) % edges.Length;
                    Gizmos.DrawLine(new Vector2(edges[i].x, edges[i].y) + roomPosition,
                        new Vector2(edges[next].x, edges[next].y) + roomPosition);
                }

                Gizmos.color = roomOpeningsColor;
                RoomOpening[] openings = roomInfo.RoomOpenings;

                for (int i = 0; i < openings.Length; i++)
                {
                    Gizmos.DrawLine(new Vector2(openings[i].firstPoint.x, openings[i].firstPoint.y) + roomPosition,
                        new Vector2(openings[i].lastPoint.x, openings[i].lastPoint.y) + roomPosition);
                };
            }

            if(drawConnectionPoints)
            {
                Gizmos.color = connectionPointColors;
                List<Vector2Int> connectionPositions = Info.GetConnectionPositions();

                foreach(Vector2Int position in connectionPositions)
                {
                    Vector2 realPosition = new Vector2(position.x, position.y) + (Vector2)transform.position;
                    Gizmos.DrawWireSphere(realPosition, .25f);
                }
            }
        }
    }
}
