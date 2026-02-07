using UnityEngine;

public class PushObject : MonoBehaviour
{
    Rigidbody rb;
    public float force = 10f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.forward * force, ForceMode.Impulse);
        }
    }
}
