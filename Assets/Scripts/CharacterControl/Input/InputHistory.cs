using System.Collections.Generic;
using UnityEngine;

namespace CharacterControl
{
    public enum InputCommand
    {
        Dodge,
    }
    
    /// <summary>
    /// Timestamped log of discrete button presses. States consume commands they own;
    /// anything unconsumed expires on its own.
    /// </summary>
    public class InputHistory
    {
        private struct Entry
        {
            public InputCommand command;
            public float time;
        }

        // Default buffering window used when a query doesn't specify one.
        public float defaultWindow = 0.15f;

        // Anything older than this is discarded outright, whatever window is queried.
        public float maxAge = 1f;

        private readonly List<Entry> entries = new List<Entry>();

        public void Record(InputCommand command)
        {
            Prune();
            entries.Add(new Entry { command = command, time = Time.time });
        }

        /// <summary>
        /// True if the command was pressed within the window. Does not consume it.
        /// </summary>
        public bool WasPressedRecently(InputCommand command, float window = -1f)
        {
            Prune();
            return FindNewest(command, window < 0f ? defaultWindow : window) >= 0;
        }

        /// <summary>
        /// If the command was pressed within the window, remove it (and any older presses
        /// of the same command, so mashing doesn't fire twice) and return true.
        /// </summary>
        public bool TryConsume(InputCommand command, float window = -1f)
        {
            Prune();
            int index = FindNewest(command, window < 0f ? defaultWindow : window);
            if (index < 0) return false;

            ClearCommand(command);
            return true;
        }

        public void ClearCommand(InputCommand command)
        {
            entries.RemoveAll(e => e.command == command);
        }

        public void Clear()
        {
            entries.Clear();
        }

        private int FindNewest(InputCommand command, float window)
        {
            float now = Time.time;
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                if (entries[i].command == command && now - entries[i].time <= window)
                    return i;
            }
            return -1;
        }

        private void Prune()
        {
            float now = Time.time;
            entries.RemoveAll(e => now - e.time > maxAge);
        }
    }
}