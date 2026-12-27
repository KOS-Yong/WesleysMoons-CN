using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace V81MoonCatalogueSegments;

[BepInPlugin("local.v81.mooncataloguesegments", "V81 Moon Catalogue Segments", "0.0.7")]
public sealed class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log;

    internal static ConfigEntry<bool> EnabledEntry;

    // 原版固定星球名单；目录中其余星球视为 Wesley's Moons 星球。
    private static readonly HashSet<string> VanillaMoons = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Experimentation", "Assurance", "Vow", "Offense", "March", "Adamance",
        "Rend", "Dine", "Titan", "Artifice", "Embrion", "End"
    };

    private static readonly string[] CatalogueAnchors =
    {
        "欢迎查阅星球目录", "要让自动驾驶前往某颗星球", "exomoons catalogue", "To see the list of moons"
    };

    // 框架生成的灰色英文括注：<color=#A0A0A0>（English）</color>
    private static readonly Regex GreyEnglishTag = new Regex(
        "<color=#A0A0A0>\\s*（(?<en>[^）]+)）\\s*</color>",
        RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100.0));

    private static readonly Regex Parenthesis = new Regex(
        "[（(](?<content>[^（）()]*)[）)]",
        RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100.0));

    private const string WesleyHeader = "<color=#F2C14E><b>Wesley's Moons 星球</b></color>";
    private const string VanillaHeader = "<color=#9FB7C4><b>原版星球</b></color>";

    internal static class TmpTextSetPatch
    {
        [HarmonyPriority(-100)]
        [HarmonyPatch(typeof(TMP_Text), "set_text")]
        private static void Prefix(TMP_Text __instance, ref string value)
        {
            if (TrySegment(__instance, value, out string rewritten))
            {
                value = rewritten;
            }
        }
    }

    private void Awake()
    {
        Log = Logger;
        EnabledEntry = Config.Bind(
            "星球分类",
            "启用星球分类",
            true,
            new ConfigDescription("勾选后，终端星球目录按 Wesley's Moons 星球与原版星球分成两段显示；取消勾选则保持游戏原有顺序与显示，不插入分组标题。修改后下次打开目录即生效。", null, Array.Empty<object>()));
        new Harmony("local.v81.mooncataloguesegments").PatchAll(typeof(TmpTextSetPatch));
        Log.LogInfo("Moon catalogue segments ready.");
    }

    private static bool TrySegment(TMP_Text text, string value, out string rewritten)
    {
        rewritten = value ?? string.Empty;
        if (EnabledEntry == null || !EnabledEntry.Value)
        {
            return false;
        }
        if (string.IsNullOrEmpty(value) || value.Length > 12000)
        {
            return false;
        }
        if (text != null && PathContains(text, "ConfigMenu"))
        {
            return false;
        }
        if (!ContainsAny(value, CatalogueAnchors))
        {
            return false;
        }

        string[] rawLines = value.Split('\n');
        var head = new List<string>();
        var tail = new List<string>();
        var wesley = new List<string>();
        var vanilla = new List<string>();
        var unmatched = new List<string>();

        bool sawMoonLine = false;
        bool anyMoon = false;

        foreach (string raw in rawLines)
        {
            string line = raw;
            string trimmed = line.TrimStart();
            bool isMoonLine = trimmed.StartsWith("*", StringComparison.Ordinal);

            if (!isMoonLine)
            {
                (sawMoonLine ? tail : head).Add(line);
                continue;
            }

            sawMoonLine = true;
            if (TryExtractEnglish(line, out string english))
            {
                anyMoon = true;
                if (VanillaMoons.Contains(english))
                {
                    vanilla.Add(line);
                }
                else
                {
                    wesley.Add(line);
                }
            }
            else
            {
                unmatched.Add(line);
            }
        }

        if (!anyMoon)
        {
            return false;
        }

        var output = new List<string>();
        output.AddRange(head);
        if (wesley.Count > 0)
        {
            output.Add(WesleyHeader);
            output.AddRange(wesley);
        }
        if (vanilla.Count > 0)
        {
            output.Add(VanillaHeader);
            output.AddRange(vanilla);
        }
        output.AddRange(unmatched);
        output.AddRange(tail);

        rewritten = string.Join("\n", output);
        return !string.Equals(rewritten, value, StringComparison.Ordinal);
    }

    private static bool TryExtractEnglish(string line, out string english)
    {
        english = string.Empty;

        Match grey = GreyEnglishTag.Match(line);
        if (grey.Success)
        {
            string candidate = grey.Groups["en"].Value.Trim();
            if (IsLatinMoonName(candidate))
            {
                english = candidate;
                return true;
            }
        }

        foreach (Match m in Parenthesis.Matches(line))
        {
            string candidate = m.Groups["content"].Value.Trim();
            if (IsLatinMoonName(candidate))
            {
                english = candidate;
                return true;
            }
        }

        return false;
    }

    private static bool IsLatinMoonName(string candidate)
    {
        if (string.IsNullOrWhiteSpace(candidate) || candidate.Length > 30)
        {
            return false;
        }
        foreach (char c in candidate)
        {
            if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == ' ' || c == '\''))
            {
                return false;
            }
        }
        // 至少含一个拉丁字母，排除纯数字/天气类括号。
        return candidate.Any(IsAsciiLetter);
    }

    private static bool IsAsciiLetter(char c)
    {
        return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }

    private static bool ContainsAny(string value, params string[] tokens)
    {
        foreach (string token in tokens)
        {
            if (value.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }
        return false;
    }

    private static bool PathContains(TMP_Text text, string pathToken)
    {
        try
        {
            Transform val = text.transform;
            int depth = 0;
            while (val != null && depth++ < 48)
            {
                if (val.name.IndexOf(pathToken, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
                val = val.parent;
            }
        }
        catch (Exception)
        {
            // 忽略遍历异常，按不匹配处理。
        }
        return false;
    }
}
