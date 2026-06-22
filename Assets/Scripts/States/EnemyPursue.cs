using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class EnemyPursue : EnemyState
    {
        public EnemyPursue(Units.Enemy unit, Transform pursueTarget,  NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit, agent, animator, playInGameSound)
        {
            StateType = EnemyStateType.Pursue;
            EnemyUnit.PursueTarget = pursueTarget;

            Agent.speed += 2;
            Agent.angularSpeed *= 2;
        }
        
        public override void Enter()
        {
            base.Enter();
            Animator.SetBool(IsRunning, true);
            PlayInGameSound.PlayEnemyFootstep();
        }

        public override void Update()
        {
            base.Update();
            MoveTo(EnemyUnit.PursueTarget.position);
            if (EnemyUnit.CanAttackTarget(EnemyUnit.PursueTarget.position))
            {
                NextState = new EnemyAttack(EnemyUnit, EnemyUnit.PursueTarget, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
                // durring pursuing enemy can switch to closest target available to pursue
            } else if (EnemyUnit.DistanceToTarget(EnemyUnit.GiantTransform.position) < 
                       EnemyUnit.DistanceToTarget(EnemyUnit.PursueTarget.position))
            {
                EnemyUnit.PursueTarget = EnemyUnit.GiantTransform;
            } else if (EnemyUnit.DistanceToTarget(EnemyUnit.PlayerTransform.position) <
                       EnemyUnit.DistanceToTarget(EnemyUnit.PursueTarget.position))
            {
                EnemyUnit.PursueTarget = EnemyUnit.PlayerTransform;
            }
        }

        public override void Exit()
        {
            base.Exit();
            Animator.SetBool(IsRunning, false);
            PlayInGameSound.StopEnemyFootstep();
        }
    }
}
