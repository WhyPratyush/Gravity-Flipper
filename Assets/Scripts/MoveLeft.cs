using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float deadZone = -15f;

    void Update()
    {
        float speed = GameManager.Instance.currentSpeed;   
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (transform.position.x < deadZone) gameObject.SetActive(false); 
    }
}