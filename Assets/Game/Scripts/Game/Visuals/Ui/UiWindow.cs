using System;
using Infrastructure.GameServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Ui
{
    public abstract class UiWindow : MonoBehaviour, IUiWindow
    {
        [field: SerializeField] public bool RequiresCursor { get; protected set; }
        [field: SerializeField] public string Id { get; protected set; }
        [field: SerializeField] public bool Active { get; protected set; }
        
        public event Action OnBeforeDestroy;
        public event Action OnEscape;
        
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

        public virtual void HandleOnEscapePressed()
        {
            OnEscape?.Invoke();
        }

        protected virtual void OnDestroy()
        {
            OnBeforeDestroy?.Invoke();
        }
    }
}
