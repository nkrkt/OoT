using UnityEngine;

namespace CharacterControl
{
    public class Navi : MonoBehaviour
    {
        public TargetSelector targetSelector;
        public Transform player;

        private Transform _target;

        private Vector3 A;

        private float t = 1f;
        [SerializeField] private float translateSpeed = 0.2f;
        
        public AnimationCurve MoveCurve;
        public AnimationCurve HeightCurve;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void OnEnable()
        {
            A = player.position;
            _target = player;
            
            targetSelector.OnTargetChanged += HandleTargetChange;
        }

        void OnDisable()
        {
            targetSelector.OnTargetChanged -= HandleTargetChange;
        }

        private void HandleTargetChange(Transform obj)
        {
            if (obj == null && _target == player)
                return;
            
            if (obj == _target)
                return;
                
            A= transform.position;
            t = 0f;
            if(obj==null) 
                obj = player;
            
            _target = obj;
        }

        // Update is called once per frame
        void Update()
        {
            t = Mathf.MoveTowards(t, 1f, Time.deltaTime/translateSpeed);
            float x = MoveCurve.Evaluate(t);
            Vector3 centerPoint = Vector3.Lerp(A, _target.position + Vector3.up, x);
            transform.position = centerPoint;
        }
    }
}
