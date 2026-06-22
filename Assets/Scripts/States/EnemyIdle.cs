using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class EnemyIdle : EnemyState
    {
        public EnemyIdle(Units.Enemy unit, NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit, agent, animator, playInGameSound)
        {
            StateType = EnemyStateType.Idle;
            EnemyUnit.LocationToCheck = Vector3.zero;
        }
        
        public override void Enter()
        {
            base.Enter();
            Animator.SetBool(IsIdle, true);
        }

        public override void Update()
        {
            base.Update();
            if (EnemyUnit.CanSeeTarget(EnemyUnit.PlayerTransform.position))
            {
                NextState = new EnemyPursue(EnemyUnit, EnemyUnit.PlayerTransform, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            } else if (EnemyUnit.CanSeeTarget(EnemyUnit.GiantTransform.position))
            {
                NextState = new EnemyPursue(EnemyUnit, EnemyUnit.GiantTransform, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            } else if (EnemyUnit.LocationToCheck != Vector3.zero)
            {
                NextState = new EnemyAlerted(EnemyUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
                // if there is more than one waypoint then start patroling them
            } else if (EnemyUnit.PatrolPoints.Count > 1)
            {
                NextState = new EnemyPatrol(EnemyUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
                // if there is only one waypoint for particalar enemy then just make sure be there when idle and rotate according to waypoint orientation
            } else if (EnemyUnit.PatrolPoints.Count == 1 && EnemyUnit.DistanceToTarget(EnemyUnit.PatrolPoints[0].transform.position) > 2)
            {
                EnemyUnit.LocationToCheck = EnemyUnit.PatrolPoints[0].transform.position;
                NextState = new EnemyAlerted(EnemyUnit, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            } else if (EnemyUnit.PatrolPoints.Count == 1)
            {
                EnemyUnit.ReplicateTargetRotation(EnemyUnit.PatrolPoints[0].transform.rotation);
            }
        }

        public override void Exit()
        {
            base.Exit();
            Animator.SetBool(IsIdle, false);
        }
    }
}
