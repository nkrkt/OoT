using UnityEngine;

namespace CharacterControl
{
    [CreateAssetMenu(fileName = "CharacterProperties", menuName = "Character/Properties")]
    public class CharacterProperties : ScriptableObject
    {
        
        public float baseMoveSpeed = 10f;
        
        //how close can the character get to a locked target.
        public float minLockDistance = 2f;

        public float rotationLerpRate = 10f;

        
        
        [Header("Jump")] 
        public AnimationCurve jumpSpeedCurve;
        public AnimationCurve dropSpeedCurve;
        
        public float maxStepDown = 0.3f;
        public float coyoteTime = 0.3f;
        
        [Header("Dodge")]
        public AnimationCurve dodgeSpeedCurve;
        public float dodgeTime;
        public float dodgeSpeed = 8;
    }
}