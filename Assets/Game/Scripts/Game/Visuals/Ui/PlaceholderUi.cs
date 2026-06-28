namespace Game.Ui
{
    public class PlaceholderUi : UiWindow
    {
        public override void Initialize() { }
        
        public override void Show()
        {
            Active = true;
        }

        public override void Toggle()
        {
            Active = !Active;
        }

        public override void Hide()
        {
            Active = false;
        }
    }
}