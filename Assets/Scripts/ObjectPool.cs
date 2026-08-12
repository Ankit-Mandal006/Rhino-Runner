using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generic object pool. Pre-instantiates a fixed number of copies from a template,
/// then provides Get/Return to reuse them without Instantiate/Destroy at runtime.
/// </summary>
public class ObjectPool
{
    private readonly Queue<GameObject> available = new Queue<GameObject>();
    private readonly GameObject template;
    private readonly Transform parent;

    public ObjectPool(GameObject template, int initialCount, Transform parent)
    {
        this.template = template;
        this.parent = parent;

        // Pre-instantiate pool objects
        for (int i = 0; i < initialCount; i++)
        {
            GameObject obj = Object.Instantiate(template, parent);
            obj.SetActive(false);
            available.Enqueue(obj);
        }
    }

    /// <summary>
    /// Get an object from the pool. If pool is empty, creates a new one (expands pool).
    /// </summary>
    public GameObject Get(Vector3 position, Quaternion rotation)
    {
        GameObject obj;

        if (available.Count > 0)
        {
            obj = available.Dequeue();
        }
        else
        {
            // Pool exhausted — expand by creating a new instance
            obj = Object.Instantiate(template, parent);
        }

        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);
        return obj;
    }

    /// <summary>
    /// Return an object to the pool for reuse.
    /// </summary>
    public void Return(GameObject obj)
    {
        obj.SetActive(false);
        available.Enqueue(obj);
    }

    public int AvailableCount => available.Count;
}
