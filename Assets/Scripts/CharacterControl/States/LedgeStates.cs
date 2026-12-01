using State;
using UnityEngine;

namespace CharacterControl.States
{
    public class ClimbUpState : State<PlayerCharacterContext>
    {

     
        
        public static Interaction GetInteraction(PlayerCharacterContext context)
        {
            Vector3 hangPoint = Vector3.zero;
            Vector3 topPoint = Vector3.zero;
            Vector3 forward = Vector3.zero;
            
            return new()
            {
                description = "Climb Up",
                canPerform = () =>
                {
                    //if hitting a wall in front of us
                    Vector3 direction = CharacterHelpers.GetWorldHeading(context, true);
                    if (CharacterHelpers.RaycastForward( context, direction,
                            out var forwardHit))
                    {
                        //reject if a wall isn't near-vertical
                        if (Mathf.Abs(forwardHit.normal.y) > 0.1f)
                            return false;
                        
                        direction = new Vector3(forwardHit.normal.x, 0, forwardHit.normal.z).normalized * -1;

                        //and the wall isn't too tall   
                        if (CharacterHelpers.RaycastTop(forwardHit, direction, out var topHit, CharacterHelpers.MaxClimbHeight))
                        {
                            //TODO: this lets you climb onto stairs which is not desired...
                            //maybe a capsule cast would catch the stairs? or (yikes) multiple samples?)
                            float wallHeight = topHit.point.y - forwardHit.point.y;

                            //and the top is not too steep
                            bool canClimb = Vector3.Angle(topHit.normal, Vector3.up) <= CharacterHelpers.MaxClimbableSurfaceAngle;
                            
                            //and the wall is of the right height
                            canClimb &= 
                                wallHeight<=CharacterHelpers.MaxClimbHeight
                                && wallHeight >context.controller.stepOffset;


                            if (canClimb)
                            {
                                hangPoint = new Vector3(forwardHit.point.x, topHit.point.y, forwardHit.point.z);
                                topPoint = topHit.point;
                                forward = direction;
                            }
                            
                            return canClimb;
                        }
                    }

                    return false;
                },
                perform = () => { context.actionFSM.Transition(
                    new ClimbUpState()
                {
                    gripPoint = hangPoint,
                    topPoint =  topPoint,
                    forward = forward,
                    samplesSet = true
                }); 
                }
            };
        }


        public Vector3 gripPoint;
        public Vector3 topPoint;
        public Vector3 forward;
        public bool samplesSet = false;
        private bool _hanging = false;

        
        public override void Enter()
        {
            Debug.Log("Entered ClimbUpState");

            context.controller.enabled = false;
            _hanging = false;

            if (samplesSet)
            {
                context.controller.transform.forward = forward;
                return;
            }
            
            Vector3 direction = CharacterHelpers.GetWorldHeading(context, true);
            
            //get wall
            CharacterHelpers.RaycastForward( context, direction,
                out var forwardHit);

            direction = new Vector3(forwardHit.normal.x, 0, forwardHit.normal.z).normalized * -1;
            context.controller.transform.forward = direction;
            
            //get height 
            CharacterHelpers.RaycastTop(forwardHit, direction, out var topHit, CharacterHelpers.MaxClimbHeight);
            
            context.controller.transform.forward = direction;
            gripPoint = new Vector3(forwardHit.point.x, topHit.point.y, forwardHit.point.z);
            topPoint = topHit.point;
            forward = direction;

            
        }


        public override void Exit()
        {
            Debug.Log("Exiting ClimbUpState");
            context.controller.enabled = true;
        }

        public override void FixedUpdate()
        {
            context.controller.transform.forward = Vector3.Slerp(context.controller.transform.forward, forward,
                Time.fixedDeltaTime * 40f);
            if (!_hanging)
            {
                context.controller.transform.position = Vector3.MoveTowards(
                    context.controller.transform.position,
                    gripPoint,
                    Time.fixedDeltaTime * 10f);
            }

            if (Vector3.Distance(context.controller.transform.position, gripPoint) < 0.01f)
            {
                _hanging = true;
            }

            if (_hanging)
            {
                context.controller.transform.position = Vector3.MoveTowards(
                    context.controller.transform.position,
                    topPoint,
                    Time.fixedDeltaTime * 10f);
                
                if (Vector3.Distance(context.controller.transform.position, topPoint) < 0.01f)
                {
                    context.actionFSM.Transition(context.locomotionState);
                }
            }
        }
    }

    public class HangState : State<PlayerCharacterContext>
    {
        public Vector3 gripPoint, topPoint, forward, hangPosition;

        private Interaction _climbUpInteraction, _dropInteraction, _jumpOffInteraction;

