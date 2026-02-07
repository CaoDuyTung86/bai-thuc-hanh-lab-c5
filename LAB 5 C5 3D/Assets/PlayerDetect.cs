using UnityEngine;

public class PlayerDetect : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        Debug.Log("Collision with: " + col.gameObject.name);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger with: " + other.gameObject.name);
    }
}
