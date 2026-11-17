using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic Instance { get; private set; }

    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip levelMusic;
    [SerializeField] private float crossfadeDuration = 1.2f;

    [SerializeField] private AudioMixerSnapshot normalSnapshot;
    [SerializeField] private AudioMixerSnapshot pausedSnapshot;

    private AudioSource sourceA;
    private AudioSource sourceB;
    private AudioSource activeSource;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            sourceA = gameObject.AddComponent<AudioSource>();
            sourceB = gameObject.AddComponent<AudioSource>();
            SetupSource(sourceA);
            SetupSource(sourceB);

            activeSource = sourceA;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void SetupSource(AudioSource src)
    {
        src.outputAudioMixerGroup = musicGroup;
        src.loop = true;
        src.playOnAwake = false;
        src.volume = 0f;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetPausedSnapshot(false);

        if (scene.name == "MainMenu")
            PlayMusic(menuMusic);
        else if (scene.name == "GameScene")
            PlayMusic(levelMusic);
    }

    public void PlayMusic(AudioClip newClip)
    {
        if (newClip == null) return;

        if (activeSource.clip == newClip && activeSource.isPlaying)
            return;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(CrossfadeRoutine(newClip));
    }

    private IEnumerator CrossfadeRoutine(AudioClip newClip)
    {
        AudioSource fadingOut = activeSource;
        AudioSource fadingIn = (activeSource == sourceA) ? sourceB : sourceA;

        fadingIn.clip = newClip;
        fadingIn.volume = 0f;
        fadingIn.Play();

        float timer = 0f;
        float startOutVol = fadingOut.volume;

        while (timer < crossfadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float t = timer / crossfadeDuration;

            fadingOut.volume = Mathf.Lerp(startOutVol, 0f, t);
            fadingIn.volume = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        fadingOut.Stop();
        fadingOut.volume = 0f;
        fadingIn.volume = 1f;
        activeSource = fadingIn;
    }

    public void SetPausedSnapshot(bool isPaused)
    {
        if (isPaused && pausedSnapshot != null)
            pausedSnapshot.TransitionTo(0f);
        else if (!isPaused && normalSnapshot != null)
            normalSnapshot.TransitionTo(0.25f);
    }
}