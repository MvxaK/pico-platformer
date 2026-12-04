using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private float flashDuration = 0.12f;
    private Material spriteMat;
    private Coroutine flashRoutine;
    private static readonly int FlashAmountID = Shader.PropertyToID("_FlashAmount");

    void Awake()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            spriteMat = sr.material;
    }

    public void TriggerFlash()
    {
        if (!JuiceManager.Instance.juiceEnabled) return;
        if (spriteMat == null) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        spriteMat.SetFloat(FlashAmountID, 1f);
        yield return new WaitForSeconds(flashDuration);
        spriteMat.SetFloat(FlashAmountID, 0f);
        flashRoutine = null;
    }
}