using UnityEngine;

/// <summary>
/// Soft light halo around a wall torch, visible only at night.
/// </summary>
public class TorchNightGlow : MonoBehaviour
{
    const int MinGlowSortingOrder = 4;

    static Sprite sharedGlowSprite;

    static readonly Color InnerGlowColor = new Color(1f, 0.7f, 0.32f, 0.32f);
    static readonly Color OuterGlowColor = new Color(1f, 0.55f, 0.2f, 0.18f);
    static readonly Color AmbientGlowColor = new Color(1f, 0.45f, 0.12f, 0.1f);
    static readonly Color NightTorchTint = new Color(1f, 0.85f, 0.65f, 1f);
    static readonly Color DayTorchTint = Color.white;

    SpriteRenderer torchRenderer;
    SpriteRenderer innerGlowRenderer;
    SpriteRenderer outerGlowRenderer;
    SpriteRenderer ambientGlowRenderer;
    Color innerGlowBase;
    float flickerSeed;
    bool isLit;

    /// <summary>
    /// Builds glow sprites and caches the torch renderer.
    /// </summary>
    void Awake()
    {
        torchRenderer = GetComponent<SpriteRenderer>();
        flickerSeed = Random.Range(0f, 100f);
        CreateGlowLayers();
        SetLit(false);
    }

    /// <summary>
    /// Enables or disables torch glow and slightly warms the flame sprite at night.
    /// </summary>
    public void SetLit(bool lit)
    {
        isLit = lit;

        if (innerGlowRenderer != null)
            innerGlowRenderer.enabled = lit;

        if (outerGlowRenderer != null)
            outerGlowRenderer.enabled = lit;

        if (ambientGlowRenderer != null)
            ambientGlowRenderer.enabled = lit;

        if (torchRenderer != null)
            torchRenderer.color = lit ? NightTorchTint : DayTorchTint;
    }

    /// <summary>
    /// Subtle flame flicker while the torch is lit.
    /// </summary>
    void Update()
    {
        if (!isLit || innerGlowRenderer == null)
            return;

        float flicker = 0.92f + Mathf.PerlinNoise(Time.time * 5f, flickerSeed) * 0.1f;
        innerGlowRenderer.color = innerGlowBase * flicker;
    }

    /// <summary>
    /// Creates soft glow layers around the torch (normal alpha blend, not additive).
    /// </summary>
    void CreateGlowLayers()
    {
        var sprite = GetGlowSprite();
        bool isCandle = gameObject.name.StartsWith("Candle-Animated");
        float ambientScale = isCandle ? 3f : 3.6f;
        float outerScale = isCandle ? 2.2f : 2.6f;
        float innerScale = isCandle ? 1.4f : 1.7f;

        int torchOrder = torchRenderer != null ? torchRenderer.sortingOrder : 0;
        int centerOrder = Mathf.Max(torchOrder, MinGlowSortingOrder);

        ambientGlowRenderer = CreateGlowChild("AmbientGlow", sprite, AmbientGlowColor, centerOrder - 2, ambientScale);
        outerGlowRenderer = CreateGlowChild("OuterGlow", sprite, OuterGlowColor, centerOrder - 1, outerScale);
        innerGlowRenderer = CreateGlowChild("InnerGlow", sprite, InnerGlowColor, centerOrder, innerScale);
        innerGlowBase = InnerGlowColor;
    }

    /// <summary>
    /// Spawns one glow layer as a child of this torch.
    /// </summary>
    SpriteRenderer CreateGlowChild(string name, Sprite sprite, Color color, int sortingOrder, float scale)
    {
        var glowObject = new GameObject(name);
        glowObject.transform.SetParent(transform, false);
        glowObject.transform.localPosition = new Vector3(0f, 0.08f, 0f);
        glowObject.transform.localScale = Vector3.one * scale;

        var renderer = glowObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        renderer.sortingLayerID = torchRenderer != null ? torchRenderer.sortingLayerID : 0;
        renderer.enabled = false;
        return renderer;
    }

    /// <summary>
    /// Returns a soft radial sprite shared by all torches.
    /// </summary>
    static Sprite GetGlowSprite()
    {
        if (sharedGlowSprite != null)
            return sharedGlowSprite;

        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        float center = (size - 1) * 0.5f;
        float radius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / radius;
                float alpha = Mathf.Clamp01(1f - dist);
                alpha = alpha * alpha * alpha * alpha;
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        sharedGlowSprite = Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size);
        return sharedGlowSprite;
    }
}
