using System;
using System.Collections.Generic;

namespace CharacterControl
{
    public class InteractionSet
    {
        // Kept sorted by priority (higher first). Ties stay in insertion order.
        private readonly List<Interaction> _interactions = new();

        public bool Any => _interactions.Count > 0;
        
        public void Add(Interaction interaction)
        {
            if (_interactions.Contains(interaction)) return;

            // walk back past anything with a lower priority number
            int index = _interactions.Count;
            while (index > 0 && _interactions[index - 1].priority < interaction.priority)
                index--;

            _interactions.Insert(index, interaction);
        }

        public void Remove(Interaction interaction)
        {
            _interactions.Remove(interaction);
        }

        /// Returns the highest-priority interaction whose predicate passes.
        /// Stops at the first hit, so lower-priority probes never run.
        public bool TryGetBest(out Interaction best)
        {
            for (int i = 0; i < _interactions.Count; i++)
            {
                var interaction = _interactions[i];
                if (interaction.canPerform == null || interaction.canPerform())
                {
                    best = interaction;
                    return true;
                }
            }

            best = null;
            return false;
        }

        /// Fills a caller-owned list (cleared first) with every available interaction, in priority order.
        public void GetAvailable(List<Interaction> results)
        {
            results.Clear();
            for (int i = 0; i < _interactions.Count; i++)
            {
                var interaction = _interactions[i];
                if (interaction.canPerform == null || interaction.canPerform())
                    results.Add(interaction);
            }
        }
    }

    public class Interaction
    {
        // Higher number = evaluated first. Set this before adding to an InteractionSet;
        // the set sorts on Add and won't notice later changes.
        public int priority = 0;
        public Action perform = () => { };
        public Func<bool> canPerform = () => true;
        public string description;
    }
}