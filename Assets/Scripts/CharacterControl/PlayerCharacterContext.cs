using System;
using CharacterControl.Stances;
using CharacterControl.States;
using State;
using Unity.Cinemachine;
using UnityEngine;

namespace CharacterControl
{
    [System.Serializable]
    public class PlayerCharacterContext
    {
        
        [Header("Movement")]
        public CharacterController controller;
        public CharacterProperties properties;
        
        [Header("Camera")]
        public Camera camera;
        public CinemachineVirtualCameraBase freeCamera;
        public CinemachineVirtualCameraBase strafeCamera;
        public CinemachineVirtualCameraBase lockCamera;
        public CinemachineTargetGroup targetGroup;

        public CameraCoordinator cameraCoordinator;

        public Stance Stance =>stanceFSM.CurrentState as Stance;
        
        //STANCES
        public StateMachine<PlayerCharacterContext> stanceFSM = new();

        public readonly FreeStance freeStance = new();
        public readonly TargetingStance targetingStance = new();
        public readonly StrafingStance strafingStance = new(); 
        
        
        //ACTION STATES
        public State<PlayerCharacterContext> Action => actionFSM.CurrentState;
        public StateMachine<PlayerCharacterContext> actionFSM = new();
        public readonly LocomotionState locomotionState = new();
        public readonly DodgeState dodgeState = new();
        public readonly JumpState jumpState = new();
        public readonly DropState dropState = new();
        
        //INPUT
        public readonly InputHistory inputHistory = new();
        public readonly InteractionSet interactions = new();

        public Vector2 heading;
        
        public Transform Target
        {
            get => target;
            set
            {
                target = value;
                OnTargetChanged?.Invoke(target);
            }
        }
        [SerializeField] private Transform target;

        public event Action<Transform> OnTargetChanged;
    }
}