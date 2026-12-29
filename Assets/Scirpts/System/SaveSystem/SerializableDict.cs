using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializableDict<Tkey, Tvalue> : Dictionary<Tkey, Tvalue>, ISerializationCallbackReceiver
{
    [SerializeField] private List<Tkey> keys = new List<Tkey>();
    [SerializeField] private List<Tvalue> values = new List<Tvalue>();
    
    public void OnBeforeSerialize() //happens after load data, take 2 list and convert back to dict so can use key-value and assign back to the saving game.
    {
        keys.Clear();
        values.Clear();

        foreach (KeyValuePair<Tkey, Tvalue> pairs in this)
        {
            keys.Add(pairs.Key);
            values.Add(pairs.Value);
        }
    }

    public void OnAfterDeserialize() //convert dict into 2 list, 1 hold key and 1 hold value. this happens before saving so unity can serialize data and convert them into json.
    {
        this.Clear();
        
        if(keys.Count !=  values.Count)
            Debug.Log("keys count not equal to value count");

        for (int i = 0; i < keys.Count; i++)
        {
            this.Add(keys[i], values[i]);
        }
    }
}
