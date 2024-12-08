using Main.Common;
using Main.Scenario;
using UnityEngine;

namespace Main.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteraction : MonoBehaviour
    {
        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Tags.Tag(TagsEnum.Drop)))
            {
                collision.TryGetComponent(out Drop drop);

                if(drop == null)
                {
                    return;
                }

                drop.Pickup(_controller);
            }
        }
    }
}