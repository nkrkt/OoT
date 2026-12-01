using State;
using UnityEngine;

namespace CharacterControl.States
{
    public class JumpState : State<PlayerCharacterContext>
    {
        private float _timeElapsed = 0;
        private Vector3 _flatMovement;
        private Interaction _beginHangInteraction;
        public float speedMultiplier = 1f;
        
        public override void Enter()
        {
            _timeElapsed = 0;
            _flatMovement = CharacterHelpers.GetWorldHeading(context, false) * context.properties.baseMoveSpeed * speedMultiplier;
            _beginHangInteraction??= JumpToHangState.GetInteraction(context);
        }

        public override void Exit()
        {
            _timeElapsed = 0;
            speedMultiplier = 1f;
        }

        public override void FixedUpdate()
        {
             _timeElapsed+= Time.fixedDeltaTime;   
             var movement =
                 _flatMovement
                 + Vector3.up * context.properties.jumpSpeedCurve.Evaluate(_timeElapsed);
             
             context.controller.Move(movement * Time.fixedDeltaTime);

             if (_beginHangInteraction?.canPerform()??false)
             {
                 _beginHangInteraction.perform();
                 return;
             }
             
             //possibly add a landing state
             if (CharacterHelpers.Grounded(out var hitInfo, out var distance, context))
             {
                 Debug.Log("JumpState - Grounded");
                 context.actionFSM.Transition(context.locomotionState);
             }
        }
    }
}