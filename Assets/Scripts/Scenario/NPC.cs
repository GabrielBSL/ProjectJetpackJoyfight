using Main.Config;
using Main.Events;
using Main.Events.UI;
using Main.Player;
using Main.UI;
using Main.VCamera;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Main.Scenario
{
    public class NPC : Interactable
    {
        [Header("Dialogue")]
        [SerializeField] private Dialogue[] dialogues;
        [SerializeField] private GameObject speechBubble;
        [SerializeField] private TextMeshProUGUI speechText;
        [SerializeField] private UIButton[] speechButtons;

        [Header("Camera")]
        [SerializeField] private Transform cameraFocusPoint;

        private bool _onDialogue;
        private bool _nextDialogueAction;

        protected override void Awake()
        {
            base.Awake();
            speechBubble.SetActive(false);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<ScreenTouchCommandEvent>(SkipDialogueState);
        }
        private void OnDisable()
        {
            EventBus.Unsubscribe<ScreenTouchCommandEvent>(SkipDialogueState);
        }

        public override void Interact(PlayerController player)
        {
            base.Interact(player);

            if(dialogues.Length == 0 )
            {
                return;
            }

            int randomDialogue = Random.Range(0, dialogues.Length);
            StartDialogue(dialogues[randomDialogue].TextPromps());
        }

        protected void StartDialogue(Dialogue.TextPrompt[] textPromps, bool autoText = false)
        {
            _onDialogue = true;
            _nextDialogueAction = false;
            speechBubble.SetActive(true);

            for (int i = 0; i < speechButtons.Length; i++)
            {
                speechButtons[i]?.gameObject.SetActive(false);
            }

            CameraController.instance?.Follow(cameraFocusPoint);

            CanvasManager.instance?.ActivateCinematicUI();
            CinematicUIEvent cinematicUIEvent = new CinematicUIEvent(true);
            EventBus.Raise(cinematicUIEvent);

            StartCoroutine(SpeechBubbleFillCoroutine(textPromps, autoText));
        }

        private IEnumerator SpeechBubbleFillCoroutine(Dialogue.TextPrompt[] textPromps, bool autoText)
        {
            speechText.fontSize = TextConfig.TextSize;

            for (int i = 0; i < textPromps.Length; i++)
            {
                speechText.text = "";
                textPromps[i].startTextEvent?.Invoke();

                string currentText = textPromps[i].text;

                //Character animation, one letter at a time
                for (int j = 0; j < currentText.Length; j++)
                {
                    if (_nextDialogueAction)
                    {
                        _nextDialogueAction = false;
                        break;
                    }

                    speechText.text += currentText[j];
                    yield return new WaitForSeconds(TextConfig.charAnimationTime);
                }

                speechText.text = currentText;

                if (textPromps[i].branches.Length > 0)
                {
                    CanvasManager.instance?.SetCinematicUIScreenButtonActivation(false);

                    for (int j = 0; j < textPromps[i].branches.Length && j < speechButtons.Length; j++)
                    {
                        int branchIndex = j;

                        speechButtons[j]?.gameObject.SetActive(true);
                        speechButtons[j]?.SetText(textPromps[i].branches[j].branchText);
                        speechButtons[j]?.RemoveActions();
                        speechButtons[j]?.OnPressed(() =>
                        {
                            StartDialogue(textPromps[i].branches[branchIndex].branchDialogue.TextPromps(), autoText);
                        });
                    }

                    yield break;
                }

                if (autoText)
                {
                    yield return new WaitForSeconds(TextConfig.autoTextDelay);
                    continue;
                }

                while(true)
                {
                    if (_nextDialogueAction)
                    {
                        _nextDialogueAction = false;
                        textPromps[i].endTextEvent?.Invoke();
                        break;
                    }

                    yield return null;
                }
            }

            _onDialogue = false;
            speechBubble.SetActive(false);

            CanvasManager.instance?.EndCinematicUI();
        }

        private void SkipDialogueState(ScreenTouchCommandEvent eventData)
        {
            _nextDialogueAction = true;
        }

        private void OnDrawGizmos()
        {
            if(cameraFocusPoint == null)
            {
                return;
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(cameraFocusPoint.position, .3f);
        }
    }
}
