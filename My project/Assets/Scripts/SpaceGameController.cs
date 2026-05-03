using System.Collections.Generic;
using UnityEngine;

public enum EnemyType
{
    Chaser,
    Strafer
}

public enum MaskType
{
    Shield,
    Phantom,
    Overdrive
}

public class SpaceGameController : MonoBehaviour
{
    public static SpaceGameController Instance { get; private set; }

    [Header("World")]
    [SerializeField] private float width = 900f;
    [SerializeField] private float height = 600f;
    [SerializeField] private bool followPlayerWithCamera = false;

    [Header("Player")]
    [SerializeField] private float playerRadius = 0.35f;
    [SerializeField] private float enemyRadius = 0.32f;
    [SerializeField] private float thrust = 14f;
    [SerializeField] private float maxSpeed = 9f;
    [SerializeField] private float damp = 0.98f;

    [Header("Combat")]
    [SerializeField] private float baseFireInterval = 0.22f;
    [SerializeField] private float bulletSpeed = 15f;
    [SerializeField] private float enemyBulletBaseSpeed = 4.5f;

    [Header("Difficulty")]
    [SerializeField] private float difficulty = 1f;
    [Header("Safety Caps")]
    [SerializeField] private int maxEnemies = 40;
    [SerializeField] private int maxPlayerBullets = 120;
    [SerializeField] private int maxEnemyBullets = 220;

    public bool Alive { get; private set; }
    public bool HitThisFrame { get; private set; }
    public bool FiredThisFrame { get; private set; }

    public int Score { get; private set; }
    public int Best { get; private set; }

    public MaskType ActiveMask { get; private set; } = MaskType.Shield;
    public float MaskActiveTimer { get; private set; }
    public float MaskCooldown { get; private set; }

    public float HP { get; private set; }
    public float MaxHP { get; private set; } = 100f;

    private float shootTimer;
    private float invuln;
    private float spawnTimer;
    private float waveTimer;
    private float timeAlive;
    private bool gameOverHandled;

    private Vector2 playerVel;
    private Vector2 lastPlayerPos;
    private Vector2 playerPos;
    private float travelAccum;

    private readonly List<SpaceEnemy> enemies = new List<SpaceEnemy>();
    private readonly List<SpaceBullet> bullets = new List<SpaceBullet>();
    private readonly List<SpaceBullet> enemyBullets = new List<SpaceBullet>();
    private readonly List<SpaceDrop> drops = new List<SpaceDrop>();

