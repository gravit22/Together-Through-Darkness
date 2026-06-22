using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class GiantIdle :GiantState
    {
        public GiantIdle(Units.Giant unit, NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit, agent, animator, playInGameSound)
        {
            StateType = GiantStateType.Idle;
        }

        public override void Enter()
        {
            base.Enter();
            Animator.SetBool(IsIdle, true);
        }

        public override void Update()
        {
            base.Update();
            if (GiantUnit.AttackSource != Vector3.zero)
            {
                NextState = new GiantAttack(GiantUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            } else if (GiantUnit.LocationToCheck != Vector3.zero)
            {
                NextState = new GiantAlerted(GiantUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            } else if (GiantUnit.GetGateIfClose())
            {
                NextState = new GiantPursue(GiantUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            }
        }

        public override void Exit()
        {
            base.Exit();
            Animator.SetBool(IsIdle, false);
        }
    }
}
