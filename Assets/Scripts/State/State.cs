using System;

namespace State
{
    public abstract class State<T>
    {
        public T context;

        public virtual void Enter()
        {
            
        }

        public virtual void FixedUpdate()
        {
            
        }
        
        public virtual void Exit()
        {
        }

    }
}