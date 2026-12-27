using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace V81QuestTapeTerminalEnglish;

[BepInPlugin("local.v81.questtapeterminalenglish", "V81 Quest Tape Terminal English", "1.0.0")]
public sealed class Plugin : BaseUnityPlugin
{
	internal static class TmpTextSetPatch
	{
		[HarmonyPriority(-100)]
		[HarmonyPatch(typeof(TMP_Text), "set_text")]
		private static void Prefix(TMP_Text __instance, ref string value)
		{
			if (TryRevert(__instance, value, out string rewritten))
			{
				value = rewritten;
			}
		}
	}

	internal static ManualLogSource Log = null;

	private static readonly Dictionary<string, string> ChineseToEnglish = new Dictionary<string, string>(StringComparer.Ordinal);

	private static readonly Regex TerminalEnglishOnlyItemRegex = new Regex("^(?:.*\\bvideotape\\b.*|tape\\s+player\\s+(?:log\\s+\\d+|protocol\\s+wipeout)|(?:accident|forgotten|harrington'?s?|geoffrey'?s?|cunningham'?s?|recovered)\\s+.*\\blog\\b.*|experiment\\s+log\\s+.+|(?:random\\s+miners?|solover'?s)\\s+recording|(?:radio|translated)\\s+message\\s+\\d+|geoffrey'?s?\\s+final\\s+message)$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(50.0));

	private void Awake()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Log = ((BaseUnityPlugin)this).Logger;
		LoadMappings(Paths.ConfigPath);
		new Harmony("local.v81.questtapeterminalenglish").PatchAll(typeof(TmpTextSetPatch));
		Log.LogInfo((object)$"Quest tape terminal English ready: {ChineseToEnglish.Count} reverse mapping(s).");
	}

