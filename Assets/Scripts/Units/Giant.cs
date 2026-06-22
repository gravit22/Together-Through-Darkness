using System;
using Guidance;
using UnityEngine;
using System.Collections.Generic;

namespace Units
{
    public class Giant : Unit
    {
        public Vector3 AttackSource;
        public int AttackNumber;
        public List<GameObject> Gates;
        
        public Giant(int maxHealth, float movementSpeed, float rotationSpeed, int attackDamage, float attackDistance, 
            float hearingRadius, HearingRange hearingRange,  Transform gameObjectTransform, List<GameObject> gates)
            : base(maxHealth, movementSpeed, rotationSpeed, attackDamage, attackDistance, hearingRadius, gameObjectTransform)
        {
            hearingRange.Radius = hearingRadius;
            Gates = gates;
            
        }

        public void Heal(int amount)
        {
            Health += amount;
        }
        
        public void TakeDamage(int damage, Vector3 attackSource)
        {
            TakeDamage(damage);
            AttackSource = attackSource;
        }

        public GameObject GetGateIfClose()
        {
            foreach (var gate in Gates)
            {
                if (DistanceToTarget(gate.transform.position) < 5)
                {
                    if (!gate.GetComponent<OpenGate>().isGateOpen)
                    {
                        return gate;
                    }
                }
            }
            
            return null;
        }
    }
}
