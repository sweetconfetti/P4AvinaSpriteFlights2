using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float maxSpinSpeed = 10f;
    public float minSize = 1f;
    public float maxSize = 2.0f;
    public float minSpeed = 50f;
    public float maxSpeed = 150f;

    Rigidbody2D rb;

    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddTorque(randomTorque);
        float randomSize = Random.Range(minSize, maxSize);
        float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize;
        transform.localScale = new Vector3(randomSize, randomSize, 1);

       
        Vector2 randomDirection = Random.insideUnitCircle;


        
        rb.AddForce(randomDirection * randomSpeed);
        
    }
}