using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Main.UI
{
    public class UIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Image buttonIcon;

        private Button buttonComponent;

        private List<Action> _pressedActions = new List<Action>();
        private List<Action> _releasedActions = new List<Action>();

        private void Awake()
        {
            TryGetComponent(out buttonComponent);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _pressedActions.ForEach(a => a?.Invoke());
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _releasedActions.ForEach(a => a?.Invoke());
        }

        public void OnPressed(Action newAction) 
        {
            _pressedActions.Add(newAction);
        }

        public void OnReleased(Action newAction) 
        {
            _releasedActions.Add(newAction);
        }

        public void RemoveActions() 
        {
            _pressedActions.Clear();
            _releasedActions.Clear();
        }

        public void SetIcon(Sprite newIcon)
        {
            buttonIcon.sprite = newIcon;
        }

        public void SetColor(Color newColor)
        {
            buttonIcon.color = newColor;
        }
    }
}