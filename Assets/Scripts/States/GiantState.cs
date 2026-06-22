using UnityEngine;
using UnityEngine.AI;

namespace States
{
    public class GiantState
    {
        protected static readonly int IsWalking = Animator.StringToHash("isWalking");
        protected static readonly int DieTrigger = Animator.StringToHash("dieTrigger");
        protected static readonly int IsIdle = Animator.StringToHash("isIdle");
        protected static readonly int AttackTrigger = Animator.StringToHash("attackTrigger");
        
        public enum GiantStateType
        {
            Idle,
            Alerted,
            Attack,
            Pursue,
        }

        public enum EventType
        {
            Enter,
            Update,
            Exit,
        }

        public GiantStateType StateType;
        protected EventType Event = EventType.Enter;
        protected GiantState NextState;
        protected Units.Giant GiantUnit;
        
        protected NavMeshAgent Agent;
        protected Animator Animator;
        protected PlayInGameSound PlayInGameSound;

        public GiantState(Units.Giant unit, NavMeshAgent agent, Animator animator, PlayInGameSound playInGameSound)
        {
            GiantUnit = unit;
            
            Agent = agent;
            Animator = animator;
            PlayInGameSound = playInGameSound;

            Agent.speed = GiantUnit.movementSpeed;
            Agent.angularSpeed = GiantUnit.rotationSpeed;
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

        public GiantState Process()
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
