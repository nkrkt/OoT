using UnityEngine;

namespace CharacterControl.Stances
{
    public class FreeStance : Stance
    {

        public override Vector3 Forward =>
            new Vector3(context.camera.transform.forward.x, 0, context.camera.transform.forward.z)
                .normalized;

        public override Vector3 Right =>
            new Vector3(context.camera.transform.right.x, 0, context.camera.transform.right.z).normalized;

        public override Vector3 LookDir => Vector3.down;

        public override void Enter()
        {
            
            context.cameraCoordinator.SetFree();
        }

        public override void Exit()
        {
        }
    }
}