using UnityEngine;

namespace CharacterControl
{
    public class DebugHelper : MonoBehaviour
    {
        [SerializeField] private TargetSelector targetSelector;

        public void Start()
        {
            if (targetSelector != null)
            {
                targetSelector.OnTargetAvailable += target => Debug.Log($"{target.name} available");
                targetSelector.OnTargetUnavailable += target => Debug.Log($"{target.name} unavailable");
                targetSelector.OnTargetChanged +=
                    target => Debug.Log($"target changed to {(target ? target.name : "NONE")}");
            }
        }
    }
}