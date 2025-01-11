namespace Main.Events.UI
{
    public class CinematicUIEvent : EventData
    {
        public bool activating;

        /// <summary>
        /// Informs the current status of the cinematic ui
        /// </summary>
        /// <param name="activating"></param>
        public CinematicUIEvent(bool activating) { this.activating = activating; }
    }
}
