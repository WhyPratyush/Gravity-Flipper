using UnityEngine;

public class CoinSpin : MonoBehaviour
{
    public float spinSpeed = 200f; 

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.unscaledDeltaTime, 0f);
    }
}