    private SpacePlayerView playerView;
    private Camera cam;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        cam = Camera.main;
    }

    private void Start()
    {
        ResetGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }

        if (!Alive)
        {
            return;
        }

        float dt = Time.deltaTime;
        HitThisFrame = false;
        FiredThisFrame = false;

        timeAlive += dt;
        waveTimer += dt;
        spawnTimer += dt;
        invuln = Mathf.Max(0f, invuln - dt);
        shootTimer = Mathf.Max(0f, shootTimer - dt);

        Score += Mathf.FloorToInt(dt);

        if (waveTimer >= 20f)
        {
            waveTimer = 0f;
            difficulty += 0.1f;
        }

        if (MaskCooldown > 0f)
        {
            MaskCooldown = Mathf.Max(0f, MaskCooldown - dt);
        }

        if (MaskActiveTimer > 0f)
        {
            MaskActiveTimer = Mathf.Max(0f, MaskActiveTimer - dt);
        }

        HandleInput(dt);
        SpawnEnemies(dt);
        UpdateEnemies(dt);
        UpdateBullets(dt);
        ResolveCollisions();
        UpdateDrops(dt);
        SyncViews();

        if (cam != null && followPlayerWithCamera)
        {
            cam.transform.position = new Vector3(playerPos.x, playerPos.y, cam.transform.position.z);
        }
    }

    public Vector2 PlayerPosition => playerPos;
    public IReadOnlyList<SpaceEnemy> Enemies => enemies;
    public IReadOnlyList<SpaceBullet> Bullets => bullets;
    public IReadOnlyList<SpaceBullet> EnemyBullets => enemyBullets;
    public IReadOnlyList<SpaceDrop> Drops => drops;

    public void ResetGame()
    {
        ClearViews();

        playerPos = new Vector2(0f, 2.5f);
        lastPlayerPos = playerPos;
        playerVel = Vector2.zero;
        HP = MaxHP;
        shootTimer = 0f;
        invuln = 0f;

        enemies.Clear();
        bullets.Clear();
        enemyBullets.Clear();
        drops.Clear();

        Score = 0;
        difficulty = 1f;
        timeAlive = 0f;
        waveTimer = 0f;
        spawnTimer = 0f;
        travelAccum = 0f;

        ActiveMask = MaskType.Shield;
        MaskActiveTimer = 0f;
        MaskCooldown = 0f;

        Alive = true;
        gameOverHandled = false;

        playerView = SpaceViewFactory.CreatePlayer();
        playerView.transform.position = new Vector3(playerPos.x, playerPos.y, 0f);
    }

    private void HandleInput(float dt)
    {
        float ax = 0f;
        float ay = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) ay += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) ay -= 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ax -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) ax += 1f;

        Vector2 acc = new Vector2(ax, ay);
        if (acc.sqrMagnitude > 1f) acc.Normalize();

        playerVel += acc * thrust * dt;
        playerVel *= damp;

        if (playerVel.magnitude > maxSpeed)
        {
            playerVel = playerVel.normalized * maxSpeed;
        }

        playerPos += playerVel * dt;

        bool ability = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (ability && MaskCooldown <= 0f && MaskActiveTimer <= 0f)
        {
            MaskActiveTimer = 2.5f;
            MaskCooldown = ActiveMask == MaskType.Shield ? 7f : (ActiveMask == MaskType.Phantom ? 9f : 8f);
        }

        bool shoot = Input.GetKey(KeyCode.Space);
        float fireInterval = baseFireInterval;
        if (ActiveMask == MaskType.Overdrive) fireInterval *= 0.65f;
        if (ActiveMask == MaskType.Overdrive && MaskActiveTimer > 0f) fireInterval = 0.07f;

        if (shoot && shootTimer <= 0f)
        {
            shootTimer = fireInterval;
            if (bullets.Count < maxPlayerBullets)
            {
                bullets.Add(new SpaceBullet(playerPos, Vector2.up * bulletSpeed, true));
                FiredThisFrame = true;
            }
        }

        travelAccum += Vector2.Distance(lastPlayerPos, playerPos);
        lastPlayerPos = playerPos;
    }

    private void SpawnEnemies(float dt)
    {
        if (enemies.Count >= maxEnemies) return;

        float spawnDistance = Mathf.Clamp(9f / difficulty, 2.5f, 11f);
        float idleSpawn = Mathf.Clamp(2.2f / difficulty, 0.6f, 3f);

        if (travelAccum < spawnDistance && spawnTimer < idleSpawn) return;

        travelAccum = 0f;
        spawnTimer = 0f;

        int count = difficulty > 1.8f ? 3 : (difficulty > 1.2f ? 2 : 1);
        count = Mathf.Min(count, maxEnemies - enemies.Count);
        for (int i = 0; i < count; i++)
        {
            EnemyType type = Random.value < 0.5f ? EnemyType.Chaser : EnemyType.Strafer;
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(6f, 12f);
            Vector2 pos = playerPos + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            Vector2 vel = type == EnemyType.Strafer ? new Vector2(Random.Range(-2f, 2f), Random.Range(-1f, 1f)) : Vector2.zero;
            enemies.Add(new SpaceEnemy(pos, vel, type, Random.Range(0.2f, 1f)));
        }
    }

    private void UpdateEnemies(float dt)
    {
        float enemyFireBase = 1.8f / difficulty;
        bool phantomPassive = ActiveMask == MaskType.Phantom;
        bool phantomActive = phantomPassive && MaskActiveTimer > 0f;

        for (int i = 0; i < enemies.Count; i++)
        {
            SpaceEnemy e = enemies[i];
            Vector2 toPlayer = playerPos - e.Position;
            float dist = Mathf.Max(0.001f, toPlayer.magnitude);
            Vector2 dir = toPlayer / dist;

            if (e.Type == EnemyType.Chaser)
            {
                e.Velocity = Vector2.Lerp(e.Velocity, dir * 2.8f, 0.16f);
            }
            else
            {
                float flank = e.Position.x < playerPos.x ? -1f : 1f;
                Vector2 flankTarget = playerPos + new Vector2(flank * 2f, -1f);
                Vector2 fd = (flankTarget - e.Position).normalized;
                e.Velocity = Vector2.Lerp(e.Velocity, fd * 2.4f, 0.2f);
            }

            e.Position += e.Velocity * dt;

            // Keep enemies from overlapping the player ship.
            Vector2 away = e.Position - playerPos;
            float minDist = playerRadius + enemyRadius;
            float distSq = away.sqrMagnitude;
            if (distSq < minDist * minDist)
            {
                float separationDist = Mathf.Max(0.0001f, Mathf.Sqrt(distSq));
                Vector2 separationDir;
                if (distSq < 0.000001f)
                {
                    separationDir = playerVel.sqrMagnitude > 0.0001f
                        ? -playerVel.normalized
                        : Vector2.right;
                }
                else
                {
                    separationDir = away / separationDist;
                }
                e.Position = playerPos + separationDir * minDist;
                e.Velocity += separationDir * 1.5f;
            }

            e.ShootTimer -= dt;

            if (e.ShootTimer <= 0f)
            {
                e.ShootTimer = enemyFireBase + Random.Range(0.2f, 0.8f);
                Vector2 aim = (playerPos - e.Position).normalized;

                if (phantomPassive && Random.value < 0.35f)
                {
                    aim = (aim + Random.insideUnitCircle * 0.6f).normalized;
                }

                if (!phantomActive)
                {
                    float speed = enemyBulletBaseSpeed + difficulty * 0.7f;
                    enemyBullets.Add(new SpaceBullet(e.Position, aim * speed, false));

                    if (e.Type == EnemyType.Strafer)
                    {
                        enemyBullets.Add(new SpaceBullet(e.Position, Rotate(aim, 12f) * speed, false));
                        enemyBullets.Add(new SpaceBullet(e.Position, Rotate(aim, -12f) * speed, false));
                    }
                }
            }

            enemies[i] = e;
        }

        enemies.RemoveAll(e => Vector2.Distance(e.Position, playerPos) > 24f);
    }

    private void UpdateBullets(float dt)
    {
        for (int i = 0; i < bullets.Count; i++)
        {
            SpaceBullet b = bullets[i];
            b.Position += b.Velocity * dt;
            bullets[i] = b;
        }

        for (int i = 0; i < enemyBullets.Count; i++)
        {
            SpaceBullet b = enemyBullets[i];
            b.Position += b.Velocity * dt;
            enemyBullets[i] = b;
        }

        bullets.RemoveAll(b => Vector2.Distance(b.Position, playerPos) > 30f);
        enemyBullets.RemoveAll(b => Vector2.Distance(b.Position, playerPos) > 30f);

        // Hard safety caps to prevent runaway allocations/perf collapse.
        if (bullets.Count > maxPlayerBullets)
        {
            bullets.RemoveRange(0, bullets.Count - maxPlayerBullets);
        }
        if (enemyBullets.Count > maxEnemyBullets)
        {
            enemyBullets.RemoveRange(0, enemyBullets.Count - maxEnemyBullets);
        }
    }

    private void ResolveCollisions()
    {
        HashSet<int> deadEnemies = new HashSet<int>();

        for (int i = 0; i < enemies.Count; i++)
        {
            for (int j = 0; j < bullets.Count; j++)
            {
                if ((enemies[i].Position - bullets[j].Position).sqrMagnitude < 0.45f)
                {
                    deadEnemies.Add(i);
                    SpaceBullet b = bullets[j];
                    b.Position = playerPos + Vector2.one * 999f;
                    bullets[j] = b;
                    break;
                }
            }
        }

        if (deadEnemies.Count > 0)
        {
            List<int> idxs = new List<int>(deadEnemies);
            idxs.Sort();
            for (int k = idxs.Count - 1; k >= 0; k--)
            {
                int idx = idxs[k];
                Vector2 pos = enemies[idx].Position;
                enemies.RemoveAt(idx);
                Score += 10;

                if (Random.value < 0.2f)
                {
                    MaskType t = (MaskType)Random.Range(0, 3);
                    drops.Add(new SpaceDrop(pos, t));
                }
            }
        }

        // Enemies always disappear on contact to avoid lock-in around the player.
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if ((enemies[i].Position - playerPos).sqrMagnitude < (playerRadius + enemyRadius) * (playerRadius + enemyRadius))
            {
                if (invuln <= 0f)
                {
                    float dmg = 20f;
                    if (ActiveMask == MaskType.Shield) dmg *= 0.6f;
                    if (ActiveMask == MaskType.Shield && MaskActiveTimer > 0f) dmg *= 0.5f;

                    HP -= dmg;
                    invuln = 0.45f;
                    HitThisFrame = true;
                }

                enemies.RemoveAt(i);
            }
        }

        if (invuln <= 0f)
        {
            for (int i = 0; i < enemyBullets.Count; i++)
            {
                if ((enemyBullets[i].Position - playerPos).sqrMagnitude < (playerRadius + 0.16f) * (playerRadius + 0.16f))
                {
                    float dmg = 12f;
                    if (ActiveMask == MaskType.Shield) dmg *= 0.6f;
                    if (ActiveMask == MaskType.Shield && MaskActiveTimer > 0f) dmg *= 0.5f;

                    HP -= dmg;
                    invuln = 0.45f;
                    HitThisFrame = true;
                    enemyBullets.RemoveAt(i); // Bullet disappears on hit.
                    break;
                }
            }
        }

        if (HP <= 0f)
        {
            Alive = false;
            if (Score > Best) Best = Score;
            HandleGameOverOnce();
        }
    }

    private void HandleGameOverOnce()
    {
        if (gameOverHandled) return;
        gameOverHandled = true;

        enemies.Clear();
        bullets.Clear();
        enemyBullets.Clear();
        drops.Clear();
        SyncViews();
    }

    private void UpdateDrops(float dt)
    {
        for (int i = 0; i < drops.Count; i++)
        {
            SpaceDrop d = drops[i];
            d.Position += Vector2.down * 1.4f * dt;
            drops[i] = d;
        }

        for (int i = drops.Count - 1; i >= 0; i--)
        {
            if ((drops[i].Position - playerPos).sqrMagnitude < 0.55f)
            {
                ActiveMask = drops[i].Type;
                MaskActiveTimer = 0f;
                MaskCooldown = 0f;
                HP = Mathf.Min(MaxHP, HP + 50f);
                Score += 5;
                drops.RemoveAt(i);
            }
        }

        drops.RemoveAll(d => Vector2.Distance(d.Position, playerPos) > 30f);
    }

    private void SyncViews()
    {
        if (playerView != null)
        {
            playerView.transform.position = new Vector3(playerPos.x, playerPos.y, 0f);
        }

        SpaceViewFactory.Sync(enemies, bullets, enemyBullets, drops);
    }

    private void ClearViews()
    {
        SpaceViewFactory.ClearAll();
        if (playerView != null)
        {
            Destroy(playerView.gameObject);
            playerView = null;
        }
    }

    private static Vector2 Rotate(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float c = Mathf.Cos(r);
        float s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }
}

public struct SpaceEnemy
{
    public Vector2 Position;
    public Vector2 Velocity;
    public EnemyType Type;
    public float ShootTimer;

    public SpaceEnemy(Vector2 pos, Vector2 vel, EnemyType type, float shootTimer)
    {
        Position = pos;
        Velocity = vel;
        Type = type;
        ShootTimer = shootTimer;
    }
}

public struct SpaceBullet
{
    public Vector2 Position;
    public Vector2 Velocity;
    public bool FromPlayer;

    public SpaceBullet(Vector2 pos, Vector2 vel, bool fromPlayer)
    {
        Position = pos;
        Velocity = vel;
        FromPlayer = fromPlayer;
    }
}

public struct SpaceDrop
{
    public Vector2 Position;
    public MaskType Type;

    public SpaceDrop(Vector2 pos, MaskType type)
    {
        Position = pos;
        Type = type;
    }
}
