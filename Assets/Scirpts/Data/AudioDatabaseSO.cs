using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(menuName = "Audio/Audio Database")]
public class AudioDatabaseSO : ScriptableObject
{
    public List<AudioClipData> player;
    public List<AudioClipData> uiAudio;

    private Dictionary<string, AudioClipData> clipCollection;

    private void OnEnable()
    {
        clipCollection = new Dictionary<string, AudioClipData>();
        
        AddToCollection(player);
        AddToCollection(uiAudio);
    }

    public AudioClipData GetClip(string groupName)
    {
        return clipCollection.TryGetValue(groupName, out var data) ? data : null;   
    }

    private void AddToCollection(List<AudioClipData> listToAdd)
    {
        foreach (var data in listToAdd)
        {
            if (data != null && clipCollection.ContainsKey(data.audioName) == false)
            {
                clipCollection.Add(data.audioName, data);
            }
        }
    }
}

[Serializable]
public class AudioClipData
{
    public string audioName;
    public List<AudioClip> clips = new List<AudioClip>();
    [Range(0, 1)] public float volume = 1;

    public AudioClip GetRandomClip()
    {
        if (clips == null || clips.Count == 0) return null;
        
        return clips[Random.Range(0, clips.Count)];
    }
}
