using Infrastructure.Input;
using Infrastructure.Networking;
using Infrastructure.Settings;
using StateMachine;
using Unity.Netcode;
using UnityEngine;
using VContainer;

namespace Game.Entities
{
    public class Player : NetworkBehaviour
    {
        private const uint BUFFER_SIZE = 1024;
        private const float OBSERVER_SMOOTH_SPEED = 45f;

        [SerializeField] private CharacterController _cc;
        [SerializeField] private GameObject _camera;
        [SerializeField] private Transform _headTransform;

        [Inject] private SettingsService _settings;
        [Inject] private PlayerInput _playerInput;

        private PlayerLocomotion _locomotion;
        private FiniteStateMachine _stateMachine;

        private uint _tick = 0;
        private float _timeAccumulator = 0f;
        private InputSnapshot[] _snapshotBuffer;

        private float _yaw;
        private float _pitch;

        private readonly NetworkVariable<Vector3> _networkPosition = new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<Quaternion> _networkRotation = new NetworkVariable<Quaternion>(writePerm: NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<Quaternion> _networkHeadRotation = new NetworkVariable<Quaternion>(writePerm: NetworkVariableWritePermission.Server);

        private PlayerNetworkState? _lastReceivedServerState;

        public void Initialize(PlayerLocomotion playerLocomotion, FiniteStateMachine stateMachine)
        {
            _locomotion = playerLocomotion;
            _stateMachine = stateMachine;
            _snapshotBuffer = new InputSnapshot[BUFFER_SIZE];
        }

        public override void OnNetworkSpawn()
        {
            if (IsOwner) _camera.SetActive(true);

        }

        private void Update()
        {
            if (IsOwner && !IsServer)
            {
                HandleClientOwnerUpdate();
            }
            else if (!IsServer)
            {
                HandleObserverUpdate();
            }

            if (IsOwner) HandleSimulationTick();
        }

        private void LateUpdate()
        {
            if (IsOwner) RotateCamera();
        }

        private void HandleSimulationTick()
        {
            _timeAccumulator += Time.deltaTime;
            while (_timeAccumulator >= Constants.SIMULATION_DELTA_TIME)
            {
                _timeAccumulator -= Constants.SIMULATION_DELTA_TIME;
                _tick++;

                if (IsHost) HandleHostSimmulation();
                else HandleClientSimmulation();
            }
        }

        private void Simulate(InputSnapshot inputSnapshot)
        {
            _stateMachine.Tick(inputSnapshot);
            _locomotion.ApplyMovement();
        }

        private void RotateCamera()
        {
            float sensitivity = _settings.MouseSensitivity;

            _yaw += _playerInput.LookInput.x * sensitivity * Time.deltaTime;
            _pitch -= _playerInput.LookInput.y * sensitivity * Time.deltaTime;
            _pitch = Mathf.Clamp(_pitch, -90f, 90f);

            _headTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
        }


        #region Client owner

        private void HandleClientOwnerUpdate()
        {
            if (_lastReceivedServerState.HasValue)
            {
                HandleReconciliation(_lastReceivedServerState.Value);
                _lastReceivedServerState = null;
            }
        }

        private void HandleClientSimmulation()
        {
            var snapshot = _playerInput.GetInputSnapshot();
            snapshot.SetTick(_tick);

            _snapshotBuffer[_tick % BUFFER_SIZE] = snapshot;

            Simulate(snapshot);

            SendDataToServerRpc(snapshot, _yaw, _pitch);
        }


        [Rpc(SendTo.Owner)]
        private void ReconcileClientRpc(uint serverTick, PlayerNetworkState serverState)
        {
            _lastReceivedServerState = serverState;
        }

        private void HandleReconciliation(PlayerNetworkState state)
        {
            int tickDelta = (int)(_tick - state.Tick);

            if (tickDelta < 0 || tickDelta > BUFFER_SIZE) return;

            if (Vector3.Distance(transform.position, state.Position) > 0.01f)
            {
                _cc.enabled = false;
                transform.position = state.Position;
                _cc.enabled = true;

                for (int i = 0; i < tickDelta; i++)
                {
                    uint tickToResimulate = state.Tick + 1 + (uint)i;
                    uint bufferIndex = tickToResimulate % BUFFER_SIZE;

                    InputSnapshot oldInput = _snapshotBuffer[bufferIndex];

                    Simulate(oldInput);
                }
            }
        }

        #endregion

        #region Host owner

        private void HandleHostSimmulation()
        {
            var snapshot = _playerInput.GetInputSnapshot();

            Simulate(snapshot);

            SendStateToNetwork();
        }

        #endregion

        #region Server

        private void SendStateToNetwork()
        {
            _networkPosition.Value = transform.position;
            _networkRotation.Value = transform.rotation;
            _networkHeadRotation.Value = _headTransform.rotation;
        }

        [Rpc(SendTo.Server)]
        private void SendDataToServerRpc(InputSnapshot snapshot, float clientYaw, float clientPitch)
        {
            _headTransform.localRotation = Quaternion.Euler(clientPitch, 0f, 0f);
            transform.rotation = Quaternion.Euler(0f, clientYaw, 0f);

            Simulate(snapshot);

            SendStateToNetwork();

            var serverState = new PlayerNetworkState
            {
                Position = transform.position,
                Tick = snapshot.Tick
            };

            ReconcileClientRpc(snapshot.Tick, serverState);
        }

        #endregion

        #region Observer

        private void HandleObserverUpdate()
        {
            transform.position = Vector3.Lerp(transform.position, _networkPosition.Value, Time.deltaTime * OBSERVER_SMOOTH_SPEED);
            transform.rotation = Quaternion.Slerp(transform.rotation, _networkRotation.Value, Time.deltaTime * OBSERVER_SMOOTH_SPEED);

            _headTransform.localRotation = Quaternion.Slerp(_headTransform.localRotation, _networkHeadRotation.Value, Time.deltaTime * OBSERVER_SMOOTH_SPEED);
        }

        #endregion
    }
}