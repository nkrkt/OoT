using State;
using UnityEngine;

namespace CharacterControl.States
{
    public class DropState : State<PlayerCharacterContext>
    {
        private float _timeElapsed = 0;
        public Vector3 flatMovement;
        
        
        public override void Enter()
        {
            Debug.Log("Entered DropState");
            _timeElapsed = 0;
        }

        public override void Exit()
        {
            
            Debug.Log("Exiting DropState");
            _timeElapsed = 0;
            flatMovement=Vector3.zero;
        }

        public override void FixedUpdate()
        {
            _timeElapsed+= Time.fixedDeltaTime;   
            
            var movement =
                flatMovement
                + Vector3.up * context.properties.dropSpeedCurve.Evaluate(_timeElapsed);

            context.controller.Move(movement * Time.fixedDeltaTime);
             
            //possibly add a landing state
            if (CharacterHelpers.Grounded(out var hitInfo, out var distance, context))
            {
                Debug.Log("JumpState - Grounded");
                context.actionFSM.Transition(context.locomotionState);
            }
        }
    }
}