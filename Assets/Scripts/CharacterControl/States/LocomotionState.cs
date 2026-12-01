using System.Linq;
using UnityEngine;
using State;

namespace CharacterControl.States
{
    public class LocomotionState : State<PlayerCharacterContext>
    {
        private Interaction _climbUpInteraction;
        private Interaction _jumpToHangInteraction;
        private Interaction _dodgeInteraction;
        
        private float groundedTime;
        
        public override void Enter()
        {
            groundedTime = Time.time;
            _climbUpInteraction ??= ClimbUpState.GetInteraction(context);
            _jumpToHangInteraction ??= JumpToHangState.GetInteraction(context);
            _dodgeInteraction ??= DodgeState.GetInteraction(context);
            
            
            context.interactions.Add(_climbUpInteraction);
            context.interactions.Add(_jumpToHangInteraction);
            context.interactions.Add(_dodgeInteraction);
                
                Debug.Log("Entered LocomotionState");
        }

        public override void Exit()
        {
            context.interactions.Remove(_climbUpInteraction);
            context.interactions.Remove(_jumpToHangInteraction);
            context.interactions.Remove(_dodgeInteraction);
            Debug.Log("Exiting LocomotionState");
        }

        public override void FixedUpdate()
        {
            //calculate desired movement
            Vector3 movement = 
                context.Stance.Forward * context.heading.y
                + context.Stance.Right * context.heading.x;

            movement *= context.properties.baseMoveSpeed * Time.fixedDeltaTime;

            //limit forward movement if moving towards a target
                //important - this prevents weird glitches on flying enemies as you pass over its position
                //makes you walk a tight circle underneath it instead.
            if (context.Target != null)
            {
                var delta = context.Target.position - context.controller.transform.position;
                delta.y = 0f;

                var newDelta = delta - movement;

                if (newDelta.sqrMagnitude < Mathf.Pow(context.properties.minLockDistance,2))
                {
                    var dir = newDelta.sqrMagnitude > 0.0001f ? newDelta.normalized : -context.Stance.Forward;
                    newDelta = dir * context.properties.minLockDistance;
                    movement = delta - newDelta;
                }
            }
            
            context.controller.Move(Vector3.down);  
            //move the character by movement
            context.controller.Move(movement);

            //rotate (but only if we are not in free mode or the movement magnitude is above a threshold)
            if ((context.Stance.LookDir != Vector3.down) || context.heading.magnitude > 0.01f)
            {

                //get the desired rotation
                Quaternion rotation =
                    (context.Stance.LookDir == Vector3.down)
                        ? Quaternion.LookRotation(movement.normalized, Vector3.up)
                        : Quaternion.LookRotation(context.Stance.LookDir);

                //lerp to that rotation
                context.controller.transform.rotation = Quaternion.Lerp(
                    context.controller.transform.rotation,
                    rotation,
                    Time.fixedDeltaTime * context.properties.rotationLerpRate);
            }


            var grounded = CharacterHelpers.Grounded(out _, out var gap, context);
  
            if (!grounded)
            {
                if (Time.time - groundedTime > context.properties.coyoteTime)
                {
                    if (gap > 1.5f)    // includes "no ground at all" (infinity)
                        context.actionFSM.Transition(context.jumpState);
                    else if (gap > context.controller.stepOffset * 2f)
                    {
                        context.dropState.flatMovement = movement / Time.fixedDeltaTime;
                        context.actionFSM.Transition(context.dropState);
                    }
                }
                return;
            }
            
            
            // get other input events
            if (context.inputHistory.TryConsume(InputCommand.Dodge))
            {
                if (context.interactions.TryGetBest(out var interaction))
                    interaction.perform?.Invoke();
            }
        }

    }
}