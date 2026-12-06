using System;
using System.Collections.Generic;
using System.IO;
using Assets.Scripts.Game.Settings;
using Assets.Scripts.Game.UI;
using Assets.Scripts.Game.UI.Subtitles;
using Assets.Scripts.Graphics;
using BepInEx;
using BepInEx.Logging;
using Core.Services;
using HarmonyLib;
using Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

namespace Pathologic3KoreanFont
{
    [BepInPlugin("com.pathologic3.koreanfont", "Pathologic 3 Korean Font", "1.2.0")]
    public class KoreanFontPlugin : BaseUnityPlugin
    {
        private static ManualLogSource Log;
        private static TMP_FontAsset _koreanFont;
        private static Font _osFont;
        private static bool _initialized;
        private static readonly HashSet<int> _patchedFontIds = new HashSet<int>();
        private static readonly HashSet<string> _loggedShaders = new HashSet<string>();

        private void Awake()
        {
            Log = base.Logger;
            Log.LogInfo("Pathologic 3 Korean Font Plugin 1.2.0 initializing...");
            Harmony.CreateAndPatchAll(typeof(KoreanFontPlugin), null);
            SceneManager.sceneLoaded += OnSceneLoaded;
            Log.LogInfo("Harmony patches applied (ProjectedText TMP_SubMeshUI fix + VideoWindow dual EN/RU subtitle sync).");
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureKoreanFont();
            InjectIntoAllLoadedFonts();
        }

        private static void EnsureKoreanFont()
        {
            if (_koreanFont != null) return;
            if (_initialized) return;
            _initialized = true;

            try
            {
                string[] paths = new string[]
                {
                    Path.Combine(Paths.PluginPath, "KoreanFont", "korean.ttf"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "malgun.ttf"),
                    @"C:\Windows\Fonts\malgun.ttf"
                };

                foreach (string p in paths)
                {
                    if (File.Exists(p))
                    {
                        _osFont = new Font(p);
                        Log.LogInfo("Loaded TTF font from: " + p);
                        break;
                    }
                }

                if (_osFont == null)
                {
                    _osFont = Font.CreateDynamicFontFromOSFont("Malgun Gothic", 36);
                    Log.LogInfo("Loaded OS dynamic font: Malgun Gothic");
                }

                if (_osFont == null)
                {
                    Log.LogError("Failed to load any Korean font!");
                    return;
                }

                _osFont.hideFlags = HideFlags.DontUnloadUnusedAsset;
                UnityEngine.Object.DontDestroyOnLoad(_osFont);

                _koreanFont = TMP_FontAsset.CreateFontAsset(
                    _osFont,
                    44,
                    4,
                    GlyphRenderMode.SDFAA,
                    2048,
                    2048,
                    AtlasPopulationMode.Dynamic,
                    true);

                if (_koreanFont == null)
                {
                    Log.LogError("TMP_FontAsset.CreateFontAsset returned null!");
                    return;
                }

                _koreanFont.name = "KoreanFallback_TMP";
                _koreanFont.hideFlags = HideFlags.DontUnloadUnusedAsset;
                UnityEngine.Object.DontDestroyOnLoad(_koreanFont);

                if (_koreanFont.material != null)
                {
                    _koreanFont.material.hideFlags = HideFlags.DontUnloadUnusedAsset;
                }

                if (TMP_Settings.fallbackFontAssets == null)
                {
                    TMP_Settings.fallbackFontAssets = new List<TMP_FontAsset>();
                }
                if (!TMP_Settings.fallbackFontAssets.Contains(_koreanFont))
                {
                    TMP_Settings.fallbackFontAssets.Add(_koreanFont);
                }

                Log.LogInfo("Created TMP_FontAsset 'KoreanFallback_TMP' and registered in TMP_Settings.fallbackFontAssets.");
                InjectIntoAllLoadedFonts();
            }
            catch (Exception ex)
            {
                Log.LogError("Error creating Korean TMP_FontAsset: " + ex);
            }
        }

