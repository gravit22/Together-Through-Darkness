using System;
using Guidance;
using States;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

namespace Giant
{
    public class GiantInstance : MonoBehaviour
    {
        public Units.Giant Giant;
        
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float movementSpeed = 5f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private int attackDamage = 30;
        [SerializeField] private float hearingRadius = 5f;
        [SerializeField] private float attackDistance = 1;

        [SerializeField] private HearingRange hearingRange;
        
        [SerializeField] private Animator animator;
        [SerializeField] private List<GameObject> gates;
        
        [SerializeField] private PlayInGameSound playInGameSound;
        
        private GiantState _currentState;
        
        private void Awake()
        {
            Giant = new Units.Giant(maxHealth, movementSpeed, rotationSpeed, attackDamage, attackDistance, hearingRadius,  
                hearingRange, gameObject.transform, gates);
            _currentState = new GiantIdle(Giant, GetComponent<NavMeshAgent>(), animator, playInGameSound);
        }
        
        void Update()
        {
            _currentState = _currentState.Process();
        }
        
        public void DestroyInstance()
        {
            Destroy(gameObject);
        }

        private void OnEnable()
        {
            Giant.Died += OnDied;
        }

        private void OnDisable()
        {
            Giant.Died -= OnDied;
        }

        private void OnDied()
        {
            animator.SetTrigger("dieTrigger");
        }

        private void OnDestroy()
        {
            Giant.Dispose();
        }
    }
}
