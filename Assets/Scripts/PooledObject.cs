using UnityEngine;

public class PooledObject : MonoBehaviour
{
    private SimplePool ownerPool;
    private float autoReturnDelay = -1f;

    public void Init(SimplePool pool, float lifeTime = -1f)
    {
        ownerPool = pool;
        autoReturnDelay = lifeTime;
    }

    void OnEnable()
    {
        if (autoReturnDelay > 0f)
            Invoke(nameof(Release), autoReturnDelay);
    }

    void OnDisable()
    {
        CancelInvoke(nameof(Release));
    }

    public void Release()
    {
        CancelInvoke(nameof(Release));
        if (ownerPool != null)
            ownerPool.ReturnToPool(gameObject);
        else
            gameObject.SetActive(false);
    }
}