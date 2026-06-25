using Infrastructure.GameServices;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;

namespace Game.Ui
{
    public abstract class UiWindow : MonoBehaviour, IUiWindow
    {
        [Inject] private UiController _uiController;

        [field: SerializeField] public bool RequiresCursor { get; protected set; }
        [field: SerializeField] public string Id { get; protected set; }
        [field: SerializeField] public bool Active { get; protected set; }
        [SerializeField] protected UIDocument _document;

        protected VisualElement _root;

        public virtual void Initialize()
        {
            _root = _document.rootVisualElement;
        }

        public virtual void Show()
        {
            _root.style.display = DisplayStyle.Flex;
            Active = true;
        }

        public virtual void Toggle()
        {
            if (Active)
            {
                _root.style.display = DisplayStyle.None;
                Active = false;
            }
            else
            {
                _root.style.display = DisplayStyle.Flex;
                Active = true;
            }
        }

        public virtual void Hide()
        {
            _root.style.display = DisplayStyle.None;
            Active = false;
        }

        public virtual void RequestShow()
        {
            _uiController.ShowUi(this);
        }

        public virtual void RequestToggle()
        {
            _uiController.ToggleUi(this);
        }

        public virtual void RequestHide()
        {
            _uiController.HideUi(this);
        }

        public virtual void OnEscape()
        {
            RequestHide();
        }

        protected virtual void OnDestroy()
        {
            RequestHide();
        }
    }
}
