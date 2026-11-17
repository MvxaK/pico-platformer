using UnityEngine;

public class AudioHelper : MonoBehaviour
{
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip clickClip;

    public static void PlayRandomPitch(AudioSource source, AudioClip clip, float minPitch = 0.92f, float maxPitch = 1.08f)
    {
        if (source == null || clip == null) return;

        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(clip);
    }

    public void PlayUIClick()
    {
        PlayRandomPitch(uiAudioSource, clickClip, 0.95f, 1.05f);
    }
}