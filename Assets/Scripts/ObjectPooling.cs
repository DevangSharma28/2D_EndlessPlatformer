using System.Collections.Generic;
using UnityEngine;

public class ObjectPooling : MonoBehaviour
{
    readonly Dictionary<GameObject, Stack<GameObject>> available = new();

    public void Warm(GameObject prefab, int count)
    {
        if (!available.TryGetValue(prefab, out Stack<GameObject> instances))
        {
            instances = new Stack<GameObject>(count);
            available.Add(prefab, instances);
        }
        for (int i = 0; i < count; i++)
        {
            GameObject instance = Instantiate(prefab, transform);
            instance.SetActive(false);
            instances.Push(instance);
        }
    }

    public GameObject Take(GameObject prefab, Vector3 position)
    {
        GameObject instance = available[prefab].Pop();
        instance.transform.position = position;
        ResetCoins(instance);
        instance.SetActive(true);
        return instance;
    }

    public void ResetCoins(GameObject section)
    {
        // Collected coins are disabled until their chunk is used again.
        Transform coins = section.transform.Find("Coins");
        if (coins == null)
            return;

        for (int i = 0; i < coins.childCount; i++)
            coins.GetChild(i).gameObject.SetActive(true);
    }

    public void Return(GameObject prefab, GameObject instance)
    {
        instance.SetActive(false);
        available[prefab].Push(instance);
    }
}