        private static void InjectFallback(TMP_FontAsset fontAsset)
        {
            if (_koreanFont == null || fontAsset == null || fontAsset == _koreanFont) return;

            int id = fontAsset.GetInstanceID();
            if (_patchedFontIds.Contains(id)) return;
            _patchedFontIds.Add(id);

            if (fontAsset.fallbackFontAssetTable == null)
            {
                fontAsset.fallbackFontAssetTable = new List<TMP_FontAsset>();
            }
            if (!fontAsset.fallbackFontAssetTable.Contains(_koreanFont))
            {
                fontAsset.fallbackFontAssetTable.Add(_koreanFont);
            }
        }

        private static void InjectIntoAllLoadedFonts()
        {
            if (_koreanFont == null) return;
            TMP_FontAsset[] allFonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
            for (int i = 0; i < allFonts.Length; i++)
            {
                InjectFallback(allFonts[i]);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(TextMeshProUGUI), "OnEnable")]
        private static void Postfix_TMP_UGUI_OnEnable(TMP_Text __instance)
        {
            EnsureKoreanFont();
            if (__instance != null && __instance.font != null)
            {
                InjectFallback(__instance.font);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(TextMeshPro), "OnEnable")]
        private static void Postfix_TMP_3D_OnEnable(TMP_Text __instance)
        {
            EnsureKoreanFont();
            if (__instance != null && __instance.font != null)
            {
                InjectFallback(__instance.font);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(TMP_FontAsset), "ReadFontAssetDefinition")]
        private static void Postfix_TMP_FontAsset_Read(TMP_FontAsset __instance)
        {
            EnsureKoreanFont();
            InjectFallback(__instance);
        }

        // FIX 1: Propagate parent TextMeshProProjectedTextDataSetupperUGUI.GetModifiedMaterial to child TMP_SubMeshUI
        [HarmonyPostfix]
        [HarmonyPatch(typeof(TMP_SubMeshUI), "get_materialForRendering")]
        private static void Postfix_TMP_SubMeshUI_GetMaterialForRendering(TMP_SubMeshUI __instance, ref Material __result)
        {
            if (__instance == null || __result == null) return;
            TMP_Text parent = __instance.textComponent;
            if (parent == null) return;
            TextMeshProProjectedTextDataSetupperUGUI setupper = parent.GetComponent<TextMeshProProjectedTextDataSetupperUGUI>();
            if (setupper != null && setupper.enabled)
            {
                __result = setupper.GetModifiedMaterial(__result);
            }
        }

        // FIX 2: Propagate Revalidate() material dirtying to child TMP_SubMeshUI objects every frame (zero-GC)
        [HarmonyPostfix]
        [HarmonyPatch(typeof(TextMeshProProjectedTextDataSetupperUGUI), "Revalidate")]
        private static void Postfix_ProjectedUGUI_Revalidate(TextMeshProProjectedTextDataSetupperUGUI __instance)
        {
            if (__instance == null) return;
            Transform tr = __instance.transform;
            int childCount = tr.childCount;
            for (int i = 0; i < childCount; i++)
            {
                TMP_SubMeshUI sub = tr.GetChild(i).GetComponent<TMP_SubMeshUI>();
                if (sub != null)
                {
                    sub.SetMaterialDirty();
                }
            }
        }

