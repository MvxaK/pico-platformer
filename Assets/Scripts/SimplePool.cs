using System.Collections.Generic;
using UnityEngine;

public class SimplePool : MonoBehaviour
{
    [SerializeField] private bool usePooling = true;
    [SerializeField] private GameObject prefab;
    [SerializeField] private int initialSize = 15;
    [SerializeField] private float defaultLifeTime = 3f;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        if (!usePooling) return;

        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = CreateNewInstance();
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    private GameObject CreateNewInstance()
    {
        GameObject obj = Instantiate(prefab, transform);
        PooledObject po = obj.GetComponent<PooledObject>();
        if (po == null) po = obj.AddComponent<PooledObject>();
        po.Init(this, defaultLifeTime);
        return obj;
    }

    public GameObject Spawn(Vector3 position, Quaternion rotation)
    {
        if (!usePooling)
        {
            GameObject rawObj = Instantiate(prefab, position, rotation, transform);
            PooledObject po = rawObj.GetComponent<PooledObject>();
            if (po == null) po = rawObj.AddComponent<PooledObject>();
            po.Init(this, defaultLifeTime);
            return rawObj;
        }

        GameObject obj = pool.Count > 0 ? pool.Dequeue() : CreateNewInstance();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    public void ReturnToPool(GameObject obj)
    {
        if (!usePooling)
        {
            Destroy(obj);
            return;
        }

        if (!obj.activeSelf) return;
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}