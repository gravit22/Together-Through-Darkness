using System;
using Player;
using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class EnemyState
    {
        protected static readonly int IsWalking = Animator.StringToHash("isWalking");
        protected static readonly int DieTrigger = Animator.StringToHash("dieTrigger");
        protected static readonly int IsIdle = Animator.StringToHash("isIdle");
        protected static readonly int IsRunning = Animator.StringToHash("isRunning");
        protected static readonly int AttackTrigger = Animator.StringToHash("attackTrigger");
        
        public enum EnemyStateType
        {
            Idle,
            Patrol,
            Pursue,
            Reposition,
            Attack,
            Alerted,
        }

        public enum EventType
        {
            Enter,
            Update,
            Exit,
        }

        public EnemyStateType StateType;
        protected EventType Event = EventType.Enter;
        protected EnemyState NextState;
        protected Units.Enemy EnemyUnit;
        
        protected NavMeshAgent Agent;
        protected Animator Animator;
        protected PlayInGameSound PlayInGameSound;

        public EnemyState(Units.Enemy unit, NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        {
            EnemyUnit = unit;
            
            Agent = agent;
            Animator = animator;
            PlayInGameSound = playInGameSound;

            Agent.speed = EnemyUnit.movementSpeed;
            Agent.angularSpeed = EnemyUnit.rotationSpeed;
            Agent.isStopped = false;
        }

        public virtual void Enter()
        {
            Event = EventType.Update;
        }

        public virtual void Update()
        {
            Event = EventType.Update;
        }

        public virtual void Exit()
        {
            Event = EventType.Exit;
        }

        public EnemyState Process()
        {
            switch (Event)
            {
                case EventType.Enter:
                    Enter();
                    break;
                case EventType.Update:
                    Update();
                    break;
                case EventType.Exit:
                    Exit();
                    return NextState;
            }

            return this;
        }

        protected void MoveTo(Vector3 target)
        {
            target.y = 0;
            Agent.SetDestination(target);
        }

        protected void Stop()
        {
            Agent.ResetPath();
            Agent.velocity = Vector3.zero;
        }

        protected bool HasReachedDestination()
        {
            if (!Agent.hasPath)
            {
                return false;
            }

            if (Agent.remainingDistance <= Agent.stoppingDistance)
            {
                return true;
            }
            
            return Agent.remainingDistance <= Agent.stoppingDistance;
        }
    }
}
