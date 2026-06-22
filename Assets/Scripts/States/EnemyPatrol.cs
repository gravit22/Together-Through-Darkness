using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class EnemyPatrol : EnemyState
    {
        private int _currentPatrolPointIndex;
        public EnemyPatrol(Units.Enemy unit, NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit, agent, animator, playInGameSound)
        {
            StateType = EnemyStateType.Patrol;
            EnemyUnit.LocationToCheck = Vector3.zero;
        }
        
        public override void Enter()
        {
            base.Enter();
            _currentPatrolPointIndex = CalcClosestDistancePoint();
            Animator.SetBool(IsWalking, true);
            PlayInGameSound.PlayEnemyFootstep();
        }

        public override void Update()
        {
            base.Update();
            if (Agent.remainingDistance < 1)
            {
                // cycle throguh all intexes in a loop
                if (_currentPatrolPointIndex >= EnemyUnit.PatrolPoints.Count - 1)
                {
                    _currentPatrolPointIndex = 0;
                }
                else
                {
                    _currentPatrolPointIndex++;
                }
                
                MoveTo(EnemyUnit.PatrolPoints[_currentPatrolPointIndex].transform.position);
            }

            if (EnemyUnit.PlayerTransform == null)
            {
                return;
            }
            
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
            }
        }

        public override void Exit()
        {
            base.Exit();
            Animator.SetBool(IsWalking, false);
            PlayInGameSound.StopEnemyFootstep();
        }
        
        private int CalcClosestDistancePoint()
        {
            var closestWaypointIndex = -1;
            float shortestDistance = Mathf.Infinity;
            for (int i = 0; i < EnemyUnit.PatrolPoints.Count; i++)
            {
                var checkpoint = EnemyUnit.PatrolPoints[i];
                var distance = EnemyUnit.DistanceToTarget(checkpoint.transform.position);
                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    // -1 because next Evnet is UIpdate which adds one and then launches path
                    _currentPatrolPointIndex = i - 1;
                }
            }
        
            return closestWaypointIndex;
        }
    }
}
