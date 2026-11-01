using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;
    public static BackgroundMusic Instance 
    { get 
        { 
            return instance; 
        } 
    }

    private AudioSource audioSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
    }

    public void ChangeVolume(float volume)
    {
        if (audioSource != null)
            audioSource.volume = volume;
        
    }

    public float GetVolume()
    {
        if (audioSource != null)
            return audioSource.volume;
        
        return 1f;
    }
}