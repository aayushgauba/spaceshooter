using UnityEngine;
using UnityEngine.UI;

public class SpaceGameHUD : MonoBehaviour
{
    [SerializeField] private Text infoText;

    private void Awake()
    {
        if (infoText == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGo = new GameObject("HUDCanvas");
                canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGo.AddComponent<CanvasScaler>();
                canvasGo.AddComponent<GraphicRaycaster>();
            }

            GameObject textGo = new GameObject("HUDText");
            textGo.transform.SetParent(canvas.transform, false);
            infoText = textGo.AddComponent<Text>();
            infoText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            infoText.fontSize = 18;
            infoText.color = new Color(0.9f, 0.9f, 0.95f, 1f);
            infoText.alignment = TextAnchor.UpperLeft;
            RectTransform rt = infoText.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(16f, -16f);
            rt.sizeDelta = new Vector2(500f, 240f);
        }
    }

    private void Update()
    {
        if (SpaceGameController.Instance == null || infoText == null) return;

        SpaceGameController g = SpaceGameController.Instance;
        string alive = g.Alive ? "PLAY" : "GAME OVER";
        infoText.text =
            "SPACE ADVENTURE (Unity)\\n" +
            "State: " + alive + "\\n" +
            "Score: " + g.Score + "   Best: " + g.Best + "\\n" +
            "HP: " + Mathf.CeilToInt(g.HP) + " / " + Mathf.CeilToInt(g.MaxHP) + "\\n" +
            "Pos: " + g.PlayerPosition.x.ToString("0.00") + ", " + g.PlayerPosition.y.ToString("0.00") + "\\n" +
            "Mask: " + g.ActiveMask + "\\n" +
            "Ability: " + g.MaskActiveTimer.ToString("0.0") + "s   Cooldown: " + g.MaskCooldown.ToString("0.0") + "s";
    }
}
