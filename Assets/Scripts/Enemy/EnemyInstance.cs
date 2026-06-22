using System;
using Guidance;
using States;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

namespace Enemy
{
    public class EnemyInstance : MonoBehaviour
    {
        public Units.Enemy Enemy;

        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float movementSpeed = 3.5f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private int attackDamage = 20;
        [SerializeField] private float hearingRadius = 5;
        [SerializeField] private float attackDistance = 1;
        [SerializeField] private float visionRange = 5;
        [SerializeField] private float visionAngle = 90;
        [SerializeField] private List<GameObject> patrolPoints;
        
        [SerializeField] private HearingRange hearingRange;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform giantTransform;
        [SerializeField] private VisionCone visionCone;
        
        
        [SerializeField] private Animator animator;
        [SerializeField] private PlayInGameSound playInGameSound;
        
        private EnemyState _currentState;

        private void Awake()
        {
            Enemy = new Units.Enemy(maxHealth, movementSpeed, rotationSpeed, attackDamage, attackDistance, hearingRadius, 
                hearingRange, gameObject.transform, visionCone, visionRange, visionAngle, playerTransform, giantTransform, 
                patrolPoints);
            _currentState = new EnemyIdle(Enemy, GetComponent<NavMeshAgent>(), animator, playInGameSound);
        }
        
        // Update is called once per frame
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
            Enemy.Died += OnDied;
        }

        private void OnDisable()
        {
            Enemy.Died -= OnDied;
        }

        private void OnDied()
        {
            animator.SetTrigger("dieTrigger");
        }

        private void OnDestroy()
        {
            Enemy.Dispose();
        }
    }
}
