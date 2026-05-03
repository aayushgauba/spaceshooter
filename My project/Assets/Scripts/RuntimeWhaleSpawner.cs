using UnityEngine;

public class RuntimeWhaleSpawner : MonoBehaviour
{
    [SerializeField] private bool spawnIfMissing = true;
    [SerializeField] private Sprite spaceshipSprite;
    [SerializeField] private bool removeMountainsOnStart = true;
    [SerializeField] private Vector3 spawnPosition = new Vector3(-8f, 0f, 0f);
    [SerializeField] private Vector3 spawnScale = new Vector3(1.4f, 0.8f, 1f);

    private void Awake()
    {
        if (removeMountainsOnStart)
        {
            RemoveMountains();
        }

        GameObject player = FindExistingPlayer();
        if (player == null)
        {
            if (!spawnIfMissing) return;
            player = new GameObject("Spaceship");
        }

        ConfigureAsSpaceship(player);
    }

    private static GameObject FindExistingPlayer()
    {
        GameObject taggedPlayer = GameObject.FindWithTag("Player");
        if (taggedPlayer != null) return taggedPlayer;

        GameObject whaleByName = GameObject.Find("Whale");
        if (whaleByName != null) return whaleByName;

        return GameObject.Find("Spaceship");
    }

    private void ConfigureAsSpaceship(GameObject player)
    {
        player.name = "Spaceship";
        player.tag = "Player";
        player.transform.position = spawnPosition;
        player.transform.localScale = spawnScale;

        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = player.AddComponent<SpriteRenderer>();
        }

        if (spaceshipSprite != null)
        {
            sr.sprite = spaceshipSprite;
        }
        else
        {
            sr.sprite = CreateShipSprite(new Color(0.85f, 0.9f, 1f, 1f));
        }
        sr.sortingOrder = 1;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = player.AddComponent<Rigidbody2D>();
        }
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CapsuleCollider2D col = player.GetComponent<CapsuleCollider2D>();
        if (col == null)
        {
            col = player.AddComponent<CapsuleCollider2D>();
        }
        col.direction = CapsuleDirection2D.Horizontal;

        if (player.GetComponent<PlayerController>() == null)
        {
            player.AddComponent<PlayerController>();
        }
    }

    private static void RemoveMountains()
    {
        MountainScroller[] mountainScrollers = FindObjectsOfType<MountainScroller>(true);
        foreach (MountainScroller mountainScroller in mountainScrollers)
        {
            if (mountainScroller != null)
            {
                Destroy(mountainScroller.gameObject);
            }
        }

        SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>(true);
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr != null && sr.gameObject.name.Contains("Mountain"))
            {
                Destroy(sr.gameObject);
            }
        }
    }

    private static Sprite CreateShipSprite(Color color)
    {
        const int width = 96;
        const int height = 64;
        Texture2D tex = new Texture2D(width, height, TextureFormat.ARGB32, false);
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)(width - 1);
                float ny = y / (float)(height - 1);
                bool inBody = ny > 0.2f && ny < 0.8f && nx > 0.15f && nx < 0.85f;
                bool inNose = nx >= 0.85f && Mathf.Abs(ny - 0.5f) < (1f - nx) * 2.2f + 0.03f;
                bool inWingTop = nx > 0.35f && nx < 0.65f && ny >= 0.8f && ny < 0.92f;
                bool inWingBottom = nx > 0.35f && nx < 0.65f && ny <= 0.2f && ny > 0.08f;
                bool inEngine = nx > 0.08f && nx < 0.15f && ny > 0.36f && ny < 0.64f;
                Color c = (inBody || inNose || inWingTop || inWingBottom || inEngine)
                    ? color
                    : new Color(0f, 0f, 0f, 0f);
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.45f, 0.5f), 64f);
    }
}
