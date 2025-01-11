using UnityEngine;
using Main.Player;
using Main.Common;
using UnityEngine.UI;
using TMPro;

namespace Main.Scenario
{
    public class Pickup : Interactable
    {
        [Header("Display")]
        [SerializeField] private Canvas pickupCanvas;
        [SerializeField] private float borderAlpha = .2f;

        [Header("Info")]
        [SerializeField] private Image iconImage;
        [SerializeField] private Image borderImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI typeText;
        [SerializeField] private TextMeshProUGUI descriptionText;

        private Item _item;
        private bool _showCanvas = true;

        protected override void Awake()
        {
            base.Awake();
            pickupCanvas.enabled = false;
        }

        public virtual bool InjectItem(Item newItem)
        {
            if(newItem == null)
            {
                return false;
            }

            _item = newItem;
            interactableRenderer.sprite = _item.Icon();

            iconImage.sprite = _item.Icon();
            borderImage.color = RarityColors.GetColor(_item.Rarity(), borderAlpha);
            nameText.text = _item.Name();
            typeText.text = _item.Type().ToString();
            descriptionText.text = _item.Description();

            return true;
        }

        public override void Highlight(bool toHighlight)
        {
            base.Highlight(toHighlight);

            if(!_showCanvas || _item == null)
            {
                return;
            }
            pickupCanvas.enabled = toHighlight;
        }

        public override void Interact(PlayerController player)
        {
            InsertItemToPlayer(player);
        }

        protected virtual void InsertItemToPlayer(PlayerController player)
        {
            base.Interact(player);
            _item.Pick(player);
            Destroy(gameObject);
        }

        public string GetPickupName()
        {
            return nameText.text;
        }
    }
}
