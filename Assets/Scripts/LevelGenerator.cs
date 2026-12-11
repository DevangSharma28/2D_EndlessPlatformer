using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    const float SectionLength = 16f;
    const float RecycleDistance = 14f;

    [SerializeField] RunnerTuning tuning;
    [SerializeField] ObjectPooling pool;
    [SerializeField] GameObject trailhead;
    [SerializeField] GameObject[] route;

    readonly Queue<Section> sections = new();
    float nextSectionX;
    int nextSection;

    struct Section
    {
        public GameObject prefab;
        public GameObject instance;
    }

    void Awake()
    {
        int copies = Mathf.CeilToInt((float)tuning.visibleChunks / route.Length);
        foreach (GameObject prefab in route)
            pool.Warm(prefab, copies);
    }

    public void ResetLevel()
    {
        while (sections.Count > 0)
            ReturnFirst();

        trailhead.SetActive(true);
        pool.ResetCoins(trailhead);
        nextSectionX = trailhead.transform.position.x + SectionLength;
        nextSection = 0;
        for (int i = 1; i < tuning.visibleChunks; i++)
            AddNextSection();
    }

    public void Follow(float playerX)
    {
        if (trailhead.activeSelf && IsBehindPlayer(trailhead, playerX))
        {
            trailhead.SetActive(false);
            AddNextSection();
        }

        while (IsBehindPlayer(sections.Peek().instance, playerX))
        {
            ReturnFirst();
            AddNextSection();
        }
    }

    bool IsBehindPlayer(GameObject section, float playerX)
    {
        return playerX > section.transform.position.x + SectionLength + RecycleDistance;
    }

    void AddNextSection()
    {
        GameObject prefab = route[nextSection];
        GameObject instance = pool.Take(prefab, new Vector3(nextSectionX, 0f, 0f));
        sections.Enqueue(new Section { prefab = prefab, instance = instance });
        nextSectionX += SectionLength;
        nextSection = (nextSection + 1) % route.Length;
    }

    void ReturnFirst()
    {
        Section section = sections.Dequeue();
        pool.Return(section.prefab, section.instance);
    }
}
