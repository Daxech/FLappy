
using UnityEngine;

public class BirdCollision : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.Instance.IsRunning) return;

        GameManager.Instance.GameOver();
        rb.simulated = false;
    }
}
