using State;
using UnityEngine;

namespace CharacterControl.Stances
{
    public class TargetingStance : Stance
    {
        private Transform Target => context.Target;
        private CharacterController Controller => context.controller;
        private Vector3 Heading => context.heading;
        private CharacterProperties Props => context.properties;


        public override Vector3 Forward
        {
            get
            {
                
                
                Vector3 forward = Target != null?Target.position - Controller.transform.position : Controller.transform.forward;
                forward.y = 0;
                return forward.normalized;
            }
        }

        public override Vector3 Right => Vector3.Cross(Vector3.up, Forward);

        public override Vector3 LookDir => Forward;
        
        public override void Enter()
        {
            context.cameraCoordinator.SetLock(Target);
        }

        public override void Exit()
        {
        }
    }
}