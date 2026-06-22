using Guidance;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace Units
{
    public class Enemy : Unit
    {
        public Transform PlayerTransform;

        private readonly float _visionRange;
        private readonly float _visionAngle;

        public List<GameObject> PatrolPoints;
        
        public Enemy(int maxHealth, float movementSpeed, float rotationSpeed, int attackDamage, float attackDistance, 
            float hearingRadius, HearingRange hearingRange, Transform gameObjectTransform, VisionCone visionCone, 
            float visionRange, float visionAngle, Transform playerTransform, Transform giantTransform, 
            List<GameObject> patrolPoints)
            : base(maxHealth, movementSpeed, rotationSpeed, attackDamage, attackDistance, hearingRadius, gameObjectTransform)
        {
            hearingRange.Radius = hearingRadius;
            visionCone.radius = visionRange;
            visionCone.angle = visionAngle;
            visionCone.height = 0.5f;
            
            PatrolPoints = patrolPoints;
            
            
            PlayerTransform = playerTransform;
            GiantTransform = giantTransform;
            
            _visionRange = visionRange;
            _visionAngle = visionAngle;
        }
        
        public bool CanSeeTarget(Vector3 target)
        {
            var direction = target - GameObjectTransform.position;
            var angle = Vector3.Angle(direction, GameObjectTransform.forward);

            return direction.magnitude < _visionRange && angle < _visionAngle/2;
        }
    }
}
