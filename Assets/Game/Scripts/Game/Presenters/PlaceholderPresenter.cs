using Game.Ui;

namespace Game.Presenters
{
    public sealed class PlaceholderPresenter : Presenter<PlaceholderUi>
    {
        public void Construct(PlaceholderUi uiWindow)
        {
            _uiWindow = uiWindow;
        }
    }
}