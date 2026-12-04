using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance { get; private set; }

    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private Transform cameraFallbackTransform;

    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private ParticleSystem pickupParticles;
    [SerializeField] private ParticleSystem deathParticles;
    [SerializeField] private ParticleSystem landingDustParticles;
    [SerializeField] private ParticleSystem winParticles;

    [SerializeField] private GameObject globalVolumeObject;
    [SerializeField] public bool juiceEnabled = true;

    private Coroutine hitStopCoroutine;

    void Awake()
    {
        Instance = this;
        StopAllEffects();
    }

    void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.bKey.wasPressedThisFrame)
        {
            juiceEnabled = !juiceEnabled;
            if (globalVolumeObject != null)
                globalVolumeObject.SetActive(juiceEnabled);
        }
    }

    public void StopAllEffects()
    {
        StopAllCoroutines();
        CinemachineImpulseManager.Instance.Clear();
    }

    public void PlayHitParticles(Vector3 pos) => SpawnBurst(hitParticles, pos);
    public void PlayPickupParticles(Vector3 pos) => SpawnBurst(pickupParticles, pos);
    public void PlayDeathParticles(Vector3 pos) => SpawnBurst(deathParticles, pos);
    public void PlayLandingDust(Vector3 pos) => SpawnBurst(landingDustParticles, pos);
    public void PlayWinParticles(Vector3 pos) => SpawnBurst(winParticles, pos);

    private void SpawnBurst(ParticleSystem prefab, Vector3 position)
    {
        if (!juiceEnabled) return;
        if (prefab == null) return;
        ParticleSystem ps = Instantiate(prefab, position, Quaternion.identity);
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }

    public void ShakeScreen(float intensity = 0.4f, float duration = 0.15f)
    {
        if (!juiceEnabled) return;
        if (impulseSource != null)
        {
            impulseSource.ImpulseDefinition.ImpulseDuration = duration;
            impulseSource.GenerateImpulse(intensity);
        }
        else if (cameraFallbackTransform != null)
        {
            StartCoroutine(FallbackShakeRoutine(duration, intensity * 0.4f));
        }
    }

    private IEnumerator FallbackShakeRoutine(float duration, float magnitude)
    {
        Vector3 originalPos = cameraFallbackTransform.localPosition;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            cameraFallbackTransform.localPosition = originalPos + new Vector3(x, y, 0);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        cameraFallbackTransform.localPosition = originalPos;
    }

    public void DoHitStop(float duration = 0.05f)
    {
        if (!juiceEnabled) return;
        if (Time.timeScale == 0f) return;

        if (hitStopCoroutine != null)
            StopCoroutine(hitStopCoroutine);

        hitStopCoroutine = StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = 0.02f;
        try
        {
            yield return new WaitForSecondsRealtime(duration);
        }
        finally
        {
            if (Time.timeScale > 0f)
                Time.timeScale = 1f;

            hitStopCoroutine = null;
        }
    }
}