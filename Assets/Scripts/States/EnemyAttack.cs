using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class EnemyAttack : EnemyState
    {
        private Transform _attackTarget;
        public EnemyAttack(Units.Enemy unit, Transform attackTarget,  NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        : base(unit, agent, animator, playInGameSound)
        {
            StateType = EnemyStateType.Attack;
            _attackTarget = attackTarget;
            Agent.speed = 0;
            Agent.isStopped = true;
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
            if (!_attackTarget)
            {
                return;
            }
            
            EnemyUnit.RotateToTarget(_attackTarget.position);
            if (!EnemyUnit.CanAttackTarget(_attackTarget.position))
            {
                NextState = new EnemyPursue(EnemyUnit, _attackTarget, Agent, Animator, PlayInGameSound);
                Event = EventType.Exit;
            }
        }

        public override void Exit()
        {
            base.Exit();
            Animator.ResetTrigger(AttackTrigger);
        }
    }
}
