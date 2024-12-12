using Main.Manager;
using Main.Enums;
using UnityEngine;
using Main.Player;

namespace Main.Scenario
{
    public class Pickup : Interactable
    {
        [SerializeField] private Canvas pickupCanvas;
        private Item _item;

        public void InjectItem(Item newItem)
        {
            _item = newItem;
            interactableRenderer.sprite = _item.Icon();
        }

        public override void Highlight(bool toHighlight)
        {
            base.Highlight(toHighlight);
            pickupCanvas.gameObject.SetActive(toHighlight);
        }

        public override void Interact(PlayerController player)
        {
            base.Interact(player);
            _item.Pick(player);
            Destroy(gameObject);
        }
    }
}
