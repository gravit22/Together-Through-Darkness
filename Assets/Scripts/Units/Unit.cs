using UnityEngine;
using System;

namespace Units
{
    public class Unit : IDisposable
    {
        public event Action Died;
        public event Action HealthChanged;

        public int maxHealth = 0;
        private int _health = 0;

        public int Health
        {
            get =>  _health;
            set
            {
                _health = Mathf.Clamp(value, 0, maxHealth);
                HealthChanged?.Invoke();
            }
        }
        public float movementSpeed = 5f;
        public float rotationSpeed = 10f;
        public int attackDamage = 0;
        private float attackDistance = 0;
        private float hearingRadius = 0f;
        protected Transform GameObjectTransform;
        public Transform GiantTransform;
        
        public Vector3 LocationToCheck = Vector3.zero;
        public Transform PursueTarget;
        
        private bool isDead = false;

        protected Unit(int maxHealth, float movementSpeed, float rotationSpeed, int attackDamage, float attackDistance, 
            float hearingRadius, Transform gameObjectTransform)
        {
            this.maxHealth = maxHealth;
            this.movementSpeed = movementSpeed;
            this.rotationSpeed = rotationSpeed;
            this.attackDamage = attackDamage;
            this.attackDistance = attackDistance;
            this.hearingRadius = hearingRadius;
            GameObjectTransform = gameObjectTransform;

            Health = maxHealth;
            
            // Connect signals
            SoundSourceSpawner.SoundSourceSpawned += OnSoundHeard;
        }

        public void Dispose()
        {
            SoundSourceSpawner.SoundSourceSpawned -= OnSoundHeard;
        }

        public virtual void TakeDamage(int damage)
        {
            if (isDead)  return;
            
            Health -= damage;

            if (Health <= 0)
            {
                isDead = true;
                Died?.Invoke();
            }
        }
        
        private void OnSoundHeard(Vector3 soundPosition)
        {
            if (hearingRadius > 1 && GameObjectTransform)
            {
                if (Vector3.Distance(GameObjectTransform.position, soundPosition) < hearingRadius)
                {
                    LocationToCheck = soundPosition;
                }
            }
        }
        
        public bool CanAttackTarget(Vector3 target)
        {
            if (attackDistance <= 0)
            {
                return false;
            }
            
            var direction = target - GameObjectTransform.position;
            return direction.magnitude < attackDistance;
        }

        public float DistanceToTarget(Vector3 target)
        {
            if (GameObjectTransform == null)
            {
                return 100000;
            }
            
            var direction = target - GameObjectTransform.position;
            return direction.magnitude;
        }
        
        public void RotateToTarget(Vector3 target)
        {
            var direction = target - GameObjectTransform.position;
            direction.y = 0;
        
            GameObjectTransform.rotation = Quaternion.Slerp(GameObjectTransform.rotation, Quaternion.LookRotation(direction), 
                rotationSpeed * Time.deltaTime);
        }

        public void ReplicateTargetRotation(Quaternion targetRotation)
        {
            GameObjectTransform.rotation = Quaternion.Slerp(GameObjectTransform.rotation, targetRotation, 
                rotationSpeed * Time.deltaTime);
        }
    }
}
