namespace Main.Events.UI
{
    public class ActionButtonCommandEvent : EventData
    {
        public bool pressed;

        public ActionButtonCommandEvent(bool pressed)
        {
            this.pressed = pressed;
        }
    }
}