        public override void Enter()
        {
            Debug.Log("Entered HangState");
            _climbUpInteraction ??= new Interaction()
            {
                description = "Climb Up",
                canPerform = ()=> 
                    context.heading.magnitude>0.1f 
                    && Vector3.Dot(CharacterHelpers.GetWorldHeading(context).normalized,forward.normalized)>0,
                
                perform = () => context.actionFSM.Transition(new ClimbUpState()
                {
                    gripPoint = gripPoint,
                    topPoint = topPoint,
                    forward = forward,
                    samplesSet = true
                })
            };
            
            _jumpOffInteraction ??= new Interaction()
            {
                description = "Jump Off",
                canPerform = ()=>
                    context.heading.magnitude>0.1f 
                    && Vector3.Dot(CharacterHelpers.GetWorldHeading(context).normalized,forward.normalized)<0,
                perform = () => context.actionFSM.Transition(new JumpState())
            };
            
            _dropInteraction ??= new Interaction()
            {
                description = "Drop Down",
                canPerform = ()=>context.heading.magnitude<=0.1f, 
                perform = () => context.actionFSM.Transition(new DropState()
                {
                    flatMovement = forward
                })
            };
            
            context.interactions.Add(_climbUpInteraction);
            context.interactions.Add(_jumpOffInteraction);
            context.interactions.Add(_dropInteraction);
            

        }

        public override void Exit()
        {
             context.interactions.Remove(_climbUpInteraction);
             context.interactions.Remove(_jumpOffInteraction);
             context.interactions.Remove(_dropInteraction);
        }

        public override void FixedUpdate()
        {
            context.controller.transform.forward = Vector3.Slerp(context.controller.transform.forward, forward,
                Time.fixedDeltaTime * 40f);

            //Handle interactions
                //if one exists and the user presses the dodge button, perform the action
            if (context.interactions.TryGetBest(out var interaction) && context.inputHistory.TryConsume(InputCommand.Dodge))
            {
                interaction.perform?.Invoke();
            }
        }
    }

    public class JumpToHangState : State<PlayerCharacterContext>
    {
        
        public Vector3 gripPoint, topPoint, forward, hangPosition;

        
        public static Interaction GetInteraction(PlayerCharacterContext context)
        {
            Vector3 hangPoint = Vector3.zero;
            Vector3 topPoint = Vector3.zero;
            Vector3 forward = Vector3.zero;
            
            return new()
            {
                description = "Climb Up",
                canPerform = () =>
                {
                    //if hitting a wall in front of us
                    Vector3 direction = CharacterHelpers.GetWorldHeading(context, true);
                    if (CharacterHelpers.RaycastForward( context, direction,
                            out var forwardHit))
                    {
                        //reject if a wall isn't near-vertical
                        if (Mathf.Abs(forwardHit.normal.y) > 0.1f)
                            return false;
                        
                        direction = new Vector3(forwardHit.normal.x, 0, forwardHit.normal.z).normalized * -1;

                        //and the wall isn't too tall   
                        if (CharacterHelpers.RaycastTop(forwardHit, direction, out var topHit, CharacterHelpers.MaxJumpToLedgeHeight))
                        {
                            //and the top is not too steep
                            bool canClimb = Vector3.Angle(topHit.normal, Vector3.up) <= CharacterHelpers.MaxClimbableSurfaceAngle;

                            float wallHeight = topHit.point.y - forwardHit.point.y;
                            
                            //and the wall is of the right height
                            canClimb &= wallHeight<=CharacterHelpers.MaxJumpToLedgeHeight && wallHeight >context.controller.stepOffset;
                            
                            //only allow hang if we are sort of below the ledge
                            canClimb &= context.controller.transform.position.y + context.controller.height -context.controller.radius < topHit.point.y;
                            
                            if (canClimb)
                            {
                                hangPoint = new Vector3(forwardHit.point.x, topHit.point.y, forwardHit.point.z);
                                topPoint = topHit.point;
                                forward = direction;
                            }
                            
                            return canClimb;
                        }
                    }

                    return false;
                },
                perform = () => { context.actionFSM.Transition(
                    new JumpToHangState()
                {
                    gripPoint = hangPoint,
                    topPoint =  topPoint,
                    forward = forward, }); 
                }
            };
        }

        public override void Enter()
        {
            Debug.Log("Entered JumpToHangState");
            context.controller.enabled = false;
            hangPosition = gripPoint - forward * context.controller.radius + Vector3.down * context.controller.height;
        }

        public override void Exit()
        {
            context.controller.enabled = true;
        }
        
        public override void FixedUpdate()
        {
            context.controller.transform.position = Vector3.MoveTowards(
                context.controller.transform.position,
                hangPosition,
                Time.fixedDeltaTime * 10f);

            context.controller.transform.forward = Vector3.Slerp(context.controller.transform.forward, forward,
                Time.fixedDeltaTime * 40f);
            
            if (Vector3.Distance(context.controller.transform.position, hangPosition) < 0.01f)
            {
                context.actionFSM.Transition(new HangState()
                {
                    gripPoint = gripPoint,
                    topPoint = topPoint,
                    forward = forward,
                    
                });
            }
        }
    }
}