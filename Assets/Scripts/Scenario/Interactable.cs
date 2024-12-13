using Main.Player;
using UnityEngine;

namespace Main.Scenario
{
    public class Interactable : MonoBehaviour
    {
        protected SpriteRenderer interactableRenderer;

        protected virtual void Awake()
        {
            transform.GetChild(0).TryGetComponent(out interactableRenderer);
        }

        public virtual void Highlight(bool toHighlight)
        {

        }

        public virtual void Interact(PlayerController player)
        {

        }
    }
}
