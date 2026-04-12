using UnityEngine;
using Infrastructure.Input;
using Unity.Netcode;
using VContainer;
using Infrastructure.Settings;

namespace Game.Entities
{
    public class PlayerCameraController : NetworkBehaviour
    {
        [SerializeField] private GameObject _camera;
        [SerializeField] private Transform _headTransform;
        [SerializeField] private Transform _playerTransform;

        [Inject] private SettingsService _settings;
        [Inject] private PlayerInput _input;

        private float _yaw;
        private float _pitch;

        public override void OnNetworkSpawn()
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log("OnNetworkSpawn is called");
#endif
            if (IsOwner)
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.Log($"Spawned player: is owner: {IsOwner}");
#endif
                _camera.SetActive(true);
            }
        }

        public void Update()
        {
            _yaw += _input.LookInput.x * Time.deltaTime * _settings.PlayerCameraSensitivity;
            _pitch -= _input.LookInput.y * Time.deltaTime * _settings.PlayerCameraSensitivity;
            _pitch = Mathf.Clamp(_pitch, -90f, 90f);

            _headTransform.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            _playerTransform.rotation = Quaternion.Euler(0f, _yaw, 0f);
        }
    }
}
