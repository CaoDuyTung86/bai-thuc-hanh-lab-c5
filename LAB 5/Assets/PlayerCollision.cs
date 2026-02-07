using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Va chạm vật lý (bị chặn)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision with: " + collision.gameObject.name);
    }

    // Đi vào vùng trigger (xuyên qua)
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger with: " + other.gameObject.name);
    }
}
