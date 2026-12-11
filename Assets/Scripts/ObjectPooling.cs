using System.Collections.Generic;
using UnityEngine;

public class ObjectPooling : MonoBehaviour
{
    readonly Dictionary<GameObject, Stack<GameObject>> available = new();

    public void Warm(GameObject prefab, int count)
    {
        var instances = new Stack<GameObject>(count);
        for (int i = 0; i < count; i++)
        {
            GameObject instance = Instantiate(prefab, transform);
            instance.SetActive(false);
            instances.Push(instance);
        }
        available.Add(prefab, instances);
    }

    public GameObject Take(GameObject prefab, Vector3 position)
    {
        GameObject instance = available[prefab].Pop();
        instance.transform.position = position;

        // Collected coins are disabled until their chunk is used again.
        Transform coins = instance.transform.Find("Coins");
        if (coins != null)
        {
            for (int i = 0; i < coins.childCount; i++)
                coins.GetChild(i).gameObject.SetActive(true);
        }

        instance.SetActive(true);
        return instance;
    }

    public void Return(GameObject prefab, GameObject instance)
    {
        instance.SetActive(false);
        available[prefab].Push(instance);
    }
}
