using UnityEngine;

namespace States
{
    public class GiantAlerted : GiantState
    {
        public GiantAlerted(Units.Giant unit, UnityEngine.AI.NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit, agent, animator, playInGameSound)
        {
            StateType = GiantStateType.Alerted;
        }

        public override void Enter()
        {
            base.Enter();
            Animator.SetBool(IsWalking, true);
            PlayInGameSound.PlayGiantFootstep();
        }

        public override void Update()
        {
            base.Update();
            MoveTo(GiantUnit.LocationToCheck);

            if (GiantUnit.AttackSource != Vector3.zero)
            {
                NextState = new GiantAttack(GiantUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            } else if (HasReachedDestination())
            {
                GiantUnit.LocationToCheck = Vector3.zero;
                NextState = new GiantIdle(GiantUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            }
        }

        public override void Exit()
        {
            base.Exit();
            Animator.SetBool(IsWalking, false);
            PlayInGameSound.StopGiantFootstep();
        }
    }
}
