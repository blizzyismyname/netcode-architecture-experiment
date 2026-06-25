using Infrastructure.GameServices;
using UnityEngine;
using VContainer;

namespace Game.Entities
{
    public class PlayerCameraController : MonoBehaviour
    {
        [Inject] private PlayerInput _playerInput;
        [Inject] private SettingsService _settings;

        private Transform _headTransform;

        private bool _enabled;

        public float Yaw { get; private set; }
        public float Pitch { get; private set; }

        public void Construct(Transform headTransform)
        {
            _headTransform = headTransform;
        }

        private void LateUpdate()
        {
            if (_enabled) RotateCamera();
        }

        public void SetEnabled(bool value)
        {
            _enabled = value;
        }

        public void SetRotation(float yaw, float pitch)
        {
            Yaw = yaw;
            Pitch = pitch;

            _headTransform.localRotation = Quaternion.Euler(Pitch, 0f, 0f);
            transform.rotation = Quaternion.Euler(0f, Yaw, 0f);
        }

        private void RotateCamera()
        {
            float sensitivity = _settings.MouseSensitivity;

            Yaw += _playerInput.LookInput.x * sensitivity * Time.deltaTime;
            Pitch -= _playerInput.LookInput.y * sensitivity * Time.deltaTime;
            Pitch = Mathf.Clamp(Pitch, -90f, 90f);

            _headTransform.localRotation = Quaternion.Euler(Pitch, 0f, 0f);
            transform.rotation = Quaternion.Euler(0f, Yaw, 0f);
        }
    }
}