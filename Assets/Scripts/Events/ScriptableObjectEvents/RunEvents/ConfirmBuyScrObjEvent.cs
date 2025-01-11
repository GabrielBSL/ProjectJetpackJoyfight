using Main.Events.RunEvents;
using UnityEngine;

namespace Main.Events.ScrObj.RunEvents
{
    [CreateAssetMenu(fileName = "scrObj_Event", menuName = "Custom/Event/Confirm buy event")]
    public class ConfirmBuyScrObjEvent : ScrObjEvent
    {
        public override void Invoke()
        {
            base.Invoke();

            ConfirmBuyEvent confirmBuyEvent = new ConfirmBuyEvent();
            EventBus.Raise(confirmBuyEvent);
        }
    }
}