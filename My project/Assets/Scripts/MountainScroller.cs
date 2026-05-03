using UnityEngine;

public class MountainScroller : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float leftX = -10f;
    [SerializeField] private float rightX = 10f;
    [SerializeField] private float minHeight = 1.5f;
    [SerializeField] private float maxHeight = 3.5f;
    [SerializeField] private float minGap = 2.2f;
    [SerializeField] private float maxGap = 4.2f;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);

        if (transform.position.x < leftX)
        {
            float newHeight = Random.Range(minHeight, maxHeight);
            float newGap = Random.Range(minGap, maxGap);
            transform.position = new Vector3(rightX + newGap, transform.position.y, transform.position.z);
            transform.localScale = new Vector3(transform.localScale.x, newHeight, 1f);
        }
    }
}
