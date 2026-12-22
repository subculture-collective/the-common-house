using System;
using UnityEngine;

namespace CommonHouse.Interface
{
    /// <summary>
    /// The player's options, kept in PlayerPrefs. Automated runs always use the defaults and never
    /// write, so they neither read nor change what a person has chosen on the same machine.
    /// </summary>
    public static class GameSettings
    {
        private const string Prefix = "common-house.";
        private static bool loaded;
        private static float sensitivity = 1f, volume = 0.8f, music = 0.7f, textScale = 1f;
        private static bool invertLook, instantText, fullscreen = true, alwaysShowWay;

        /// <summary>Raised after an option changes, so that sound, look, and text can follow at once.</summary>
        public static event Action Changed;

        public static bool Automated => Application.isBatchMode
            || string.Equals(Environment.GetEnvironmentVariable("COMMON_HOUSE_ENV"), "test", StringComparison.Ordinal);

        /// <summary>1 is the shipped look speed.</summary>
        public static float Sensitivity { get { Load(); return sensitivity; } set => Set(ref sensitivity, Mathf.Clamp(value, 0.2f, 3f), "sensitivity"); }
        public static float Volume { get { Load(); return volume; } set => Set(ref volume, Mathf.Clamp01(value), "volume"); }
        public static float Music { get { Load(); return music; } set => Set(ref music, Mathf.Clamp01(value), "music"); }
        public static float TextScale { get { Load(); return textScale; } set => Set(ref textScale, Mathf.Clamp(value, 1f, 1.5f), "text-scale"); }
        public static bool InvertLook { get { Load(); return invertLook; } set => Set(ref invertLook, value, "invert-look"); }
        /// <summary>Lines appear whole instead of a letter at a time.</summary>
        public static bool InstantText { get { Load(); return instantText; } set => Set(ref instantText, value, "instant-text"); }
        /// <summary>Keep the marker for the current goal on screen.</summary>
        public static bool AlwaysShowWay { get { Load(); return alwaysShowWay; } set => Set(ref alwaysShowWay, value, "always-show-way"); }

        public static bool Fullscreen
        {
            get { Load(); return fullscreen; }
            set
            {
                Set(ref fullscreen, value, "fullscreen");
                if (!Automated) ApplyScreen();
            }
        }

        /// <summary>Fills the desktop, or opens a 1280 by 720 window.</summary>
        public static void ApplyScreen()
        {
            if (Fullscreen) Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }

        private static void Load()
        {
            if (loaded) return;
            loaded = true;
            if (Automated) return;
            sensitivity = PlayerPrefs.GetFloat(Prefix + "sensitivity", sensitivity);
            volume = PlayerPrefs.GetFloat(Prefix + "volume", volume);
            music = PlayerPrefs.GetFloat(Prefix + "music", music);
            textScale = PlayerPrefs.GetFloat(Prefix + "text-scale", textScale);
            invertLook = PlayerPrefs.GetInt(Prefix + "invert-look", 0) == 1;
            instantText = PlayerPrefs.GetInt(Prefix + "instant-text", 0) == 1;
            alwaysShowWay = PlayerPrefs.GetInt(Prefix + "always-show-way", 0) == 1;
            fullscreen = PlayerPrefs.GetInt(Prefix + "fullscreen", 1) == 1;
        }

        private static void Set(ref float field, float value, string key)
        {
            Load();
            if (Mathf.Approximately(field, value)) return;
            field = value;
            if (!Automated) PlayerPrefs.SetFloat(Prefix + key, value);
            Changed?.Invoke();
        }

        private static void Set(ref bool field, bool value, string key)
        {
            Load();
            if (field == value) return;
            field = value;
            if (!Automated) PlayerPrefs.SetInt(Prefix + key, value ? 1 : 0);
            Changed?.Invoke();
        }
    }
}
