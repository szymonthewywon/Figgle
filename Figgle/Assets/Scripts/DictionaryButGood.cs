using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
    [Serializable]
    private class Entry
    {
        public TKey key;
        public TValue value;
    }

    [SerializeField] private List<Entry> entries = new List<Entry>();

    public void OnBeforeSerialize()
    {
        entries.Clear();

        foreach (var pair in this)
        {
            entries.Add(new Entry
            {
                key = pair.Key,
                value = pair.Value
            });
        }
    }

    public void OnAfterDeserialize()
    {
        Clear();

        foreach (var entry in entries)
        {
            if (!ContainsKey(entry.key))
            {
                Add(entry.key, entry.value);
            }
        }
    }
}