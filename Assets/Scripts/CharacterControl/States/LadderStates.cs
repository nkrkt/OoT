using System.Linq;
using Ladders;
using State;
using Unity.Cinemachine;
using UnityEngine;

namespace CharacterControl.States
{
    public class MountLadderState : State<PlayerCharacterContext>
    {
        public Ladder ladder;
        public bool isBottom;

        private Vector3 _entryPoint;
        private Vector3 _mountedPoint;
        private Vector3 _velocity;

        private bool _entered;
        public override void Enter()
        {
            context.controller.enabled = false;
            _entryPoint = isBottom ? ladder.bottomEntry.position : ladder.topEntry.position;
            _mountedPoint = isBottom? ladder.bottomMounted.position : ladder.topMounted.position;
            
            
            Debug.Log($"Entering Mount Ladder State - is bottom? {isBottom}, entry: {_entryPoint}, mounted: {_mountedPoint}");
        }

        public override void Exit()
        {
            Debug.Log("Exiting Mount Ladder State");

        }

        public override void FixedUpdate()
        {
            //lerp to correct position to start
            //then lerp to mounted position

            context.controller.transform.rotation = Quaternion.RotateTowards(context.controller.transform.rotation,ladder.transform.rotation,360f*3f  * Time.fixedDeltaTime);
            
            if (!_entered)
            {
                context.controller.transform.position =
                    Vector3.SmoothDamp(
                        context.controller.transform.position,
                        _entryPoint,
                        ref _velocity,
                        0.05f,
                        10f);
                if (Vector3.Distance(context.controller.transform.position, _entryPoint) < 0.01f)
                {
                    Debug.Log("Begin Mounting");
                    _entered = true;
                    context.controller.transform.position = _entryPoint;
                }
            }
            else
            {
                context.controller.transform.position =
                    Vector3.SmoothDamp(
                        context.controller.transform.position,
                        _mountedPoint,
                        ref _velocity,
                        0.05f,
                        10f);
                
                if (Vector3.Distance(context.controller.transform.position, _mountedPoint) < 0.01f)
                {
                    context.controller.transform.position = _mountedPoint;
                    context.controller.transform.rotation = ladder.transform.rotation;
                    
                    context.actionFSM.Transition(
                        new TraverseLadderState()
                        { 
                            ladder = this.ladder
                        });
                }
            }
        }
    }

    public class TraverseLadderState : State<PlayerCharacterContext>
    {
        public Ladder ladder;

        public override void Enter()
        {
         
            Debug.Log("Entered Traverse Ladder State");

        }

        public override void Exit()
        {
           
        }

        public override void FixedUpdate()
        {
            float v = context.heading.y;
            Vector3 target = v==0?context.controller.transform.position : (v>0?ladder.topMounted.position:ladder.bottomMounted.position);

            context.controller.transform.position = Vector3.MoveTowards(
                context.controller.transform.position,
                target,
                context.properties.baseMoveSpeed * Time.fixedDeltaTime);
            

            if (Vector3.Distance(ladder.topMounted.position, context.controller.transform.position) < 0.01f && v > 0)
            {
                context.actionFSM.Transition(new ExitLadderState()
                {
                    isBottom = false,
                    ladder = this.ladder
                });   
            }
            else if (Vector3.Distance(ladder.bottomMounted.position, context.controller.transform.position) < 0.01f &&  v < 0)
            {
                context.actionFSM.Transition(new ExitLadderState()
                {
                    isBottom = true,
                    ladder = this.ladder
                });   
            }
            
            
            
            
        }
    }

    public class ExitLadderState : State<PlayerCharacterContext>
    {
        public Ladder ladder;
        public bool isBottom;

        private Vector3 _entryPoint;
        private Vector3 _mountedPoint;
        private Vector3 _velocity;

        private bool _exited;
        public override void Enter()
        {
            context.controller.enabled = false;
            _entryPoint = isBottom ? ladder.bottomEntry.position : ladder.topEntry.position;
            _mountedPoint = isBottom? ladder.bottomMounted.position : ladder.topMounted.position;
            Debug.Log("exiting Ladder State");
        }

        public override void Exit()
        {
            context.controller.enabled = true;
        }

        public override void FixedUpdate()
        {
           
            context.controller.transform.position =
                Vector3.SmoothDamp(
                    context.controller.transform.position,
                    _entryPoint,
                    ref _velocity,
                    0.05f,
                    10f);
            
            if (Vector3.Distance(context.controller.transform.position, _entryPoint) < 0.01f)
            {
                context.controller.transform.position = _entryPoint;
                context.actionFSM.Transition(context.locomotionState);
            }
        }
    }
}