        // FIX 3: Safety net preserving custom ProjectedText shaders on fallback materials
        [HarmonyPostfix]
        [HarmonyPatch(typeof(TMP_MaterialManager), "GetFallbackMaterial", new Type[] { typeof(Material), typeof(Material) })]
        private static void Postfix_GetFallbackMaterial(Material sourceMaterial, Material targetMaterial, ref Material __result)
        {
            if (sourceMaterial == null || targetMaterial == null || __result == null) return;
            if (__result.shader != sourceMaterial.shader &&
                sourceMaterial.HasProperty(ShaderUtilities.ID_MainTex) &&
                (sourceMaterial.HasProperty("_FX_TotalAlpha") || sourceMaterial.HasProperty("_MaxProjectedDistance")))
            {
                Texture targetTex = targetMaterial.GetTexture(ShaderUtilities.ID_MainTex);
                __result.shader = sourceMaterial.shader;
                __result.CopyPropertiesFromMaterial(sourceMaterial);
                if (targetTex != null)
                {
                    __result.SetTexture(ShaderUtilities.ID_MainTex, targetTex);
                }
                if (sourceMaterial.HasProperty(ShaderUtilities.ID_GradientScale) && targetMaterial.HasProperty(ShaderUtilities.ID_GradientScale))
                {
                    __result.SetFloat(ShaderUtilities.ID_GradientScale, targetMaterial.GetFloat(ShaderUtilities.ID_GradientScale));
                }
                if (sourceMaterial.HasProperty(ShaderUtilities.ID_TextureWidth) && targetMaterial.HasProperty(ShaderUtilities.ID_TextureWidth))
                {
                    __result.SetFloat(ShaderUtilities.ID_TextureWidth, targetMaterial.GetFloat(ShaderUtilities.ID_TextureWidth));
                }
                if (sourceMaterial.HasProperty(ShaderUtilities.ID_TextureHeight) && targetMaterial.HasProperty(ShaderUtilities.ID_TextureHeight))
                {
                    __result.SetFloat(ShaderUtilities.ID_TextureHeight, targetMaterial.GetFloat(ShaderUtilities.ID_TextureHeight));
                }
                string sName = sourceMaterial.shader != null ? sourceMaterial.shader.name : "unknown";
                if (_loggedShaders.Add(sName) && Log != null)
                {
                    Log.LogInfo("Preserved custom projected shader on fallback material: " + sName);
                }
            }
        }

        // FIX 4: VideoWindow.ComputeSubtitles uses CurrentLanguage instead of CurrentReplicas (voice language).
        // Resolve using CurrentReplicas (English / Russian) first so both EN and RU voiceovers get exact-sync Korean subtitles!
        [HarmonyPrefix]
        [HarmonyPatch(typeof(VideoWindow), "ComputeSubtitles")]
        private static bool Prefix_VideoWindow_ComputeSubtitles(
            string clipName,
            TMP_Text ___subtitles,
            List<SubtitleItem> ___items)
        {
            try
            {
                if (___subtitles != null) ___subtitles.text = "";
                if (___items != null) ___items.Clear();

                if (!OtherGameSettings.Instance.ShowSubtitles.Value)
                {
                    return false;
                }

                LocalizationService loc = ServiceInstance<LocalizationService>.Instance;
                if (loc == null || string.IsNullOrEmpty(clipName))
                {
                    return false;
                }

                string voiceLang = loc.CurrentReplicas.ToString();
                string textLang = loc.CurrentLanguage.ToString();

                string[] candidateKeys = new string[]
                {
                    "{Videos." + voiceLang + "." + clipName + ".Name}",
                    "{Videos." + textLang + "." + clipName + ".Name}",
                    "{Videos.English." + clipName + ".Name}",
                    "{Videos.Russian." + clipName + ".Name}",
                    "{Videos." + clipName + ".Name}"
                };

                string matchedKey = null;
                string rawText = null;
                for (int i = 0; i < candidateKeys.Length; i++)
                {
                    string k = candidateKeys[i];
                    string val = loc.GetText(k);
                    if (!string.IsNullOrEmpty(val) && val != k)
                    {
                        matchedKey = k;
                        rawText = val;
                        break;
                    }
                }

                if (rawText != null && ___items != null)
                {
                    SubtitleParser.Parse(rawText, ___items);
                    if (Log != null)
                    {
                        Log.LogInfo("VideoWindow subtitles loaded: " + matchedKey + " (voice=" + voiceLang + ", cues=" + ___items.Count + ")");
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                if (Log != null)
                {
                    Log.LogError("Prefix_VideoWindow_ComputeSubtitles error (falling back to original): " + ex);
                }
                return true;
            }
        }
    }
}
