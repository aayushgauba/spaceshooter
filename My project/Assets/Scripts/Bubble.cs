using UnityEngine;

public class Bubble : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private bool isBad = false;
    [SerializeField] private int scoreValue = 1;
    [SerializeField] private float destroyX = -9f;

    public void Init(float speed, bool bad, int score, float destroyAtX)
    {
        moveSpeed = speed;
        isBad = bad;
        scoreValue = score;
        destroyX = destroyAtX;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime, Space.World);

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            if (isBad)
            {
                GameManager.Instance.OnBadBubble();
            }
            else
            {
                GameManager.Instance.AddScore(scoreValue);
            }
        }

        Destroy(gameObject);
    }
}
