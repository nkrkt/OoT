using CharacterControl.Stances;
using State;
using UnityEngine;

namespace CharacterControl.States
{
    public class DodgeState :State<PlayerCharacterContext>
    {

        public static Interaction GetInteraction(PlayerCharacterContext context)
        {
            return new()
            {
                description = "Dodge",
                canPerform = () => true,
                perform = () => context.actionFSM.Transition(new DodgeState()),
                priority = -1,
            };
        }
        
        private float timeElapsed = 0;
        Vector2 heading;
        private Vector3 worldHeading;
        private Stance _stanceOnEntry;
        public override void Enter()
        {
            timeElapsed = 0;    
            Debug.Log("Dodge");
            context.controller.GetComponentInChildren<Renderer>().material.color = Color.blue;
            
            heading = context.heading.normalized;
            if (context.heading.magnitude < 0.001f)
            {
                heading = Vector2.up;
            }

            worldHeading = 
                context.Stance.Forward * heading.y
                + context.Stance.Right * heading.x;
            
            worldHeading = CharacterHelpers.GetWorldHeading(context);

            if (context.heading.magnitude<0.001f)
            {
                worldHeading = context.controller.transform.forward;
            }
            
            _stanceOnEntry = context.Stance;
            
        }

        public override void Exit()
        {
            Debug.Log("Exiting Dodge");
            context.controller.GetComponentInChildren<Renderer>().material.color = Color.gray;

        }

        public override void FixedUpdate()
        {
            timeElapsed += Time.fixedDeltaTime;
            float t = timeElapsed / context.properties.dodgeTime;
            float speed = context.properties.dodgeSpeedCurve.Evaluate(t);

            
            if (_stanceOnEntry.LookDir != Vector3.down)
            {
                worldHeading =  
                    _stanceOnEntry.Forward * heading.y
                    + _stanceOnEntry.Right * heading.x;
            }
            
            //calculate desired movement
            Vector3 movement = worldHeading * (speed * context.properties.dodgeSpeed * Time.fixedDeltaTime);
            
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
            
            //move the character by movement
            //theory is the character is getting snagged on stairs because it's fast?
            
            var iterations = 4;
            for(int i = 0; i< iterations; i++ )
                context.controller.Move(movement * (1f/iterations));
            
            
            //rotate (but only if we are not in free mode or the movement magnitude is above a threshold)
            if ((_stanceOnEntry.LookDir != Vector3.down) || movement.magnitude > 0.01f)
            {

                //get the desired rotation
                Quaternion rotation =
                    (_stanceOnEntry.LookDir == Vector3.down)
                        ? Quaternion.LookRotation(movement.normalized, Vector3.up)
                        : Quaternion.LookRotation(_stanceOnEntry.LookDir);

                //lerp to that rotation
                context.controller.transform.rotation = Quaternion.Lerp(
                    context.controller.transform.rotation,
                    rotation,
                    Time.fixedDeltaTime * context.properties.rotationLerpRate);
            }

            //rolling
            if (Vector3.Dot(context.controller.transform.forward, movement.normalized) > 0.4f)
            {
                context.controller.Move(Vector3.down);

                //check if not grounded... hop or drop
                if (!CharacterHelpers.Grounded(out _, out var gap, context) && gap>0.5f)
                {
                    if (t< 0.3f)
                    {
                        context.jumpState.speedMultiplier = 1f;
                        context.actionFSM.Transition(context.jumpState);
                    }
                    if ( t < 0.8f)
                    {
                        context.jumpState.speedMultiplier = 1.25f;
                        context.actionFSM.Transition(context.jumpState);
                    }
                    else
                    {
                        context.dropState.flatMovement = worldHeading * context.properties.baseMoveSpeed;
                        context.actionFSM.Transition(context.dropState);
                    }

                    return;
                }
            }
            
            if (t >= 1)
            {
                context.actionFSM.Transition(context.locomotionState);
            }
            
          
            
        }
    }
}