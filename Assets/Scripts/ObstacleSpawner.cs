using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] chunkPrefabs;
    public float spawnRate = 1.0f;
    private float timer = 0f;
    public int poolSizePerPrefab = 3; 
    private List<GameObject>[] pools;
    private GameObject lastSpawnedChunk; 
    public float chunkWidth = 5.05f; 

    void Start()
    {
        pools = new List<GameObject>[chunkPrefabs.Length];
        for (int i = 0; i < chunkPrefabs.Length; i++){
            pools[i] = new List<GameObject>();
            for (int j = 0; j < poolSizePerPrefab; j++){
                GameObject obj = Instantiate(chunkPrefabs[i]);
                obj.SetActive(false); 
                obj.transform.SetParent(this.transform); 
                pools[i].Add(obj);
            }
        }
    }

    void Update()
    {
        if (GameManager.Instance.currentSpeed <= 0f) return;
        float dynamicSpawnRate = chunkWidth / GameManager.Instance.currentSpeed;

        if (timer < dynamicSpawnRate) timer += Time.deltaTime;
        else
        {
            int randomIndex = Random.Range(0, chunkPrefabs.Length);
            GameObject chunkToSpawn = GetSleepingChunk(randomIndex);

            if (chunkToSpawn != null) {
                float spawnX = transform.position.x; 
                if (lastSpawnedChunk != null && lastSpawnedChunk.activeInHierarchy) 
                {
                    spawnX = lastSpawnedChunk.transform.position.x + chunkWidth;
                }
                chunkToSpawn.transform.position = new Vector3(spawnX, transform.position.y, 0);
                chunkToSpawn.SetActive(true);
                lastSpawnedChunk = chunkToSpawn;
            }
            timer -= dynamicSpawnRate;
        }
    }

    private GameObject GetSleepingChunk(int typeIndex)
    {
        foreach (GameObject obj in pools[typeIndex]) {
            if (!obj.activeInHierarchy) return obj;
        }
        GameObject newObj = Instantiate(chunkPrefabs[typeIndex]);
        newObj.transform.SetParent(this.transform);
        newObj.SetActive(false);
        pools[typeIndex].Add(newObj);
        return newObj;
    }
}