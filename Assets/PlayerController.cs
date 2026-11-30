using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float movespeed = 5f;
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
    
        Vector3 Push = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f) * movespeed;
         rb.AddForce(Push);
    }
}
