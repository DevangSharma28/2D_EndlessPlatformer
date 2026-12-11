using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    const float ChunkLength = 16f;

    [SerializeField] RunnerTuning tuning;
    [SerializeField] ObjectPooling pool;
    [SerializeField] GameObject safeChunk;
    [SerializeField] GameObject[] challengeChunks;

    readonly Queue<Chunk> chunks = new();
    float nextChunkX;
    GameObject previousChunk;

    struct Chunk
    {
        public GameObject prefab;
        public GameObject instance;
    }

    void Awake()
    {
        pool.Warm(safeChunk, tuning.visibleChunks + 1);
        foreach (GameObject prefab in challengeChunks)
            pool.Warm(prefab, (tuning.visibleChunks + 1) / 2);
    }

    public void ResetLevel()
    {
        while (chunks.Count > 0)
            ReturnFirst();

        nextChunkX = -ChunkLength / 2f;
        previousChunk = safeChunk;
        AddChunk(safeChunk);
        for (int i = 1; i < tuning.visibleChunks; i++)
            AddChunk(ChooseChunk());
    }

    public void Follow(float playerX)
    {
        while (playerX > chunks.Peek().instance.transform.position.x + ChunkLength + 14f)
        {
            ReturnFirst();
            AddChunk(ChooseChunk());
        }
    }

    GameObject ChooseChunk()
    {
        if (previousChunk != safeChunk || Random.value >= tuning.obstacleChance)
            return safeChunk;

        return challengeChunks[Random.Range(0, challengeChunks.Length)];
    }

    void AddChunk(GameObject prefab)
    {
        GameObject instance = pool.Take(prefab, new Vector3(nextChunkX, 0f, 0f));
        chunks.Enqueue(new Chunk { prefab = prefab, instance = instance });
        nextChunkX += ChunkLength;
        previousChunk = prefab;
    }

    void ReturnFirst()
    {
        Chunk chunk = chunks.Dequeue();
        pool.Return(chunk.prefab, chunk.instance);
    }
}