	private static void LoadMappings(string configPath)
	{
		string text = Path.Combine(configPath, "V81TestChn", "custom-localization");
		if (!Directory.Exists(text))
		{
			Log.LogWarning((object)("Quest tape localization directory not found: " + text));
			return;
		}
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		List<(Regex, string)> list2 = new List<(Regex, string)>();
		foreach (string item in Directory.EnumerateFiles(text, "*.cfg", SearchOption.AllDirectories))
		{
			if (Path.GetFileName(item).IndexOf(".bak", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			string[] array;
			try
			{
				array = File.ReadAllLines(item);
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("Cannot read " + Path.GetFileName(item) + ": " + ex.Message));
				continue;
			}
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text2 = array2[i].Trim();
				if (text2.Length == 0 || text2.StartsWith("#", StringComparison.Ordinal) || text2.StartsWith("//", StringComparison.Ordinal))
				{
					continue;
				}
				int num = text2.IndexOf('=');
				if (num <= 0 || num >= text2.Length - 1)
				{
					continue;
				}
				string text3 = text2.Substring(0, num).Trim();
				string text4 = UnescapeText(text2.Substring(num + 1).Trim());
				if (text3.StartsWith("ignorecase:", StringComparison.OrdinalIgnoreCase) || text3.StartsWith("exact:", StringComparison.OrdinalIgnoreCase))
				{
					int startIndex = (text3.StartsWith("ignorecase:", StringComparison.OrdinalIgnoreCase) ? 11 : 6);
					string text5 = UnescapeText(text3.Substring(startIndex).Trim());
					if (text5.Length > 0)
					{
						list.Add(new KeyValuePair<string, string>(text5, text4));
					}
				}
				else
				{
					if (!text3.StartsWith("regex:", StringComparison.OrdinalIgnoreCase) && !text3.StartsWith("r:", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					int startIndex2 = (text3.StartsWith("regex:", StringComparison.OrdinalIgnoreCase) ? 6 : 2);
					string text6 = UnescapeText(text3.Substring(startIndex2).Trim());
					if (text6.Length != 0 && text4.Length != 0)
					{
						try
						{
							list2.Add((new Regex(text6, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100.0)), text4));
						}
						catch (ArgumentException ex2)
						{
							Log.LogWarning((object)("Invalid quest tape regex in " + Path.GetFileName(item) + ": " + ex2.Message));
						}
					}
				}
			}
		}
		foreach (KeyValuePair<string, string> item2 in list)
		{
			if (IsTerminalEnglishOnlyItem(item2.Key))
			{
				AddMapping(item2.Value, item2.Key);
			}
		}
		foreach (var item3 in list2)
		{
			if (!HasTerminalEnglishOnlyChineseHint(item3.Item2))
			{
				continue;
			}
			foreach (KeyValuePair<string, string> item4 in list)
			{
				if (!IsTerminalEnglishOnlyItem(item4.Key))
				{
					continue;
				}
				try
				{
					Match match = item3.Item1.Match(item4.Key);
					if (match.Success)
					{
						string text7 = match.Result(item3.Item2);
						if (!string.IsNullOrWhiteSpace(text7))
						{
							AddMapping(text7, item4.Key);
						}
					}
				}
				catch (RegexMatchTimeoutException)
				{
				}
			}
		}
	}

	private static bool IsTerminalEnglishOnlyItem(string english)
	{
		if (string.IsNullOrWhiteSpace(english) || english.Length > 80)
		{
			return false;
		}
		try
		{
			return TerminalEnglishOnlyItemRegex.IsMatch(english);
		}
		catch (RegexMatchTimeoutException)
		{
			return false;
		}
	}

	private static bool HasTerminalEnglishOnlyChineseHint(string replacement)
	{
		if (replacement.IndexOf("录像带", StringComparison.Ordinal) < 0 && replacement.IndexOf("录像机", StringComparison.Ordinal) < 0 && replacement.IndexOf("磁带", StringComparison.Ordinal) < 0 && replacement.IndexOf("录音", StringComparison.Ordinal) < 0 && replacement.IndexOf("日志", StringComparison.Ordinal) < 0)
		{
			return replacement.IndexOf("留言", StringComparison.Ordinal) >= 0;
		}
		return true;
	}

	private static void AddMapping(string chinese, string english)
	{
		if (!string.IsNullOrWhiteSpace(chinese) && !string.IsNullOrWhiteSpace(english))
		{
			AddMappingExact(chinese, english);
			string text = NormalizeSpaces(chinese);
			if (!string.Equals(text, chinese, StringComparison.Ordinal))
			{
				AddMappingExact(text, english);
			}
		}
	}

	private static void AddMappingExact(string chinese, string english)
	{
		if (!ChineseToEnglish.TryGetValue(chinese, out string value))
		{
			ChineseToEnglish[chinese] = english;
			return;
		}
		bool num = value.IndexOf('\'') >= 0 || value.IndexOf('’') >= 0;
		bool flag = english.IndexOf('\'') >= 0 || english.IndexOf('’') >= 0;
		if (!num && flag)
		{
			ChineseToEnglish[chinese] = english;
		}
	}

	private static string NormalizeSpaces(string value)
	{
		return string.Concat(value.Where((char c) => !char.IsWhiteSpace(c)));
	}

	private static string UnescapeText(string value)
	{
		return value.Replace("\\n", "\n").Replace("\\r", "\r").Replace("\\t", "\t")
			.Replace("\\\"", "\"");
	}

	public static bool TryRevert(TMP_Text? text, string? value, out string rewritten)
	{
		rewritten = value ?? string.Empty;
		if (value == null || value.Length == 0 || ChineseToEnglish.Count == 0)
		{
			return false;
		}
		if (value.Length > 8000)
		{
			return false;
		}
		bool flag = PathContainsAny(text, "Terminal", "screenText");
		bool flag2 = ContainsAny(value, "CONFIRM", "DENY", "请输入", "确认", "取消", "(x");
		if (!flag && !flag2)
		{
			return false;
		}
		string text2 = value;
		bool result = false;
		foreach (KeyValuePair<string, string> item in ChineseToEnglish.OrderByDescending<KeyValuePair<string, string>, int>((KeyValuePair<string, string> pair) => pair.Key.Length))
		{
			if (text2.IndexOf(item.Key, StringComparison.Ordinal) >= 0)
			{
				text2 = text2.Replace(item.Key, item.Value);
				result = true;
			}
		}
		rewritten = text2;
		return result;
	}

	private static bool PathContainsAny(TMP_Text? text, params string[] tokens)
	{
		if ((Object)(object)text == (Object)null)
		{
			return false;
		}
		try
		{
			Transform val = text.transform;
			int num = 0;
			while ((Object)(object)val != (Object)null && num++ < 48)
			{
				foreach (string value in tokens)
				{
					if (((Object)val).name.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
				val = val.parent;
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}

	private static bool ContainsAny(string value, params string[] tokens)
	{
		foreach (string value2 in tokens)
		{
			if (value.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}
}
