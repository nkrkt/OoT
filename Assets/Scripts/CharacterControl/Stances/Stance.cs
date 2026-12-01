using State;
using UnityEngine;

namespace CharacterControl.Stances
{
    public abstract class Stance : State<PlayerCharacterContext>
    {
        public abstract Vector3 Forward { get; }
        public abstract Vector3 Right { get; }
        public abstract Vector3 LookDir { get; }
        
    }
}