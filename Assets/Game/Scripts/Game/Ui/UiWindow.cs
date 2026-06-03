using Infrastructure.Events;
using Infrastructure.GameServices;
using UnityEngine;
using VContainer;

namespace Game.Ui
{
    public abstract class UiWindow : MonoBehaviour, IUiWindow
    {
        [Inject] private UiEventBus _uiEventBus;

        [field: SerializeField] public bool RequiresCursor { get; protected set; }
        [field: SerializeField] public string Id { get; protected set; }
        [field: SerializeField] public bool Active { get; protected set; }
        [SerializeField] protected GameObject _uiRoot;

        public virtual void Initialize() { }

        public virtual void Show()
        {
            _uiRoot.SetActive(true);
            Active = true;
        }

        public virtual void Toggle()
        {
            if (Active)
            {
                _uiRoot.SetActive(false);
                Active = false;
            }
            else
            {
                _uiRoot.SetActive(true);
                Active = true;
            }
        }

        public virtual void Hide()
        {
            _uiRoot.SetActive(false);
            Active = false;
        }

        public virtual void RequestShow()
        {
            _uiEventBus.Publish(new RequestShowUiEvent(this));
        }

        public virtual void RequestToggle()
        {
            _uiEventBus.Publish(new RequestToggleUiEvent(this));
        }

        public virtual void RequestHide()
        {
            _uiEventBus.Publish(new RequestHideUiEvent(this));
        }

        protected virtual void OnDisable()
        {
            RequestHide();
        }
    }
}
