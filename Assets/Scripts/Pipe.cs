using UnityEngine;
public class Pipe : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    private void Update()
    {
        if (!GameManager.Instance.IsRunning) return;
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if (transform.position.x < -12f)
        {
            gameObject.SetActive(false);
        }
    }
}
