using Main.Events;
using Main.Events.UI;
using UnityEngine;
using Utils.Tween;

namespace Main.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class CinematicUICanvas : UICanvas
    {
        [SerializeField] private RectTransform upperBar;
        [SerializeField] private RectTransform lowerBar;
        [SerializeField] private UIButton screenButton;
        [SerializeField] private float animationDuration;

        private CanvasGroup _canvasGroup;

        private float _upperBarInitialY;
        private float _lowerBarInitialY;

        private void Awake()
        {
            _upperBarInitialY = upperBar.anchoredPosition.y;
            _lowerBarInitialY = lowerBar.anchoredPosition.y;

            TryGetComponent(out _canvasGroup);
            _canvasGroup.interactable = false;

            screenButton.OnPressed(() =>
            {
                ScreenTouchCommandEvent screenTouchCommandEvent = new ScreenTouchCommandEvent();
                EventBus.Raise(screenTouchCommandEvent);
            });
        }

        private void OnEnable()
        {
            StartBarAnimation(true);
        }

        private void StartBarAnimation(bool toEnter)
        {
            float lowerBarStart;
            float lowerBarEnd;
            float upperBarStart;
            float upperBarEnd;

            if (toEnter)
            {
                lowerBarStart = _lowerBarInitialY;
                upperBarStart = _upperBarInitialY;
                lowerBarEnd = upperBarEnd = 0;
            }
            else 
            {
                lowerBarEnd = _lowerBarInitialY;
                upperBarEnd = _upperBarInitialY;
                lowerBarStart = upperBarStart = 0;
                _canvasGroup.interactable = false;
            }

            TweenHandler.TweenFloat(lowerBarStart, lowerBarEnd, animationDuration, (float value) =>
            {
                lowerBar.anchoredPosition = new Vector3(lowerBar.anchoredPosition.x, value);
            });

            TweenHandler.TweenFloat(upperBarStart, upperBarEnd, animationDuration, (float value) =>
            {
                upperBar.anchoredPosition = new Vector3(upperBar.anchoredPosition.x, value);
            });

            TweenHandler.Callback(animationDuration, () =>
            {
                if (!toEnter)
                {
                    CanvasManager.instance?.ActivateHUD();
                    CinematicUIEvent cinematicUIEvent = new CinematicUIEvent(false);
                    EventBus.Raise(cinematicUIEvent);
                    return;
                }

                _canvasGroup.interactable = true;
            });
        }

        public void StartCinematicEnd()
        {
            StartBarAnimation(false);
        }

        public void SetScreenButtonActivation(bool toActivate)
        {
            screenButton.gameObject.SetActive(toActivate);
        }
    }
}