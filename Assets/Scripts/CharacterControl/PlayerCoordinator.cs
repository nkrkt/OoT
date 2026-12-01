using System;
using CharacterControl.Stances;
using State;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

namespace CharacterControl
{
    [RequireComponent(typeof(TargetSelector))]
    public class PlayerCoordinator : MonoBehaviour
    {
        public CameraCoordinator CameraCoordinator => context.cameraCoordinator;
        private TargetSelector _targetSelector;
        private CharacterInputActions _input;
        private Camera _camera;

        private StateMachine<PlayerCharacterContext> _stancesFsm => context.stanceFSM;
        private StateMachine<PlayerCharacterContext> _actionFsm => context.actionFSM;
        
        
        [SerializeField] public PlayerCharacterContext context;
        
        [SerializeField] private InputDisplay _inputDisplay;
        
        // MonoBehaviour Messages-------------
        void OnEnable()
        {
            context.camera = Camera.main;
            context.controller = GetComponent<CharacterController>();
            context.cameraCoordinator = new();
            CameraCoordinator.context = context;
            _inputDisplay.context = context;
            
            _camera??=Camera.main;
            _targetSelector??= GetComponent<TargetSelector>();
            
            
            _input = new CharacterInputActions();
            _input.Enable();
            
            _input.Player.Move.performed += HandleMove;
            _input.Player.Move.canceled += HandleMove;
            
            _input.Player.Lock.performed += HandleLock;
            _input.Player.Lock.canceled += LockCanceled;

            _input.Player.Dodge.performed += HandleDodge;
            
            _targetSelector.SetContext(context);
            
            CameraCoordinator.OnEnable();

            context.stanceFSM = _stancesFsm;
            context.actionFSM = _actionFsm;
            
            _stancesFsm.context = context;
            TransitionStance(context.freeStance);


            _actionFsm.context = context;
            _actionFsm.Transition(context.locomotionState);

        }



        private void OnDisable()
        {
            _input.Disable();
            _input.Player.Move.performed -= HandleMove;
            _input.Player.Move.canceled -= HandleMove;
            _input.Player.Lock.performed -= HandleLock;
            _input.Player.Lock.canceled -= LockCanceled;
            
            _input.Player.Dodge.performed -= HandleDodge;
        }
        
        private void HandleDodge(InputAction.CallbackContext obj)
        {
            context.inputHistory.Record(InputCommand.Dodge);
        }
        
        private void OnDestroy()
        {
            _input.Dispose();
        }

        private void FixedUpdate()
        {
            _stancesFsm.FixedUpdate();
            _actionFsm.FixedUpdate();
        }

        //Input Event Handlers -----------------------------------
        private void HandleMove(InputAction.CallbackContext aContext)
        {
            var input = aContext.ReadValue<Vector2>();
            context.heading = input;
        }

        private void HandleLock(InputAction.CallbackContext aContext)
        {
           Debug.Log("Lock Performed");
           var priorTarget = _targetSelector.Target;
            var newTarget = _targetSelector.GetTarget();
            
            //if was target, and target cleared, free
            if (priorTarget != null && newTarget == null)
                TransitionStance(context.freeStance);
            else if(newTarget != null)
                TransitionStance(context.targetingStance);
            else
                TransitionStance(context.strafingStance);
        }

    

        private void LockCanceled(InputAction.CallbackContext obj)
        {
            //if in strafe mode,
            if (CameraCoordinator.IsStrafeCam)
                TransitionStance(context.freeStance);
        }
        
        private void TransitionStance(Stance stance)
        {
            _stancesFsm.Transition(stance);
        }

    }
}
