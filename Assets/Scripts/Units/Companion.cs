using UnityEngine;

namespace Units
{
    public class Companion : Unit
    {
        public float HealDistance;
        public int HealAmount;
        public Companion(int maxHealth, float movementSpeed, float rotationSpeed, Transform gameObjectTransform, 
            Transform giantTransform, float healDistance, int healAmount)
            : base(maxHealth, movementSpeed, rotationSpeed, 0, 0, 0, gameObjectTransform)
        {
            GiantTransform = giantTransform;
            HealDistance = healDistance;
            HealAmount = healAmount;
        }
    }

}
