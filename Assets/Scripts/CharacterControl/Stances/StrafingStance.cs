using UnityEngine;

namespace CharacterControl.Stances
{
    public class StrafingStance :Stance
    {
        public override Vector3 Forward =>
            new Vector3(context.controller.transform.forward.x, 0, context.controller.transform.forward.z)
                .normalized;

        public override Vector3 Right 
            => new Vector3(context.controller.transform.right.x, 0, context.controller.transform.right.z).normalized;

        public override Vector3 LookDir => context.controller.transform.forward;
        
        public override void Enter()
        {
            context.cameraCoordinator.SetStrafe();
        }

        public override void Exit()
        { }
    }
}