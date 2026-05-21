using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Switches day/night visuals. Floor/platforms stay orange in both modes.
/// </summary>
public class DayNightController : MonoBehaviour
{
    public const string PrefsKey = "DayNightMode";

    public static readonly Color FloorOrange = new Color(0.95f, 0.48f, 0.12f, 1f);

    static readonly Color DaySky = new Color(0.45f, 0.62f, 0.88f, 0f);
    static readonly Color NightSky = new Color(0.06f, 0.09f, 0.2f, 0f);
    static readonly Color DayBackgroundTint = Color.white;
    static readonly Color NightBackgroundTint = new Color(0.38f, 0.4f, 0.48f, 1f);

    Camera mainCamera;
    Tilemap backgroundTilemap;
    Tilemap midgroundTilemap;
    Tilemap foregroundTilemap;

    bool isNight;
    TorchLightManager torchLightManager;

    /// <summary>
    /// True when night mode is active.
    /// </summary>
    public bool IsNight => isNight;

    void Awake()
    {
        torchLightManager = GetComponent<TorchLightManager>();
        if (torchLightManager == null)
            torchLightManager = gameObject.AddComponent<TorchLightManager>();

        CacheSceneReferences();
        isNight = PlayerPrefs.GetInt(PrefsKey, 0) == 1;
    }

    void Start()
    {
        if (torchLightManager != null)
            torchLightManager.RegisterTorches();

        ApplyCurrentMode();
    }

    /// <summary>
    /// Finds camera and tilemaps used for environment tinting.
    /// </summary>
    void CacheSceneReferences()
    {
        mainCamera = Camera.main;

        var background = GameObject.Find("Background");
        if (background != null)
            backgroundTilemap = background.GetComponent<Tilemap>();

        var midground = GameObject.Find("Midground");
        if (midground != null)
            midgroundTilemap = midground.GetComponent<Tilemap>();

        var foreground = GameObject.Find("Foreground");
        if (foreground != null)
            foregroundTilemap = foreground.GetComponent<Tilemap>();
    }

    /// <summary>
    /// Enables bright day lighting and keeps the floor orange.
    /// </summary>
    public void SetDay()
    {
        isNight = false;
        PlayerPrefs.SetInt(PrefsKey, 0);
        PlayerPrefs.Save();
        ApplyCurrentMode();
    }

    /// <summary>
    /// Enables dark night lighting while keeping the same orange floor.
    /// </summary>
    public void SetNight()
    {
        isNight = true;
        PlayerPrefs.SetInt(PrefsKey, 1);
        PlayerPrefs.Save();
        ApplyCurrentMode();
    }

    /// <summary>
    /// Applies sky, background, and floor colors for the active mode.
    /// </summary>
    void ApplyCurrentMode()
    {
        if (mainCamera != null)
            mainCamera.backgroundColor = isNight ? NightSky : DaySky;

        if (backgroundTilemap != null)
            backgroundTilemap.color = isNight ? NightBackgroundTint : DayBackgroundTint;

        if (midgroundTilemap != null)
            midgroundTilemap.color = FloorOrange;

        if (foregroundTilemap != null)
            foregroundTilemap.color = FloorOrange;

        if (torchLightManager != null)
            torchLightManager.SetNightMode(isNight);
    }
}
