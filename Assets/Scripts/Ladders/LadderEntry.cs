using CharacterControl;
using CharacterControl.States;
using UnityEngine;

namespace Ladders
{
    /// <summary>
    /// Allows a player to mount a ladder and begin traversing it.
    /// Attach this component to a trigger at the base / top of a ladder.
    /// (It assumes only one collider for the player exists)
    /// </summary>
    public class LadderEntry : MonoBehaviour
    {
        private Interaction _interaction;
        public bool isBottom;
        [SerializeField] private Ladder ladder;
    
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            var context = other.GetComponent<PlayerCoordinator>().context;

            if (_interaction == null)
            {
                bool CanPerform() => context.Stance == context.freeStance && context.Action == context.locomotionState;

                void Perform()
                {
                    var mountState = new MountLadderState()
                    {
                        ladder = this.ladder, isBottom = this.isBottom
                    };
                    
                    Debug.Log($"Performing Mount Ladder State (bottom is {mountState.isBottom})");
                    context.actionFSM.Transition(mountState);
                    context.interactions.Remove(_interaction);
                    _interaction = null;
                }
            
                //form the interaction
                _interaction = new Interaction()
                {
                    canPerform = CanPerform,
                    perform = Perform,
                    description = isBottom? "Climb Up" : "Climb Down",
                };

                context.interactions.Add(_interaction);
            }
       
            Debug.Log($"Entered Ladder Entry");
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;
      
            var context = other.GetComponent<PlayerCoordinator>().context;
            context.interactions.Remove(_interaction);
            _interaction = null;
            
            Debug.Log($"Exited Ladder Entry");
        }
    }
}
