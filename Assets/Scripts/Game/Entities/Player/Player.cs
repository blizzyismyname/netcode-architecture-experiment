using Infrastructure.Input;
using Infrastructure.Networking;
using Infrastructure.Settings;
using StateMachine;
using System;
using Unity.Netcode;
using UnityEngine;
using VContainer;

namespace Game.Entities
{
    public class Player : NetworkBehaviour
    {
        #region Fields

        private const uint BUFFER_SIZE = 1024;
        private const float OBSERVER_SMOOTH_SPEED = 45f;

        /// Dependencies ///
        [Inject] private SettingsService _settings;
        [Inject] private PlayerInput _playerInput;

        [SerializeField] private PlayerLinker _playerLinker;

        private CharacterController _cc;
        private Transform _playerTransform;
        private Transform _headTransform;

        private PlayerJumpBufferHandler _jumpBufferHandler;
        private PlayerCoyoteTimeHandler _coyoteTimeHandler;
        private SurfaceChecker _groundChecker;
        private SurfaceChecker _ceilingChecker;
        private PlayerLocomotion _locomotion;
        private FiniteStateMachine _stateMachine;

        /// Events ///

        public event Action<PlayerState> OnStateUpdate;
        public event Action<PlayerState> OnReconcile;

        /// Variables ///
        private uint _tick = 0;
        private float _timeAccumulator = 0f;
        private InputSnapshot[] _snapshotBuffer = new InputSnapshot[BUFFER_SIZE];

        private float _yaw;
        private float _pitch;

        private readonly NetworkVariable<PlayerState> _networkState = new NetworkVariable<PlayerState>(writePerm: NetworkVariableWritePermission.Server);

        private PlayerState? _lastReconciliationState;

        #endregion

        public void Construct(
            PlayerLocomotion playerLocomotion,
            FiniteStateMachine stateMachine,
            PlayerJumpBufferHandler jumpBufferHandler,
            PlayerCoyoteTimeHandler coyoteTimeHandler,
            SurfaceChecker groundChecker,
            SurfaceChecker ceilingChecker)
        {
            _locomotion = playerLocomotion;
            _stateMachine = stateMachine;
            _jumpBufferHandler = jumpBufferHandler;
            _coyoteTimeHandler = coyoteTimeHandler;
            _groundChecker = groundChecker;
            _ceilingChecker = ceilingChecker;

            _cc = _playerLinker.CharacterController;
            _headTransform = _playerLinker.HeadTransform;
            _playerTransform = _playerLinker.PlayerTransform;
        }

        public void Initialize()
        {
            if (!IsOwner && !IsServer) HandleObserverInitialize();
            _stateMachine.OnStateChange += (States state) => Debug.Log(state);
        }

        public override void OnNetworkSpawn()
        {
            if (IsOwner) _playerLinker.CameraObject.SetActive(true);
        }

        private void Update()
        {
            if (IsOwner && !IsServer)
            {
                HandleClientOwnerUpdate();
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

                if (IsServer) HandleHostSimmulation();
                else HandleClientSimmulation();
            }
        }

        private void Simulate(InputSnapshot inputSnapshot)
        {
            _ceilingChecker.Tick();
            _groundChecker.Tick();

            _jumpBufferHandler.Tick(inputSnapshot);
            _coyoteTimeHandler.Tick();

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
            if (_lastReconciliationState.HasValue)
            {
                HandleReconciliation(_lastReconciliationState.Value);
                _lastReconciliationState = null;
            }
        }

        private void HandleClientSimmulation()
        {
            var snapshot = _playerInput.GetInputSnapshot();
            snapshot.SetTick(_tick);

            _snapshotBuffer[_tick % BUFFER_SIZE] = snapshot;

            Simulate(snapshot);

            SendDataToServerRpc(snapshot, _yaw, _pitch, transform.position);
        }


        [Rpc(SendTo.Owner)]
        private void ReconcileClientRpc(PlayerState state)
        {
            _lastReconciliationState = state;
        }

        private void HandleReconciliation(PlayerState state)
        {
            int tickDelta = (int)(_tick - state.Tick);

            if (tickDelta < 0 || tickDelta > BUFFER_SIZE) return;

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

            var stateAfterReconciliation = GetPlayerState();

            OnReconcile?.Invoke(stateAfterReconciliation);
        }

        #endregion

        #region Host owner

        private void HandleHostSimmulation()
        {
            var snapshot = _playerInput.GetInputSnapshot();

            Simulate(snapshot);

            var state = GetPlayerState();
            _networkState.Value = state;

            OnStateUpdate?.Invoke(state);
        }

        #endregion

        #region Server

        private PlayerState GetPlayerState()
        {
            return new PlayerState
            {
                Position = _playerTransform.position,
                LocalVelocity = _locomotion.Velocity,
                PlayerRotation = _playerTransform.rotation,
                HeadLocalRotation = _headTransform.localRotation,
                StateMachineState = _stateMachine.State
            };
        }

        [Rpc(SendTo.Server)]
        private void SendDataToServerRpc(InputSnapshot snapshot, float clientYaw, float clientPitch, Vector3 clientPosition)
        {
            _headTransform.localRotation = Quaternion.Euler(clientPitch, 0f, 0f);
            transform.rotation = Quaternion.Euler(0f, clientYaw, 0f);

            Simulate(snapshot);

            var serverState = GetPlayerState();
            _networkState.Value = serverState;

            if (Vector3.Distance(transform.position, clientPosition) > 0.01f)
                ReconcileClientRpc(serverState);
        }

        #endregion

        #region Observer

        private void HandleObserverInitialize()
        {
            _networkState.OnValueChanged += HandleObserverUpdate;
        }

        private void HandleObserverUpdate(PlayerState pervState, PlayerState newState)
        {
            transform.position = Vector3.Lerp(transform.position, newState.Position, Time.deltaTime * OBSERVER_SMOOTH_SPEED);
            transform.rotation = Quaternion.Slerp(transform.rotation, newState.PlayerRotation, Time.deltaTime * OBSERVER_SMOOTH_SPEED);
            _headTransform.localRotation = Quaternion.Slerp(_headTransform.localRotation, newState.HeadLocalRotation, Time.deltaTime * OBSERVER_SMOOTH_SPEED);

            OnStateUpdate?.Invoke(newState);
        }

        #endregion
    }
}