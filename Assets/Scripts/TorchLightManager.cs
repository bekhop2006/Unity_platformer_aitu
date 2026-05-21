using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Registers wall torches and toggles their night glow.
/// </summary>
public class TorchLightManager : MonoBehaviour
{
    readonly List<TorchNightGlow> torchGlows = new List<TorchNightGlow>();

    /// <summary>
    /// Finds all torch prefab instances and prepares glow components.
    /// </summary>
    public void RegisterTorches()
    {
        torchGlows.Clear();

        var environmentRoot = GameObject.Find("Enviroment-Objects");
        if (environmentRoot != null)
            CollectTorchesRecursive(environmentRoot.transform);

        CollectTorchesInScene();
    }

    /// <summary>
    /// Turns torch halos on for night and off for day; re-scans if torches were missing.
    /// </summary>
    public void SetNightMode(bool isNight)
    {
        if (torchGlows.Count == 0)
            RegisterTorches();

        for (int i = torchGlows.Count - 1; i >= 0; i--)
        {
            if (torchGlows[i] == null)
            {
                torchGlows.RemoveAt(i);
                continue;
            }

            torchGlows[i].SetLit(isNight);
        }
    }

    /// <summary>
    /// Walks the environment hierarchy and registers every torch by name.
    /// </summary>
    void CollectTorchesRecursive(Transform parent)
    {
        foreach (Transform child in parent)
        {
            if (IsLightSource(child))
                RegisterTorch(child);

            CollectTorchesRecursive(child);
        }
    }

    /// <summary>
    /// Fallback scan for torches anywhere in the loaded scene.
    /// </summary>
    void CollectTorchesInScene()
    {
#if UNITY_2023_1_OR_NEWER
        var transforms = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
        var transforms = Object.FindObjectsOfType<Transform>(true);
#endif
        foreach (var transform in transforms)
        {
            if (!transform.gameObject.scene.IsValid())
                continue;

            if (IsLightSource(transform))
                RegisterTorch(transform);
        }
    }

    /// <summary>
    /// Returns true for wall torches and floor candles that should glow at night.
    /// </summary>
    static bool IsLightSource(Transform transform)
    {
        return transform.name.StartsWith("Torches-Animated")
            || transform.name.StartsWith("Candle-Animated");
    }

    /// <summary>
    /// Adds a torch to the list once and ensures it has a glow component.
    /// </summary>
    void RegisterTorch(Transform torchTransform)
    {
        var glow = torchTransform.GetComponent<TorchNightGlow>();
        if (glow == null)
            glow = torchTransform.gameObject.AddComponent<TorchNightGlow>();

        if (!torchGlows.Contains(glow))
            torchGlows.Add(glow);
    }
}
