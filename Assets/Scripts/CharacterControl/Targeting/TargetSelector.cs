using System;
using System.Collections.Generic;
using UnityEngine;

namespace CharacterControl
{
    public class TargetSelector : MonoBehaviour
    {
        //state: locked or not locked
        //keep a list of nearby lockables (probably ordered by dot view or something)
        //on lock:
        //- lock to next lockable in list
        //- if none in list, quit lock
        //if too far from lockable, quit


        public Transform Target => (_curTarget==-1 || _curTarget>=_targetList.Count) ? null: _targetList[_curTarget];
        
        public event Action<Transform> OnTargetChanged;
        public event Action<Transform> OnTargetAvailable;
        public event Action<Transform> OnTargetUnavailable;
    
    
        [SerializeField] private float radius = 10;
        [SerializeField] private LayerMask targetLayer;
    
        private readonly List<Transform> _targetList = new();
        private readonly HashSet<Transform> _inRangeSet = new();
        private int _curTarget = NoTarget; 
        private const int NoTarget = -1; //let -1 be sentinel value: no targets

        private readonly Collider[] _colliderBuffer = new Collider[20];

        private PlayerCharacterContext _context;
        
        public void SetContext(PlayerCharacterContext context)
        {
            _context = context;
        }

        // Update is called once per frame
        void Update()
        {
            _inRangeSet.Clear();
        
            int targetCount = Physics.OverlapSphereNonAlloc(transform.position, radius, _colliderBuffer, targetLayer);
        
            //add new targets to targetList (so ordered by order they appeared)
            for(int i=0; i<targetCount; i++)
            {
                var target = _colliderBuffer[i].transform;
            
                //exclude things behind the camera
                if (_context.camera.WorldToViewportPoint(target.position).z < 0)
                    continue;
            
                if (!_targetList.Contains(target))
                {
                    OnTargetAvailable?.Invoke(target);
                    _targetList.Add(target);
                }

                //track all the transforms that are actually in range in a hashset
                //so if the list holds a transform that is no longer in range, we can remove it
                _inRangeSet.Add(target);
            
            }

            //remove invalid targets from the targetList
            for (var i = 0; i < _targetList.Count; i++)
            {
                var target = _targetList[i];

                if (!_inRangeSet.Contains(target))
                {
                    _targetList.Remove(target);
                    OnTargetUnavailable?.Invoke(target);
                }
                else
                    i++;
            
            }
        }

        public Transform GetTarget()
        {
            _curTarget += 1;
            
            if (_curTarget >= _targetList.Count){
                
                ClearTarget();
                return null;
            }
            
            OnTargetChanged?.Invoke(_targetList[_curTarget]);
            _context.Target = Target;
            return Target;
                
        }

        public void ClearTarget()
        {
            if (_curTarget == NoTarget)
                return;
            _curTarget = NoTarget;
            OnTargetChanged?.Invoke(null);
            _context.Target = Target;
        }

    
    }
}
