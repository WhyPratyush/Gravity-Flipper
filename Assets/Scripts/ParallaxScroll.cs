using UnityEngine;

public class ParallaxScroll : MonoBehaviour
{
    public float parallaxMultiplier = 0.2f; 
    public float backgroundWidth = 30f;     
    
    private float startPositionX;

    void Start()
    {
        startPositionX = transform.position.x;
    }

    void Update()
    {
        float currentSpeed = GameManager.Instance.currentSpeed * parallaxMultiplier;

        transform.Translate(Vector3.left * currentSpeed * Time.deltaTime);
        if (transform.position.x < startPositionX - backgroundWidth)
        {
            transform.position = new Vector3(startPositionX, transform.position.y, transform.position.z);
        }
    }
}