using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class GiantAttack : GiantState
    {
        public GiantAttack(Units.Giant unit,  NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit, agent, animator, playInGameSound)
        {
            StateType = GiantStateType.Attack;
            Agent.speed = 0;
            Agent.isStopped = true;
            GiantUnit.AttackNumber = 0;
        }
        
        public override void Enter()
        {
            base.Enter();
            Animator.SetTrigger(AttackTrigger);
        }

        public override void Update()
        {
            base.Update();
            Stop();
            if (GiantUnit.AttackSource == Vector3.zero || GiantUnit.AttackNumber > 0)
            {
                NextState = new GiantIdle(GiantUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
                GiantUnit.AttackSource  = Vector3.zero;
                return;
            }
            
            GiantUnit.RotateToTarget(GiantUnit.AttackSource);
        }

        public override void Exit()
        {
            base.Exit();
            Animator.ResetTrigger(AttackTrigger);
        }
    }
}
