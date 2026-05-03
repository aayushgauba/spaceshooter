using UnityEngine;

public class SpaceGameBootstrap : MonoBehaviour
{
    private void Awake()
    {
        CleanupLegacyScene();

        if (FindObjectOfType<SpaceGameController>() == null)
        {
            GameObject go = new GameObject("SpaceGameController");
            go.AddComponent<SpaceGameController>();
        }

        if (FindObjectOfType<SpaceGameHUD>() == null)
        {
            GameObject go = new GameObject("SpaceGameHUD");
            go.AddComponent<SpaceGameHUD>();
        }
    }

    private static void CleanupLegacyScene()
    {
        string[] legacyObjectNames =
        {
            "Whale",
            "BubbleSpawner",
            "GameManager",
            "GameOverPanel",
            "RestartButton",
            "ScoreText",
            "FinalScoreText",
            "Life_1",
            "Life_2",
            "Life_3",
            "Life_4",
            "Life_5"
        };

        for (int i = 0; i < legacyObjectNames.Length; i++)
        {
            GameObject go = GameObject.Find(legacyObjectNames[i]);
            if (go != null)
            {
                Object.Destroy(go);
            }
        }

        // Remove runtime whale spawner if still present.
        RuntimeWhaleSpawner legacySpawner = Object.FindObjectOfType<RuntimeWhaleSpawner>();
        if (legacySpawner != null)
        {
            Object.Destroy(legacySpawner.gameObject);
        }

        // Remove any remaining legacy gameplay components regardless of object names.
        GameManager[] managers = Object.FindObjectsOfType<GameManager>(true);
        for (int i = 0; i < managers.Length; i++)
        {
            Object.Destroy(managers[i].gameObject);
        }

        BubbleSpawner[] spawners = Object.FindObjectsOfType<BubbleSpawner>(true);
        for (int i = 0; i < spawners.Length; i++)
        {
            Object.Destroy(spawners[i].gameObject);
        }

        MountainScroller[] mountains = Object.FindObjectsOfType<MountainScroller>(true);
        for (int i = 0; i < mountains.Length; i++)
        {
            Object.Destroy(mountains[i].gameObject);
        }

        PlayerController[] players = Object.FindObjectsOfType<PlayerController>(true);
        for (int i = 0; i < players.Length; i++)
        {
            Object.Destroy(players[i].gameObject);
        }
    }
}
