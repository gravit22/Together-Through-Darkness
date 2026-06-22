using States;
using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class EnemyAlerted : EnemyState
    {
        public EnemyAlerted(Units.Enemy unit, NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
            : base(unit, agent, animator, playInGameSound)
        {
            StateType = EnemyStateType.Alerted;
        }
        
        public override void Enter()
        {
            base.Enter();
            Animator.SetBool(IsWalking, true);
            PlayInGameSound.PlayEnemyFootstep();
        }

        public override void Update()
        {
            base.Update();
            MoveTo(EnemyUnit.LocationToCheck);
            
            if (HasReachedDestination())
            {
                EnemyUnit.LocationToCheck = Vector3.zero;
                NextState = new EnemyIdle(EnemyUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            } else if (EnemyUnit.CanSeeTarget(EnemyUnit.PlayerTransform.position))
            {
                EnemyUnit.LocationToCheck = Vector3.zero;
                NextState = new EnemyPursue(EnemyUnit, EnemyUnit.PlayerTransform, Agent, Animator,  PlayInGameSound);
                Event = EventType.Exit;
            } else if (EnemyUnit.CanSeeTarget(EnemyUnit.GiantTransform.position))
            {
                EnemyUnit.LocationToCheck = Vector3.zero;
                NextState = new EnemyPursue(EnemyUnit, EnemyUnit.GiantTransform, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            }
        }

        public override void Exit()
        {
            base.Exit();
            Animator.SetBool(IsWalking, false);
            PlayInGameSound.StopEnemyFootstep();
        }
    }
}
