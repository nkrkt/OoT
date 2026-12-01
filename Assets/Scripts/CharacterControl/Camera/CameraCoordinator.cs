using Unity.Cinemachine;
using UnityEngine;

namespace CharacterControl
{
    public class CameraCoordinator
    {
         private CinemachineVirtualCameraBase FreeCamera => context.freeCamera;
         private CinemachineVirtualCameraBase LockCamera => context.lockCamera;
         private CinemachineVirtualCameraBase StrafeCamera => context.strafeCamera;


         private CinemachineVirtualCameraBase _currentCamera;
         
         private CinemachineTargetGroup TargetGroup => context.targetGroup;
         
         private CinemachineOrbitalFollow _orbitalFollow;
         
        private CinemachineTargetGroup.Target _cinemachineTarget;

        public PlayerCharacterContext context;
        
    
        private CinemachineVirtualCameraBase[] _virtualCameras;


        public bool IsFreeCam => FreeCamera.Priority == 1;
        public bool IsLockCam => LockCamera.Priority == 1;
        public bool IsStrafeCam => StrafeCamera.Priority == 1;
        public void OnEnable()
        {
            _virtualCameras = new[] { FreeCamera, LockCamera, StrafeCamera };
            _orbitalFollow ??= FreeCamera?.GetComponent<CinemachineOrbitalFollow>();
            SetCamera(FreeCamera);
        }



        private void SetCamera(CinemachineVirtualCameraBase aCamera)
        {
            Debug.Log($"Set Camera {aCamera.gameObject.name}");
            foreach (var virtualCamera in _virtualCameras)
            {
                virtualCamera.Priority = aCamera == virtualCamera ? 1 : 0;
            }
            _currentCamera = aCamera;
        }

        public void SetStrafe()
        {
            Debug.Log("Set Strafe");
            if (_cinemachineTarget != null)
            {
                TargetGroup.Targets.Remove(_cinemachineTarget);
                _cinemachineTarget = null;
            }
            
            SetCamera(StrafeCamera);
        }

        public void SetLock(Transform target)
        {
            Debug.Log($"Set Lock {target.gameObject.name}");

            if (_cinemachineTarget != null)
                TargetGroup.Targets.Remove(_cinemachineTarget);
        
            if (target != null)
            {
                _cinemachineTarget = new CinemachineTargetGroup.Target
                {
                    Object = target,
                    Radius = 1f,
                    Weight = 1f,
                };
                TargetGroup.Targets.Add(_cinemachineTarget);
            }
            
            LockCamera.ForceCameraPosition(
                _currentCamera.State.RawPosition,
                _currentCamera.State.RawOrientation);
            
            SetCamera(LockCamera);
        }

        public void SetFree()
        {
            Debug.Log("Set Free");

          
            SetCamera(FreeCamera);
        }
    
    }
}
