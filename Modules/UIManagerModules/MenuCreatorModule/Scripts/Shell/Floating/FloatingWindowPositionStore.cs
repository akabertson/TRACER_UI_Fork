/*
-----------------------------------------------------------------------------------
TRACER FOUNDATION -
Toolset for Realtime Animation, Collaboration & Extended Reality

Copyright (c) 2024 Filmakademie Baden-Wuerttemberg, Animationsinstitut R&D Labs
https://research.animationsinstitut.de/tracer 
https://github.com/FilmakademieRnd/TRACER

TRACER FOUNDATION is a development by Filmakademie Baden-Wuerttemberg,
Animationsinstitut R&D Labs in the scope of the EU funded project
MAX-R (101070072) and funding on the own behalf of Filmakademie Baden-Wuerttemberg.
Former EU projects Dreamspace (610005) and SAUCE (780470) have inspired the
TRACER FOUNDATION development.

This program is distributed in the hope that it will be useful, but WITHOUT
ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS
FOR A PARTICULAR PURPOSE. See the MIT License for more details.
You should have received a copy of the MIT License along with this program;
if not go to https://opensource.org/licenses/MIT
-----------------------------------------------------------------------------------
*/

//! @file "FloatingWindowPositionStore.cs"
//! @brief Persistent storage of the positions of floating windows (one PlayerPrefs entry, JSON).
//! @author Thomas Krüger
//! @version 0
//! @date 15.12.2026

using System;
using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //!
    //! Stores the position of floating windows per key, normalized to the region (0-1) so that it
    //! survives changes of the resolution. Everything is kept in ONE PlayerPrefs entry as JSON.
    //!
    public class FloatingWindowPositionStore
    {
        //! The PlayerPrefs key.
        public const string PrefsKey = "tracer.ui.floatingWindowPositions";

        [Serializable]
        public class Entry
        {
            public string key;
            public float x;
            public float y;
        }

        [Serializable]
        public class Data
        {
            public List<Entry> entries = new List<Entry>();
        }

        private readonly Dictionary<string, Vector2> m_positions = new Dictionary<string, Vector2>();

        public FloatingWindowPositionStore()
        {
            Load();
        }

        //! @return True if a position is stored for the key.
        public bool TryGet(string key, out Vector2 normalizedPosition)
        {
            return m_positions.TryGetValue(key, out normalizedPosition);
        }

        public void Set(string key, Vector2 normalizedPosition)
        {
            m_positions[key] = normalizedPosition;
            Save();
        }

        public void Remove(string key)
        {
            if (m_positions.Remove(key))
                Save();
        }

        //! Removes all stored positions.
        public void Clear()
        {
            m_positions.Clear();
            PlayerPrefs.DeleteKey(PrefsKey);
            PlayerPrefs.Save();
        }

        private void Load()
        {
            string json = PlayerPrefs.GetString(PrefsKey, "");
            if (string.IsNullOrEmpty(json))
                return;

            try
            {
                Data data = JsonUtility.FromJson<Data>(json);
                if (data == null || data.entries == null)
                    return;
                foreach (Entry entry in data.entries)
                {
                    if (entry != null && !string.IsNullOrEmpty(entry.key))
                        m_positions[entry.key] = new Vector2(entry.x, entry.y);
                }
            }
            catch (ArgumentException)
            {
                Helpers.Log("Stored floating window positions are invalid and ignored.", Helpers.logMsgType.WARNING);
            }
        }

        private void Save()
        {
            Data data = new Data();
            foreach (KeyValuePair<string, Vector2> pair in m_positions)
                data.entries.Add(new Entry { key = pair.Key, x = pair.Value.x, y = pair.Value.y });

            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }
}
