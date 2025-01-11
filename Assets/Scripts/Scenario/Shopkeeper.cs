using Main.Scenario.Shop;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Scenario
{
    public class Shopkeeper : NPC
    {
        [Header("Shop dialog")]
        [SerializeField] private Dialogue successfulBuyDialog;
        [SerializeField] private Dialogue playerChangedItsMindDialog;
        [SerializeField] private Dialogue notEnoughMoneyDialog;

        private Dialogue.TextPrompt _confirmationTextPrompt = new Dialogue.TextPrompt();
        private Dialogue.TextPrompt[] _textPromptArray;

        private Dialogue.TextBranch _yesBranch;
        private Dialogue.TextBranch _noBranch;

        protected override void Awake()
        {
            base.Awake();
            _yesBranch = new Dialogue.TextBranch() { branchText = "yes", branchDialogue = successfulBuyDialog};
            _noBranch = new Dialogue.TextBranch() { branchText = "no", branchDialogue = playerChangedItsMindDialog};

            _confirmationTextPrompt.branches = new Dialogue.TextBranch[] { _yesBranch, _noBranch };
            _textPromptArray = new Dialogue.TextPrompt[] { _confirmationTextPrompt };
        }

        public void AskConfirmationDialog(string itemName, int price)
        {
            _textPromptArray[0].text = "Are you sure you want to buy " + itemName + " for " + price + " coins?";
            StartDialogue(_textPromptArray);
        }

        public void NoMoneyDialog()
        {
            StartDialogue(notEnoughMoneyDialog.TextPromps());
        }
    }
}