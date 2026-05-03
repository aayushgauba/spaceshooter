using System.Collections;
using UnityEngine;

public class BubbleSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private Bubble goodBubblePrefab;
    [SerializeField] private Bubble badBubblePrefab;
    [SerializeField] private bool useRuntimeFallback = true;

    [Header("Spawn Area")]
    [SerializeField] private float spawnX = 9f;
    [SerializeField] private float spawnYRange = 4f;
    [SerializeField] private float destroyX = -9f;

    [Header("Timing")]
    [SerializeField] private float startInterval = 1.2f;
    [SerializeField] private float minInterval = 0.35f;
    [SerializeField] private float intervalDecreasePerSecond = 0.02f;

    [Header("Speed")]
    [SerializeField] private float baseSpeed = 2f;
    [SerializeField] private float speedIncreasePerSecond = 0.08f;

    [Header("Bad Bubble")]
    [SerializeField] private float badBubbleChance = 0.2f;
    [SerializeField] private int goodBubbleScore = 1;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                yield return null;
                continue;
            }

            SpawnOne();

            float t = Time.timeSinceLevelLoad;
            float interval = Mathf.Max(minInterval, startInterval - (t * intervalDecreasePerSecond));
            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnOne()
    {
        bool spawnBad = Random.value < badBubbleChance;
        Bubble prefab = spawnBad ? badBubblePrefab : goodBubblePrefab;
        if (prefab == null && useRuntimeFallback)
        {
            SpawnFallback(spawnBad);
            return;
        }
        if (prefab == null) return;

        float y = Random.Range(-spawnYRange, spawnYRange);
        Vector3 pos = new Vector3(spawnX, y, 0f);
        Bubble bubble = Instantiate(prefab, pos, Quaternion.identity, transform);

        float t = Time.timeSinceLevelLoad;
        float speed = baseSpeed + (t * speedIncreasePerSecond);
        bubble.Init(speed, spawnBad, goodBubbleScore, destroyX);
    }

    private void SpawnFallback(bool isBad)
    {
        float y = Random.Range(-spawnYRange, spawnYRange);
        Vector3 pos = new Vector3(spawnX, y, 0f);
        GameObject obj = new GameObject(isBad ? "BadBubble" : "GoodBubble");
        obj.transform.position = pos;
        obj.transform.SetParent(transform);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(isBad ? new Color(0.2f, 0.2f, 0.2f, 0.9f) : new Color(0.4f, 0.8f, 1f, 0.9f));
        sr.sortingOrder = 1;

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        Bubble bubble = obj.AddComponent<Bubble>();

        float t = Time.timeSinceLevelLoad;
        float speed = baseSpeed + (t * speedIncreasePerSecond);
        bubble.Init(speed, isBad, goodBubbleScore, destroyX);
    }

    private static Sprite CreateCircleSprite(Color color)
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
        tex.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f - 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                Color c = dist <= radius ? color : new Color(0f, 0f, 0f, 0f);
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
    }
}
