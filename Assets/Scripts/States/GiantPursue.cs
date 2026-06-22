using UnityEngine;

namespace States
{
    public class GiantPursue : GiantState
    {
        public GiantPursue(Units.Giant unit, UnityEngine.AI.NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
            : base(unit, agent, animator, playInGameSound)
        {
            StateType = GiantStateType.Pursue;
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
            MoveTo(GiantUnit.GetGateIfClose().transform.position);

            if (GiantUnit.DistanceToTarget(GiantUnit.GetGateIfClose().transform.position) < 2)
            {
                GiantUnit.AttackSource = GiantUnit.GetGateIfClose().transform.position;
                NextState = new GiantAttack(GiantUnit, Agent, Animator, PlayInGameSound);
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
