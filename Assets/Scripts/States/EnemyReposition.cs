using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class EnemyReposition : EnemyState
    {
        public EnemyReposition(Units.Enemy unit, NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit,  agent, animator, playInGameSound)
        {
            StateType = EnemyStateType.Reposition;
        }
        
        public override void Enter()
        {
            base.Enter();
        }

        public override void Update()
        {
            base.Update();
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}
