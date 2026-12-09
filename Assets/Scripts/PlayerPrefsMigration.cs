#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public static class PlayerPrefsMigration
{
    private const string Company = "Mehmet Zahid Kaya";
    private const string OldProduct = "Haf\u0131za Oyunu";
    private const string NewProduct = "MemoryMZ";

    private const string MigrationKey =
        "MemoryMZ_PlayerPrefsMigration_v1";

    private static readonly IntPtr HKEY_CURRENT_USER =
        new IntPtr(unchecked((int)0x80000001));

    private const int KEY_QUERY_VALUE = 0x0001;
    private const int ERROR_FILE_NOT_FOUND = 2;
    private const int ERROR_NO_MORE_ITEMS = 259;

    private const uint REG_SZ = 1;
    private const uint REG_BINARY = 3;
    private const uint REG_DWORD = 4;

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode,
        ExactSpelling = true)]
    private static extern int RegOpenKeyExW(
        IntPtr hKey,
        string subKey,
        uint options,
        int access,
        out IntPtr result);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode,
        ExactSpelling = true)]
    private static extern int RegEnumValueW(
        IntPtr hKey,
        uint index,
        StringBuilder valueName,
        ref uint nameLength,
        IntPtr reserved,
        IntPtr type,
        IntPtr data,
        IntPtr dataLength);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode,
        ExactSpelling = true)]
    private static extern int RegQueryValueExW(
        IntPtr hKey,
        string valueName,
        IntPtr reserved,
        out uint type,
        [Out] byte[] data,
        ref uint dataLength);

    [DllImport("advapi32.dll", ExactSpelling = true)]
    private static extern int RegCloseKey(IntPtr hKey);

    private static readonly HashSet<string> FloatKeys =
        new HashSet<string>(StringComparer.Ordinal)
    {
        "MasterVolume",
        "MusicVolume",
        "SfxVolume"
    };

    private static readonly HashSet<string> IntKeys =
        new HashSet<string>(StringComparer.Ordinal)
    {
        "CardTheme",
        "VisualTheme",
        "IsMuted",
        "TooltipsEnabled",
        "Fullscreen",
        "ShowCardsAtStart",
        "Language",
        "ShowFpsCounter",
        "FpsCounterCorner",
        "FrameRateLimit_Windows",
        "FrameRateLimit_Android",
        "LastPlayedGameMode",
        "LastPlayedDifficultyIndex",
        "A4TutorialCompleted",
        "HideLockedAchievementDescriptions"
    };

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void Migrate()
    {
        if (Application.productName != NewProduct ||
            Application.companyName != Company)
            return;

        if (PlayerPrefs.GetInt(MigrationKey, 0) == 1)
            return;

        string path;

#if UNITY_EDITOR_WIN
        path = @"Software\Unity\UnityEditor\" +
               Company + "\\" + OldProduct;
#else
        path = @"Software\" +
               Company + "\\" + OldProduct;
#endif

        try
        {
            var pending = ReadOldPreferences(path);
            int imported = 0;

            foreach (var entry in pending)
            {
                if (PlayerPrefs.HasKey(entry.Key))
                    continue;

                if (entry.Value is float floatValue)
                    PlayerPrefs.SetFloat(entry.Key, floatValue);
                else if (entry.Value is int intValue)
                    PlayerPrefs.SetInt(entry.Key, intValue);
                else if (entry.Value is string stringValue)
                    PlayerPrefs.SetString(entry.Key, stringValue);

                imported++;
            }

            PlayerPrefs.Save();

            PlayerPrefs.SetInt(MigrationKey, 1);
            PlayerPrefs.Save();

            Debug.Log(
                "[MemoryMZ Migration] Completed. " +
                "Imported entries: " + imported);
        }
        catch (Exception exception)
        {
            PlayerPrefs.DeleteKey(MigrationKey);

            Debug.LogWarning(
                "[MemoryMZ Migration] Failed: " +
                exception.Message);
        }
    }

    private static Dictionary<string, object>
        ReadOldPreferences(string path)
    {
        var pending = new Dictionary<string, object>(
            StringComparer.Ordinal);

        int result = RegOpenKeyExW(
            HKEY_CURRENT_USER,
            path,
            0,
            KEY_QUERY_VALUE,
            out IntPtr handle);

        if (result == ERROR_FILE_NOT_FOUND)
            return pending;

        CheckResult(result, "Open registry");

        try
        {
            for (uint index = 0; ; index++)
            {
                var name = new StringBuilder(16384);
                uint length = (uint)name.Capacity;

                result = RegEnumValueW(
                    handle, index, name, ref length,
                    IntPtr.Zero, IntPtr.Zero,
                    IntPtr.Zero, IntPtr.Zero);

                if (result == ERROR_NO_MORE_ITEMS)
                    break;

                CheckResult(result, "Enumerate registry");

                string registryName = name.ToString();
                string key = GetLogicalKey(registryName);

                if (string.IsNullOrEmpty(key) ||
                    PlayerPrefs.HasKey(key))
                    continue;

                bool isDate =
                    key.StartsWith("Achievement_",
                        StringComparison.Ordinal) &&
                    key.EndsWith("_UnlockDate",
                        StringComparison.Ordinal);

                bool isFloat = FloatKeys.Contains(key);

                bool isInt = IntKeys.Contains(key) ||
                    key.StartsWith("BestScore_",
                        StringComparison.Ordinal) ||
                    key.StartsWith("Achievement_",
                        StringComparison.Ordinal) ||
                    key.StartsWith("Progress_",
                        StringComparison.Ordinal);

                if (!isDate && !isFloat && !isInt)
                    continue;

                byte[] data = ReadValue(
                    handle, registryName, out uint type);

                if (isDate && type == REG_BINARY)
                {
                    pending[key] = Encoding.UTF8
                        .GetString(data).TrimEnd('\0');
                }
                else if (isDate && type == REG_SZ)
                {
                    pending[key] = Encoding.Unicode
                        .GetString(data).TrimEnd('\0');
                }
                else if (isFloat && type == REG_DWORD &&
                         data.Length == 8)
                {
                    double value = BitConverter.ToDouble(data, 0);

                    if (double.IsNaN(value) ||
                        double.IsInfinity(value) ||
                        value < 0d || value > 1d)
                    {
                        throw new InvalidOperationException(
                            "Invalid volume value: " + key);
                    }

                    pending[key] = (float)value;
                }
                else if (!isDate && type == REG_DWORD &&
                         data.Length == 4)
                {
                    if (isFloat)
                        pending[key] =
                            BitConverter.ToSingle(data, 0);
                    else
                        pending[key] =
                            BitConverter.ToInt32(data, 0);
                }
                else
                {
                    throw new InvalidOperationException(
                        "Unexpected value type: " + key + " | Registry type: " + type + " | Bytes: " + data.Length);
                }
            }
        }
        finally
        {
            RegCloseKey(handle);
        }

        return pending;
    }

    private static byte[] ReadValue(
        IntPtr handle, string name, out uint type)
    {
        uint size = 0;

        CheckResult(
            RegQueryValueExW(
                handle, name, IntPtr.Zero,
                out type, null, ref size),
            "Read value size");

        if (size > 65536)
            throw new InvalidOperationException(
                "Registry value is too large.");

        byte[] data = new byte[(int)size];

        CheckResult(
            RegQueryValueExW(
                handle, name, IntPtr.Zero,
                out type, data, ref size),
            "Read value data");

        if (size != data.Length)
            Array.Resize(ref data, (int)size);

        return data;
    }

    private static void CheckResult(int result, string operation)
    {
        if (result != 0)
            throw new InvalidOperationException(
                operation + " failed. Win32 error: " + result);
    }

    private static string GetLogicalKey(string registryName)
    {
        int index = registryName.LastIndexOf(
            "_h", StringComparison.Ordinal);

        if (index <= 0)
            return null;

        if (!uint.TryParse(
            registryName.Substring(index + 2), out _))
            return null;

        return registryName.Substring(0, index);
    }
}

#endif