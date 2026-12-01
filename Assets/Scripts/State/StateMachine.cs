namespace State
{
    public class StateMachine<T>
    {
        public T context;

        public State<T> CurrentState { get; private set; }
        
        public void Transition(State<T> state)
        {
            CurrentState?.Exit();
            CurrentState = state;
            state.context = context;
            CurrentState.Enter();
        }

        public void FixedUpdate()
        {
            CurrentState?.FixedUpdate();
        }
    }
}