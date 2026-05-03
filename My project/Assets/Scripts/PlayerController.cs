using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float yBounds = 4f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        float input = Input.GetAxisRaw("Vertical");
        rb.velocity = new Vector2(0f, input * moveSpeed);

        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, -yBounds, yBounds);
        transform.position = pos;
    }
}
