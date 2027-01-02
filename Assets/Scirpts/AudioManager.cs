using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    [SerializeField] private AudioDatabaseSO audioDB;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource dfxSource;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(string soundName, AudioSource sfxSource)
    {
        var data = audioDB.GetClip(soundName);
        if (data == null) return;

        var clip = data.GetRandomClip();
        if (clip == null) return;
        
        sfxSource.clip = clip;
        sfxSource.pitch=Random.Range(.95f, 1.05f);
        sfxSource.volume = data.volume;
        sfxSource.PlayOneShot(clip);
    }
}
