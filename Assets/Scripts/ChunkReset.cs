using UnityEngine;

public class ChunkReset : MonoBehaviour
{
    [Header("Collectibles")]
    public GameObject coinObject; 
    
    [Range(0f, 1f)] 
    public float coinSpawnProbability = 0.5f; 
    void OnEnable()
    {
        if (coinObject != null)
        {
            if (Random.value <= coinSpawnProbability)
            {
                coinObject.SetActive(true); 
            }
            else
            {
                coinObject.SetActive(false); 
            }
        }
    }
}
