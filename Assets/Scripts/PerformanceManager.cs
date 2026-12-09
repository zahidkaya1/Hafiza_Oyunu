using System.Collections.Generic;
using UnityEngine;

/// <summary>Platform-specific frame-rate preference, independent of other settings.</summary>
public static class PerformanceManager
{
    private const string WindowsKey = "FrameRateLimit_Windows";
    private const string AndroidKey = "FrameRateLimit_Android";
    private const int WindowsTargetFrameRate = 60;
    private const int AndroidTargetFrameRate = 30;
    private static readonly int[] WindowsOptions = { 30, 60, 120, 144, 240, -1 };
    private static readonly int[] AndroidOptions = { 30, 60, 90, 120 };

    public enum FpsCorner { TopLeft, TopRight, BottomLeft, BottomRight }
    private const string ShowFpsKey = "ShowFpsCounter";
    private const string FpsCornerKey = "FpsCounterCorner";

    public static bool ShowFps => PlayerPrefs.GetInt(ShowFpsKey, 0) == 1;
    public static FpsCorner CounterCorner
    {
        get
        {
            int value = PlayerPrefs.GetInt(FpsCornerKey, (int)FpsCorner.TopRight);
            return value >= 0 && value <= (int)FpsCorner.BottomRight
                ? (FpsCorner)value : FpsCorner.TopRight;
        }
    }

    public static void SetShowFps(bool show)
    {
        PlayerPrefs.SetInt(ShowFpsKey, show ? 1 : 0);
        PlayerPrefs.Save();
        FPSCounter.ApplyPreferences();
    }

    public static void SetCounterCorner(FpsCorner corner)
    {
        if (!System.Enum.IsDefined(typeof(FpsCorner), corner)) return;
        PlayerPrefs.SetInt(FpsCornerKey, (int)corner);
        PlayerPrefs.Save();
        FPSCounter.ApplyPreferences();
    }

    public static void ResetPreferences()
    {
        PlayerPrefs.DeleteKey(WindowsKey);
        PlayerPrefs.DeleteKey(AndroidKey);
        PlayerPrefs.DeleteKey(ShowFpsKey);
        PlayerPrefs.DeleteKey(FpsCornerKey);
        PlayerPrefs.Save();
        ApplySavedFrameRate();
        FPSCounter.ApplyPreferences();
    }

    public static bool IsAndroid => Application.platform == RuntimePlatform.Android;
    private static bool editorPhonePreview;
    private static bool UseAndroidOptions => IsAndroid || (Application.isEditor && editorPhonePreview);
    private static string PreferenceKey => UseAndroidOptions ? AndroidKey : WindowsKey;
    private static int DefaultTarget => UseAndroidOptions ? AndroidTargetFrameRate : WindowsTargetFrameRate;

    // Only the Editor may simulate the phone settings profile. Keep the real
    // platform check for runtime behavior and Android display-rate filtering.
    public static bool SetEditorPhonePreview(bool phone)
    {
        if (!Application.isEditor || editorPhonePreview == phone) return false;
        editorPhonePreview = phone;
        ApplySavedFrameRate();
        return true;
    }

    // The active refresh rate is not a list of all display modes supported by the device.
    // Always retain the low-power default, and offer higher targets that divide it evenly.
    public static int[] GetFrameRateOptions()
    {
        if (!UseAndroidOptions) return (int[])WindowsOptions.Clone();
        // A desktop monitor's refresh rate is not the simulated phone's rate.
        if (Application.isEditor && editorPhonePreview) return (int[])AndroidOptions.Clone();
        double refresh = Screen.currentResolution.refreshRateRatio.value;
        int hz = double.IsNaN(refresh) || double.IsInfinity(refresh) || refresh <= 0
            ? 60 : Mathf.RoundToInt((float)refresh);
        var options = new List<int>(AndroidOptions.Length) { AndroidTargetFrameRate };
        foreach (int fps in AndroidOptions)
        {
            if (fps > AndroidTargetFrameRate && fps <= hz && hz % fps == 0)
                options.Add(fps);
        }
        return options.ToArray();
    }

    public static int SelectedFrameRate
    {
        get
        {
            int saved = PlayerPrefs.GetInt(PreferenceKey, DefaultTarget);
            return System.Array.IndexOf(GetFrameRateOptions(), saved) >= 0 ? saved : DefaultTarget;
        }
    }

    public static bool SetFrameRate(int target)
    {
        if (System.Array.IndexOf(GetFrameRateOptions(), target) < 0) return false;
        PlayerPrefs.SetInt(PreferenceKey, target);
        PlayerPrefs.Save();
        ApplySavedFrameRate();
        return true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplyPerformanceSettings()
    {
        // Reset even when entering Play Mode with domain reload disabled.
        editorPhonePreview = false;
        // Apply the saved target in Editor Play Mode as well as supported players.
        if (!Application.isEditor && Application.platform != RuntimePlatform.WindowsPlayer && !IsAndroid) return;
        if (!Application.isEditor) Application.runInBackground = false;
        ApplySavedFrameRate();
    }

    public static void ApplySavedFrameRate()
    {
        if (!Application.isPlaying) return;
        if (!Application.isEditor && Application.platform != RuntimePlatform.WindowsPlayer && !IsAndroid) return;
        if (!IsAndroid) QualitySettings.vSyncCount = 0;
        int target = SelectedFrameRate;
        if (Application.targetFrameRate != target)
            Application.targetFrameRate = target;
        if (Debug.isDebugBuild)
            Debug.Log($"[Hafiza] Performance: {Application.platform}, target FPS={target}, vSyncCount={QualitySettings.vSyncCount}");
    }
}
