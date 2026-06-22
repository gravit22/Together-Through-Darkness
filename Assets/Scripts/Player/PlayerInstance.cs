using System;
using Giant;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace Player
{
    public class PlayerInstance : MonoBehaviour
    {
        public enum State {Idle, Running, Throw, Die, ApplyEffect}
        
        private static readonly int IsRunning = Animator.StringToHash("isRunning");
        private static readonly int ThrowTrigger = Animator.StringToHash("throwTrigger");
        private static readonly int IsIdle = Animator.StringToHash("isIdle");
        private static readonly int DieTrigger = Animator.StringToHash("dieTrigger");
        private static readonly int ApplyEffectTrigger = Animator.StringToHash("applyEffectTrigger");

        private State _currentState;

        [SerializeField] private Animator animator;
        
        public Units.Companion Companion;

        [SerializeField] private Transform giantTransform;
        
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float movementSpeed = 5f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float healDistance = 3f;
        [SerializeField] private int healAmount = 20;

        void Awake()
        {
            Companion = new Units.Companion(maxHealth, movementSpeed, rotationSpeed, gameObject.transform, giantTransform, 
                healDistance,  healAmount);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                ChangeState(State.Throw);
            }
        }

        public void ChangeState(State newState)
        {
            switch (newState)
            {
                case State.Idle:
                    animator.SetTrigger(IsIdle);
                    animator.ResetTrigger(IsRunning);
                    _currentState = newState;
                    break;
                case State.Running:
                    animator.SetTrigger(IsRunning);
                    animator.ResetTrigger(IsIdle);
                    _currentState = newState;
                    break;
                case State.Throw:
                    animator.SetTrigger(ThrowTrigger);
                    break;
                case State.ApplyEffect:
                    animator.SetTrigger(ApplyEffectTrigger);
                    break;
                case State.Die:
                    animator.SetTrigger(DieTrigger);
                    break;
            }
        }

        public void DestroyInstance()
        {
            Destroy(gameObject);
        }

        private void OnEnable()
        {
            Companion.Died += OnDied;
        }

        private void OnDisable()
        {
            Companion.Died -= OnDied;
        }

        private void OnDied()
        {
            ChangeState(State.Die);
        }

        private void OnDestroy()
        {
            Companion.Dispose();
        }
    }
}
