using System.Collections.Generic;
using UnityEngine;

public sealed class SpacePlayerView : MonoBehaviour { }

public static class SpaceViewFactory
{
    private static readonly List<GameObject> enemyViews = new List<GameObject>();
    private static readonly List<GameObject> bulletViews = new List<GameObject>();
    private static readonly List<GameObject> enemyBulletViews = new List<GameObject>();
    private static readonly List<GameObject> dropViews = new List<GameObject>();

    public static SpacePlayerView CreatePlayer()
    {
        GameObject go = new GameObject("Spaceship");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = MakeRectSprite(new Color(0.35f, 0.86f, 1f, 1f));
        go.transform.localScale = new Vector3(0.8f, 0.5f, 1f);
        return go.AddComponent<SpacePlayerView>();
    }

    public static void Sync(IReadOnlyList<SpaceEnemy> enemies, IReadOnlyList<SpaceBullet> bullets, IReadOnlyList<SpaceBullet> enemyBullets, IReadOnlyList<SpaceDrop> drops)
    {
        SyncEnemies(enemies);
        SyncBullets(bullets);
        SyncEnemyBullets(enemyBullets);
        SyncDrops(drops);
    }

    public static void ClearAll()
    {
        DestroyList(enemyViews);
        DestroyList(bulletViews);
        DestroyList(enemyBulletViews);
        DestroyList(dropViews);
    }

    private static void SyncEnemies(IReadOnlyList<SpaceEnemy> enemies)
    {
        EnsureCount(enemyViews, enemies.Count, "Enemy");
        for (int i = 0; i < enemies.Count; i++)
        {
            GameObject go = enemyViews[i];
            go.transform.position = new Vector3(enemies[i].Position.x, enemies[i].Position.y, 0f);
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            sr.color = enemies[i].Type == EnemyType.Chaser
                ? new Color(1f, 0.47f, 0.47f, 1f)
                : new Color(1f, 0.78f, 0.47f, 1f);
        }
    }

    private static void SyncBullets(IReadOnlyList<SpaceBullet> bullets)
    {
        EnsureCount(bulletViews, bullets.Count, "Bullet");
        for (int i = 0; i < bullets.Count; i++)
        {
            bulletViews[i].transform.position = new Vector3(bullets[i].Position.x, bullets[i].Position.y, 0f);
        }
    }

    private static void SyncEnemyBullets(IReadOnlyList<SpaceBullet> enemyBullets)
    {
        EnsureCount(enemyBulletViews, enemyBullets.Count, "EnemyBullet");
        for (int i = 0; i < enemyBullets.Count; i++)
        {
            enemyBulletViews[i].transform.position = new Vector3(enemyBullets[i].Position.x, enemyBullets[i].Position.y, 0f);
        }
    }

    private static void SyncDrops(IReadOnlyList<SpaceDrop> drops)
    {
        EnsureCount(dropViews, drops.Count, "Drop");
        for (int i = 0; i < drops.Count; i++)
        {
            dropViews[i].transform.position = new Vector3(drops[i].Position.x, drops[i].Position.y, 0f);
            SpriteRenderer sr = dropViews[i].GetComponent<SpriteRenderer>();
            sr.color = drops[i].Type == MaskType.Shield
                ? new Color(0.47f, 0.86f, 1f, 1f)
                : (drops[i].Type == MaskType.Phantom
                    ? new Color(0.7f, 0.47f, 1f, 1f)
                    : new Color(1f, 0.62f, 0.31f, 1f));
        }
    }

    private static void EnsureCount(List<GameObject> list, int count, string prefix)
    {
        while (list.Count < count)
        {
            list.Add(CreateView(prefix, list.Count));
        }

        for (int i = 0; i < list.Count; i++)
        {
            list[i].SetActive(i < count);
        }
    }

    private static GameObject CreateView(string prefix, int idx)
    {
        GameObject go = new GameObject(prefix + "_" + idx);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();

        if (prefix == "Enemy")
        {
            sr.sprite = MakeRectSprite(Color.white);
            go.transform.localScale = new Vector3(0.65f, 0.45f, 1f);
        }
        else if (prefix == "Drop")
        {
            sr.sprite = MakeCircleSprite(Color.white);
            go.transform.localScale = new Vector3(0.32f, 0.32f, 1f);
        }
        else if (prefix == "EnemyBullet")
        {
            sr.sprite = MakeCircleSprite(new Color(1f, 0.5f, 0.5f, 1f));
            go.transform.localScale = new Vector3(0.18f, 0.18f, 1f);
        }
        else
        {
            sr.sprite = MakeCircleSprite(new Color(0.47f, 0.86f, 1f, 1f));
            go.transform.localScale = new Vector3(0.16f, 0.16f, 1f);
        }

        return go;
    }

    private static void DestroyList(List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] != null)
            {
                Object.Destroy(list[i]);
            }
        }
        list.Clear();
    }

    private static Sprite MakeRectSprite(Color c)
    {
        Texture2D tex = new Texture2D(8, 8, TextureFormat.ARGB32, false);
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
    }

    private static Sprite MakeCircleSprite(Color c)
    {
        int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float r = size / 2f - 1f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool inCircle = Vector2.Distance(new Vector2(x, y), center) <= r;
                tex.SetPixel(x, y, inCircle ? c : new Color(0f, 0f, 0f, 0f));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
