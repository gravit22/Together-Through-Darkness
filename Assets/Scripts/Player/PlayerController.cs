using System;
using Giant;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerController : MonoBehaviour
    {
        private PlayerInstance _playerInstance;
        [SerializeField] private GiantInstance giantInstance;
        private CharacterController _controller;
        [SerializeField] private RotateCamera rotateCamera;
        [SerializeField] private PlayInGameSound playInGameSound;

        private PlayerInputActions _inputActions;
        private Vector2 _moveInput;
        private Quaternion _rotationDestination;

        private bool isFootstepPlaying = false;

        private void Awake()
        {
            _inputActions = new PlayerInputActions();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _controller = GetComponent<CharacterController>();
            _playerInstance = GetComponent<PlayerInstance>();
        }

        // Update is called once per frame
        void Update()
        {
            var companion = _playerInstance.Companion;
            if (companion.Health <= 0)
            {
                return;
            }
            var gravitationalPull = Physics.gravity.y * Time.deltaTime;
            var move = new Vector3(_moveInput.x, 0, _moveInput.y);

            // Rotate movement based on camera orientation
            move = rotateCamera.targetRotation * Quaternion.Euler(0, -45, 0) * move;
            var speed = companion.movementSpeed * Time.deltaTime;
            
            // change the player state based on is it moving or not
            if (move.sqrMagnitude > speed * speed)
            {
                _playerInstance.ChangeState(PlayerInstance.State.Running);
                if (!isFootstepPlaying)
                {
                    playInGameSound.PlayPlayerFootstep();
                    isFootstepPlaying = true;
                }
            }
            else
            {
                _playerInstance.ChangeState(PlayerInstance.State.Idle);
                playInGameSound.StopPlayerFootstep();
                isFootstepPlaying = false;
            }

            move.y = gravitationalPull;

            _controller.Move(move * speed);
        }

        private void OnEnable()
        {
            _inputActions.Player.Enable();
            _inputActions.Player.Move.performed += OnMove;
            _inputActions.Player.Move.canceled += OnMove;
            _inputActions.Player.Shout.performed += OnShoutPressed;
            _inputActions.Player.Heal.performed += OnHealPressed;
            _inputActions.Player.CameraRotation.performed += OnRotateCameraPressed;
        }

        private void OnDisable()
        {
            _inputActions.Player.Disable();
            _inputActions.Player.Move.performed -= OnMove;
            _inputActions.Player.Move.canceled -= OnMove;
            _inputActions.Player.Shout.performed -= OnShoutPressed;
            _inputActions.Player.Heal.performed -= OnHealPressed;
            _inputActions.Player.CameraRotation.performed -= OnRotateCameraPressed;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
        }

        private void OnShoutPressed(InputAction.CallbackContext context)
        {
            return;
            GetComponent<SoundSourceSpawner>().SpawnSoundSource();
        }

        private void OnHealPressed(InputAction.CallbackContext context)
        {
            if (_playerInstance.Companion.DistanceToTarget(_playerInstance.Companion.GiantTransform.position) <=
                _playerInstance.Companion.HealDistance && GameManager.Instance.HealsAmount > 0)
            {
                _playerInstance.ChangeState(PlayerInstance.State.ApplyEffect);
            }
        }

        private void OnRotateCameraPressed(InputAction.CallbackContext context)
        {
            if (!rotateCamera.IsReachedDestination())
            {
                return;
            }
            
            var direction = context.ReadValue<float>();

            _rotationDestination = rotateCamera.gameObject.transform.rotation * Quaternion.Euler(0, direction * -90, 0);
            
            rotateCamera.targetRotation = _rotationDestination;
        }
    }
}
