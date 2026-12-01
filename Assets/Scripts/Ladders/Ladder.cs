
using UnityEngine;

namespace Ladders
{
    /// <summary>
    /// Contains important references to the ladder's mount points'
    /// See LadderEntry.cs for how to allow player to mount the ladder.
    /// </summary>
    public class Ladder : MonoBehaviour
    {

        /// <summary>
        /// Mounted positions - where the character is mounted when they are on the ladder
        /// </summary>
        [SerializeField] public Transform bottomMounted, topMounted;

        /// <summary>
        /// Entry points - where the character stands when they are about to mount or have dismounted the ladder
        /// </summary>
        [SerializeField] public Transform bottomEntry, topEntry;
  
    }
}
