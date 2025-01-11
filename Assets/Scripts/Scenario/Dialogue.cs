using Main.Events;
using UnityEngine;

namespace Main.Scenario
{
    [CreateAssetMenu(fileName = "scrObj_Dialogue", menuName = "Custom/Dialogue")]
    public class Dialogue : ScriptableObject
    {
        [System.Serializable]
        public struct TextBranch
        {
            public string branchText;
            public Dialogue branchDialogue;
        }

        [System.Serializable]
        public struct TextPrompt
        {
            public CustomEvent startTextEvent;
            public string text;
            public CustomEvent endTextEvent;
            public TextBranch[] branches;
        }

        [SerializeField] private TextPrompt[] textPromps;

        public TextPrompt[] TextPromps() { return textPromps; }
    }
}
