using UnityEngine;

namespace Units
{
    public class Breakable : Units.Unit
    {
        public Breakable(int maxHealth)
        : base(maxHealth, 0, 0, 0, 0, 0, null)
        {
            return;
        }
    }
}
