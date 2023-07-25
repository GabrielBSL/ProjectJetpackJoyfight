using UnityEngine;
using UnityEngine.Events;

//||
namespace AG.Player
{
    public class PlayerController : MonoBehaviour
    {
        //Normal Events
        [HideInInspector] public UnityEvent<bool> onCharacterFlip;
        [HideInInspector] public UnityEvent<bool> onGround;
        [HideInInspector] public UnityEvent<float> onHorizontalMovement;
        [HideInInspector] public UnityEvent<float> onMouseAngleUpdate;
        [HideInInspector] public UnityEvent<Vector2> onMousePositionUpdate;
    }
}
