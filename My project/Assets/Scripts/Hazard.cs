using UnityEngine;

public class Hazard : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
