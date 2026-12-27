using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace V81CassetteSubtitles;

[BepInPlugin("V81.CassetteCaptions", "WesleysMoons_CN", "0.0.6")]
[BepInDependency(/*Could not decode attribute arguments.*/)]
public sealed class Plugin : BaseUnityPlugin
{
	internal static ManualLogSource? Log;

	internal static Plugin? Instance;

	internal static SubtitleDatabase Database = new SubtitleDatabase();

	internal static ActiveSession? Session;

	internal static AudioPlaybackSession? AudioSession;

	private GUIStyle? _subtitleStyle;

	private GUIStyle? _debugStyle;

	private float _cachedScale = -1f;

	private int _cachedFontSize = -1;

	private string _databasePath = string.Empty;

	private DateTime _databaseWriteTime = DateTime.MinValue;

	private float _nextDatabaseCheckTime;

	private Text? _captionText;

	private string? _lastCaptionText;

	internal static ConfigEntry<float>? HorizontalOffsetEntry;

	internal static ConfigEntry<float>? BottomMarginEntry;

	internal static ConfigEntry<float>? TextWidthEntry;

	internal static ConfigEntry<float>? TextHeightEntry;

	internal static ConfigEntry<bool>? ShowPreviewEntry;

	internal static ConfigEntry<int>? FontSizeEntry;

	internal static ConfigEntry<bool>? LogAudioDiagnosticsEntry;

	internal static ConfigEntry<bool>? CaptureAudioEntry;

	internal static ConfigEntry<bool>? LiveModeMaskEntry;

	private const string StyleSection = "字幕样式";

	private const string ContentSection = "字幕内容";

	private const int MinFontSize = 12;

	private const int MaxFontSize = 72;

	private static readonly string[] LiveMaskRules = new string[87]
	{
		"\\b(?:fuck(?:ing|ed|er|ers)?|shit(?:ty)?|damn|goddamn|hell|bitch(?:es)?|bastard(?:s)?|crap|piss(?:ing|ed)?|dick(?:s|head)?|cock(?:s)?|pussy|pussies|cunt(?:s)?|whore(?:s)?|slut(?:s|ty)?|sex(?:ual(?:ly)?|y|es)?|porn(?:ography|ographic)?|nude|nudity|naked|horny|orgasm(?:s|ic)?|ejaculat(?:e|es|ed|ing|ion)|semen|penis(?:es)?|vagina(?:s|l)?|clitoris|clit|masturbat(?:e|es|ed|ing|ion)|blowjob(?:s)?|handjob(?:s)?|dildo(?:s)?|vibrator(?:s)?|cum(?:ming)?|jizz|rape(?:s|d|ing)?|rapist(?:s)?|intercourse|erotic(?:a)?|fetish(?:es)?|hentai|milf|boob(?:s|ies)?|tit(?:s|ties)?|nipple(?:s)?|breast(?:s)?|buttplug(?:s)?|bdsm)\\b", "性交", "性爱", "做爱", "口交", "肛交", "自慰", "手淫", "射精", "精液",
		"阴茎", "阳具", "肉棒", "鸡巴", "阴道", "阴蒂", "阴唇", "龟头", "乳房", "乳头",
		"裸体", "裸照", "色情", "情色", "淫荡", "淫秽", "淫乱", "卖淫", "嫖娼", "强奸犯",
		"强奸", "轮奸", "迷奸", "妓女", "妓院", "娼妓", "性奴", "性虐", "性癖", "性欲",
		"性器", "性感", "勃起", "春药", "媚药", "约炮", "一夜情", "骚货", "骚妇", "骚逼",
		"屌", "淫", "尸体", "该死", "疯子", "发疯", "疯狂", "杀死", "死亡", "死在",
		"死去", "死者", "流血", "血", "诅咒", "暴行", "屠戮", "毒杀", "毒瘾", "癌症",
		"战争", "袭击", "攻击", "征服", "摧毁", "破坏", "毁灭", "毁掉", "武器", "致命",
		"猎杀", "蜇刺", "伤害", "地狱", "噩梦", "死", "疯"
	};

	private void Awake()
	{
		Log = ((BaseUnityPlugin)this).Logger;
		Instance = this;
		_databasePath = Path.Combine(Paths.ConfigPath, "V81CassetteSubtitles", "cassette-subtitles.json");
		LoadDatabase();
		BindPositionConfiguration();
		RememberDatabaseWriteTime();
		PatchWesleyCassettePlayer();
		PatchUnityAudioPlayback();
		((BaseUnityPlugin)this).Logger.LogInfo((object)"V81 cassette subtitle overlay loaded (lazy UGUI host).");
	}

	private void Update()
	{
		AudioPlaybackHooks.Tick();
		SyncCaptionOverlay();
		if (Time.realtimeSinceStartup < _nextDatabaseCheckTime)
		{
			return;
		}
		_nextDatabaseCheckTime = Time.realtimeSinceStartup + 1f;
		try
		{
			if (!string.IsNullOrEmpty(_databasePath) && File.Exists(_databasePath))
			{
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_databasePath);
				if (!(lastWriteTimeUtc == _databaseWriteTime))
				{
					LoadDatabase();
					_databaseWriteTime = lastWriteTimeUtc;
					CassetteHooks.RebindActiveProfile();
					AudioPlaybackHooks.RebindActiveProfile();
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource? log = Log;
			if (log != null)
			{
				log.LogWarning((object)("[cassette] database hot reload failed: " + ex.Message));
			}
		}
	}

	private void RememberDatabaseWriteTime()
	{
		try
		{
			if (!string.IsNullOrEmpty(_databasePath) && File.Exists(_databasePath))
			{
				_databaseWriteTime = File.GetLastWriteTimeUtc(_databasePath);
			}
		}
		catch
		{
		}
	}

	private static void LoadDatabase()
	{
		try
		{
			string text = Path.Combine(Path.Combine(Paths.ConfigPath, "V81CassetteSubtitles"), "cassette-subtitles.json");
			if (!File.Exists(text))
			{
				ManualLogSource? log = Log;
				if (log != null)
				{
					log.LogWarning((object)("Subtitle database not found: " + text));
				}
				Database = new SubtitleDatabase();
				return;
			}
			Database = JsonConvert.DeserializeObject<SubtitleDatabase>(File.ReadAllText(text)) ?? new SubtitleDatabase();
			Database.Compile();
			ManualLogSource? log2 = Log;
			if (log2 != null)
			{
				log2.LogInfo((object)($"Loaded {Database.Profiles.Count} cassette subtitle profile(s), " + $"{Database.TotalCueCount} cue(s)."));
			}
		}
		catch (Exception arg)
		{
			ManualLogSource? log3 = Log;
			if (log3 != null)
			{
				log3.LogError((object)$"Failed to load cassette subtitle database: {arg}");
			}
			Database = new SubtitleDatabase();
		}
	}

	private void BindPositionConfiguration()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		HorizontalOffsetEntry = ((BaseUnityPlugin)this).Config.Bind<float>("字幕位置", "水平偏移", 0f, new ConfigDescription("字幕中心相对屏幕水平中心的偏移量。正值向右，负值向左。使用 1920×1080 参考分辨率坐标；修改后立即应用，无需重启。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(-960f, 960f), Array.Empty<object>()));
		BottomMarginEntry = ((BaseUnityPlugin)this).Config.Bind<float>("字幕位置", "底边距", Database.BottomMargin, new ConfigDescription("字幕文本区域底边距离屏幕底部的像素数；文字在文本区域内垂直居中。使用 1920×1080 参考分辨率坐标；修改后立即应用，无需重启。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 1080f), Array.Empty<object>()));
		TextWidthEntry = ((BaseUnityPlugin)this).Config.Bind<float>("字幕位置", "文本区域宽度", 1760f, new ConfigDescription("字幕自动换行区域的宽度。使用 1920×1080 参考分辨率坐标；修改后立即应用，无需重启。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(320f, 1920f), Array.Empty<object>()));
		TextHeightEntry = ((BaseUnityPlugin)this).Config.Bind<float>("字幕位置", "文本区域高度", 180f, new ConfigDescription("字幕文本区域高度；多行字幕会在该区域内居中。使用 1920×1080 参考分辨率坐标；修改后立即应用，无需重启。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(48f, 600f), Array.Empty<object>()));
		ShowPreviewEntry = ((BaseUnityPlugin)this).Config.Bind<bool>("字幕位置", "显示字幕预览", false, new ConfigDescription("勾选后在字幕位置持续显示测试字幕“这是一条测试字幕”，用于调整字幕位置、区域大小和字号；取消勾选后关闭预览。使用 1920×1080 参考分辨率坐标；修改后立即应用，无需重启。", (AcceptableValueBase)null, Array.Empty<object>()));
		FontSizeEntry = ((BaseUnityPlugin)this).Config.Bind<int>("字幕样式", "字幕字号", Mathf.Clamp(Database.FontSize, 12, 72), new ConfigDescription("字幕文字字号。使用 1920×1080 参考分辨率；修改后立即应用，无需重启。", (AcceptableValueBase)(object)new AcceptableValueRange<int>(12, 72), Array.Empty<object>()));
		LogAudioDiagnosticsEntry = ((BaseUnityPlugin)this).Config.Bind<bool>("音频诊断", "记录未匹配音源", false, new ConfigDescription("记录 PlayOneShot/Play 触发但未命中字幕库的长音频名称，用于补全录音 profile。", (AcceptableValueBase)null, Array.Empty<object>()));
		CaptureAudioEntry = ((BaseUnityPlugin)this).Config.Bind<bool>("音频诊断", "导出未匹配长录音", false, new ConfigDescription("将疑似语音的未匹配 AudioClip 导出为 WAV 到插件目录，供转写字幕；确认补全后可关闭。", (AcceptableValueBase)null, Array.Empty<object>()));
		LiveModeMaskEntry = ((BaseUnityPlugin)this).Config.Bind<bool>("字幕内容", "屏蔽违禁词", false, new ConfigDescription("勾选后，字幕显示时将敏感词按字数替换为等量的星号（如“做爱”显示为“**”）；取消勾选后显示正常翻译。字幕库原文不会被改写。修改后即时生效，无需重启游戏。", (AcceptableValueBase)null, Array.Empty<object>()));
		((BaseUnityPlugin)this).Config.SettingChanged += delegate(object _, SettingChangedEventArgs eventArgs)
		{
			ConfigEntryBase changedSetting = eventArgs.ChangedSetting;
			switch ((changedSetting != null) ? changedSetting.Definition.Section : null)
			{
			case "字幕位置":
				ApplyCaptionLayout();
				break;
			case "字幕样式":
				ApplyCaptionFontSize();
				break;
			case "字幕内容":
				_lastCaptionText = null;
				SyncCaptionOverlay();
				break;
			}
		};
	}

	private static int GetConfiguredFontSize()
	{
		return Mathf.Clamp(FontSizeEntry?.Value ?? Database.FontSize, 12, 72);
	}

	private void ApplyCaptionFontSize()
	{
		int configuredFontSize = GetConfiguredFontSize();
		if ((Object)(object)_captionText != (Object)null && _captionText.fontSize != configuredFontSize)
		{
			_captionText.fontSize = configuredFontSize;
			_lastCaptionText = null;
		}
		_cachedFontSize = -1;
		_subtitleStyle = null;
	}

	private void ApplyCaptionLayout()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_captionText == (Object)null)
		{
			return;
		}
		RectTransform rectTransform = ((Graphic)_captionText).rectTransform;
		if (!((Object)(object)rectTransform == (Object)null))
		{
			float num = Mathf.Clamp(HorizontalOffsetEntry?.Value ?? 0f, -960f, 960f);
			float num2 = Mathf.Clamp(BottomMarginEntry?.Value ?? Database.BottomMargin, 0f, 1080f);
			float num3 = Mathf.Clamp(TextWidthEntry?.Value ?? 1760f, 320f, 1920f);
			float num4 = Mathf.Clamp(TextHeightEntry?.Value ?? 180f, 48f, 600f);
			Vector2 val = default(Vector2);
			((Vector2)(ref val))._002Ector(num3 - 1920f, num4);
			Vector2 val2 = default(Vector2);
			((Vector2)(ref val2))._002Ector(num, num2);
			if (!Mathf.Approximately(rectTransform.sizeDelta.x, val.x) || !Mathf.Approximately(rectTransform.sizeDelta.y, val.y))
			{
				rectTransform.sizeDelta = val;
			}
			if (!Mathf.Approximately(rectTransform.anchoredPosition.x, val2.x) || !Mathf.Approximately(rectTransform.anchoredPosition.y, val2.y))
			{
				rectTransform.anchoredPosition = val2;
			}
		}
	}

	private static string MaskMatchedWord(Match match)
	{
		return new string('*', Math.Max(1, match.Length));
	}

	private static string SanitizeForLiveMode(string? text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text ?? string.Empty;
		}
		string text2 = text;
		ConfigEntry<bool>? liveModeMaskEntry = LiveModeMaskEntry;
		if (liveModeMaskEntry == null || !liveModeMaskEntry.Value)
		{
			return text2;
		}
		string[] liveMaskRules = LiveMaskRules;
		foreach (string pattern in liveMaskRules)
		{
			text2 = Regex.Replace(text2, pattern, MaskMatchedWord, RegexOptions.IgnoreCase);
		}
		return text2;
	}

	private void PatchWesleyCassettePlayer()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_007a: Expected O, but got Unknown
		try
		{
			Type type = AccessTools.TypeByName("WesleyMoonScripts.Components.LevelCassetteLoader");
			if (type == null)
			{
				((BaseUnityPlugin)this).Logger.LogWarning((object)"WesleyMoonScripts LevelCassetteLoader was not found; overlay stays idle.");
				return;
			}
			Harmony val = new Harmony("V81.CassetteSubtitles");
			PatchOne(val, type, "LoadCassette", "LoadCassettePostfix");
			PatchOne(val, type, "Update", "UpdatePostfix");
			PatchOne(val, type, "TapeEnded", "TapeEndedPostfix");
			PatchShipOrbitReset(val);
			PatchJNoisemaker(val);
			PatchBaseNoisemakerGuard(val);
			PatchGrabbableInteractLeftRight(val);
		}
		catch (Exception arg)
		{
			((BaseUnityPlugin)this).Logger.LogError((object)$"Failed to patch cassette player: {arg}");
		}
	}

	private void PatchUnityAudioPlayback()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		try
		{
			Harmony val = new Harmony("V81.CassetteSubtitles.UnityAudio");
			MethodInfo methodInfo = AccessTools.Method(typeof(AudioSource), "PlayOneShot", new Type[2]
			{
				typeof(AudioClip),
				typeof(float)
			}, (Type[])null);
			if (methodInfo != null)
			{
				val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(AudioPlaybackHooks), "PlayOneShotPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			else
			{
				((BaseUnityPlugin)this).Logger.LogWarning((object)"AudioSource.PlayOneShot(AudioClip,float) was not found.");
			}
			MethodInfo methodInfo2 = AccessTools.Method(typeof(AudioSource), "Play", Type.EmptyTypes, (Type[])null);
			if (methodInfo2 != null)
			{
				val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(AudioPlaybackHooks), "PlayPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
		catch (Exception arg)
		{
			((BaseUnityPlugin)this).Logger.LogError((object)$"Failed to patch Unity audio playback: {arg}");
		}
	}

	private static void PatchOne(Harmony harmony, Type type, string methodName, string postfixName)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		MethodInfo methodInfo = AccessTools.Method(type, methodName, (Type[])null, (Type[])null);
		if (methodInfo == null)
		{
			ManualLogSource? log = Log;
			if (log != null)
			{
				log.LogWarning((object)("Method not found: " + type.FullName + "." + methodName));
			}
		}
		else
		{
			harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(CassetteHooks), postfixName, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
	}

	private static void PatchShipOrbitReset(Harmony harmony)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		try
		{
			Type type = AccessTools.TypeByName("StartOfRound");
			MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "SetShipReadyToLand", Type.EmptyTypes, (Type[])null));
			if (methodInfo == null)
			{
				ManualLogSource? log = Log;
				if (log != null)
				{
					log.LogWarning((object)"StartOfRound.SetShipReadyToLand was not found; orbit caption reset stays idle.");
				}
			}
			else
			{
				harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(CassetteHooks), "ShipReadyToLandPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
		catch (Exception arg)
		{
			ManualLogSource? log2 = Log;
			if (log2 != null)
			{
				log2.LogError((object)$"Failed to patch orbit caption reset: {arg}");
			}
		}
	}

	private static void PatchJNoisemaker(Harmony harmony)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		try
		{
			Type type = AccessTools.TypeByName("JLLItemsModule.Components.JNoisemakerProp");
			if (type == null)
			{
				ManualLogSource? log = Log;
				if (log != null)
				{
					log.LogInfo((object)"JLL JNoisemakerProp was not found; generic audio-item captions stay idle.");
				}
				return;
			}
			MethodInfo methodInfo = AccessTools.Method(type, "ItemActivate", (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				ManualLogSource? log2 = Log;
				if (log2 != null)
				{
					log2.LogWarning((object)"JNoisemakerProp.ItemActivate was not found.");
				}
			}
			else
			{
				harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(AudioPlaybackHooks), "NoisemakerActivatePostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
		catch (Exception arg)
		{
			ManualLogSource? log3 = Log;
			if (log3 != null)
			{
				log3.LogError((object)$"Failed to patch JNoisemakerProp audio item: {arg}");
			}
		}
	}

	private static void PatchBaseNoisemakerGuard(Harmony harmony)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0090: Expected O, but got Unknown
		try
		{
			Type type = AccessTools.TypeByName("NoisemakerProp");
			if (type == null)
			{
				ManualLogSource? log = Log;
				if (log != null)
				{
					log.LogInfo((object)"Base NoisemakerProp was not found; recorder activation guard stays idle.");
				}
				return;
			}
			MethodInfo methodInfo = AccessTools.Method(type, "ItemActivate", (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				ManualLogSource? log2 = Log;
				if (log2 != null)
				{
					log2.LogWarning((object)"NoisemakerProp.ItemActivate was not found.");
				}
			}
			else
			{
				harmony.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(AudioPlaybackHooks), "RecorderActivationPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(AudioPlaybackHooks), "RecorderActivationGuardFinalizer", (Type[])null), (HarmonyMethod)null);
			}
		}
		catch (Exception arg)
		{
			ManualLogSource? log3 = Log;
			if (log3 != null)
			{
				log3.LogError((object)$"Failed to patch base NoisemakerProp activation guard: {arg}");
			}
		}
	}

	private static void PatchGrabbableInteractLeftRight(Harmony harmony)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		try
		{
			Type type = AccessTools.TypeByName("GrabbableObject");
			if (type == null)
			{
				ManualLogSource? log = Log;
				if (log != null)
				{
					log.LogInfo((object)"GrabbableObject was not found; left-click recorder stop stays idle.");
				}
				return;
			}
			MethodInfo methodInfo = AccessTools.Method(type, "ItemInteractLeftRight", (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				ManualLogSource? log2 = Log;
				if (log2 != null)
				{
					log2.LogWarning((object)"GrabbableObject.ItemInteractLeftRight was not found.");
				}
			}
			else
			{
				harmony.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(AudioPlaybackHooks), "RecorderInteractLeftRightPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
		catch (Exception arg)
		{
			ManualLogSource? log3 = Log;
			if (log3 != null)
			{
				log3.LogError((object)$"Failed to patch GrabbableObject left/right interact: {arg}");
			}
		}
	}

	private bool EnsureCaptionOverlay()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_captionText != (Object)null)
		{
			Canvas canvas = ((Graphic)_captionText).canvas;
			if ((Object)(object)canvas != (Object)null && ((Behaviour)canvas).isActiveAndEnabled)
			{
				return true;
			}
			try
			{
				if ((Object)(object)((Component)_captionText).gameObject != (Object)null)
				{
					Object.Destroy((Object)(object)((Component)_captionText).gameObject);
				}
			}
			catch
			{
			}
			_captionText = null;
			_lastCaptionText = null;
		}
		try
		{
			Transform val = null;
			string text = "dedicated-own-overlay";
			GameObject val2;
			if ((Object)(object)val != (Object)null)
			{
				val2 = ((Component)val).gameObject;
			}
			else
			{
				val2 = new GameObject("V81CaptionCanvas");
				Object.DontDestroyOnLoad((Object)(object)val2);
				Canvas obj2 = val2.AddComponent<Canvas>();
				obj2.renderMode = (RenderMode)0;
				obj2.sortingOrder = 32760;
				CanvasScaler obj3 = val2.AddComponent<CanvasScaler>();
				obj3.uiScaleMode = (ScaleMode)1;
				obj3.referenceResolution = new Vector2(1920f, 1080f);
				obj3.screenMatchMode = (ScreenMatchMode)0;
				obj3.matchWidthOrHeight = 0.5f;
				text = "fallback-own-overlay";
			}
			GameObject val3 = new GameObject("V81CaptionText", new Type[4]
			{
				typeof(RectTransform),
				typeof(Text),
				typeof(Outline),
				typeof(LayoutElement)
			});
			val3.transform.SetParent(val2.transform, false);
			val3.transform.SetAsLastSibling();
			val3.GetComponent<LayoutElement>().ignoreLayout = true;
			RectTransform val4 = (RectTransform)val3.transform;
			val4.anchorMin = new Vector2(0f, 0f);
			val4.anchorMax = new Vector2(1f, 0f);
			val4.pivot = new Vector2(0.5f, 0f);
			val4.sizeDelta = new Vector2(-160f, 180f);
			val4.anchoredPosition = new Vector2(0f, Database.BottomMargin);
			((Transform)val4).localScale = Vector3.one;
			((Transform)val4).localRotation = Quaternion.identity;
			_captionText = val3.GetComponent<Text>();
			int configuredFontSize = GetConfiguredFontSize();
			_captionText.font = Font.CreateDynamicFontFromOSFont(new string[5] { "Microsoft YaHei", "微软雅黑", "SimHei", "Noto Sans CJK SC", "Arial Unicode MS" }, configuredFontSize);
			_captionText.fontSize = configuredFontSize;
			_captionText.alignment = (TextAnchor)4;
			((Graphic)_captionText).color = new Color(0.96f, 0.97f, 1f, 1f);
			_captionText.horizontalOverflow = (HorizontalWrapMode)0;
			_captionText.verticalOverflow = (VerticalWrapMode)1;
			((Graphic)_captionText).raycastTarget = false;
			_captionText.text = string.Empty;
			ApplyCaptionLayout();
			Outline component = val3.GetComponent<Outline>();
			((Behaviour)component).enabled = Database.Outline;
			((Shadow)component).effectColor = new Color(0f, 0f, 0f, 0.9f);
			((Shadow)component).effectDistance = new Vector2(1.8f, -1.8f);
			val3.SetActive(false);
			((BaseUnityPlugin)this).Logger.LogInfo((object)("UGUI caption text attached to canvas: " + text));
			return true;
		}
		catch (Exception arg)
		{
			((BaseUnityPlugin)this).Logger.LogError((object)$"Failed to create UGUI caption overlay: {arg}");
			return false;
		}
	}

	private static Transform? FindPreferredCanvasTransform(out string description)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		description = "<none>";
		Canvas val = null;
		int num = int.MinValue;
		Canvas[] array = Resources.FindObjectsOfTypeAll<Canvas>();
		foreach (Canvas val2 in array)
		{
			if ((Object)(object)val2 == (Object)null || !((Behaviour)val2).isActiveAndEnabled)
			{
				continue;
			}
			GameObject gameObject = ((Component)val2).gameObject;
			Scene scene = gameObject.scene;
			if (!((Scene)(ref scene)).IsValid() || !gameObject.activeInHierarchy)
			{
				continue;
			}
			string name = ((Object)gameObject).name;
			if (name.IndexOf("V81Caption", StringComparison.OrdinalIgnoreCase) < 0)
			{
				int num2 = 0;
				if ((int)val2.renderMode == 0)
				{
					num2 += 10000;
				}
				else if ((int)val2.renderMode == 1)
				{
					num2 += 6000;
				}
				num2 += Math.Min(val2.sortingOrder, 1000);
				if (name.IndexOf("HUD", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Player", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("GameUI", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Canvas", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num2 += 20000;
				}
				if ((Object)(object)((Component)val2).GetComponent<GraphicRaycaster>() != (Object)null)
				{
					num2 += 100;
				}
				if (num2 > num)
				{
					num = num2;
					val = val2;
				}
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		description = $"'{((Object)((Component)val).gameObject).name}' mode={val.renderMode} order={val.sortingOrder} " + $"score={num}";
		return ((Component)val).transform;
	}

	internal void SyncCaptionOverlay()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (!EnsureCaptionOverlay())
		{
			return;
		}
		ApplyCaptionLayout();
		AudioPlaybackSession audioSession = AudioSession;
		ActiveSession session = Session;
		ConfigEntry<bool>? showPreviewEntry = ShowPreviewEntry;
		string text;
		if (showPreviewEntry != null && showPreviewEntry.Value)
		{
			text = "这是一条测试字幕";
			((Graphic)_captionText).color = new Color(0.96f, 0.97f, 1f, 1f);
		}
		else if (Database.DebugLogging)
		{
			if (audioSession != null)
			{
				string arg = audioSession.CurrentCue?.Text ?? "<none>";
				text = $"[V81 DBG][audio] {audioSession.PlaybackTime:F1}s / {audioSession.ClipName}\n{arg}";
			}
			else if (session != null)
			{
				string arg2 = session.CurrentCue?.Text ?? "<none>";
				text = $"[V81 DBG][tape] {session.PlaybackTime:F1}s / {session.ClipName}\n{arg2}";
			}
			else
			{
				text = string.Empty;
			}
			((Graphic)_captionText).color = new Color(0.45f, 1f, 0.55f, 1f);
		}
		else
		{
			Cue cue = SelectActiveCue(audioSession, session);
			text = ((!Database.Enabled) ? null : cue?.Text);
			text = SanitizeForLiveMode(text);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = string.Empty;
			}
			((Graphic)_captionText).color = new Color(0.96f, 0.97f, 1f, 1f);
		}
		if (text == _lastCaptionText)
		{
			return;
		}
		_lastCaptionText = text;
		_captionText.text = text;
		((Component)_captionText).gameObject.SetActive(text.Length > 0);
		if (Database.DebugLogging || text.Length <= 0)
		{
			return;
		}
		ConfigEntry<bool>? showPreviewEntry2 = ShowPreviewEntry;
		if (showPreviewEntry2 == null || !showPreviewEntry2.Value)
		{
			ManualLogSource? log = Log;
			if (log != null)
			{
				log.LogInfo((object)("[caption-ui] show '" + text + "'"));
			}
		}
	}

	private static Cue? SelectActiveCue(AudioPlaybackSession? audioSession, ActiveSession? cassetteSession)
	{
		Cue cue = audioSession?.CurrentCue;
		Cue cue2 = cassetteSession?.CurrentCue;
		if (!Database.LatestCueOnly)
		{
			return cue ?? cue2;
		}
		if (audioSession != null)
		{
			if (cue == null)
			{
				return null;
			}
			if (cue2 != null && cue2.Start > cue.Start)
			{
				return cue2;
			}
			return cue;
		}
		return cue2;
	}

	private void OnGUI()
	{
	}

	private void DrawDebugOverlay()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp((float)Screen.height / 1080f, 0.75f, 1.6f);
		if (_debugStyle == null)
		{
			Font font = Font.CreateDynamicFontFromOSFont(new string[4] { "Microsoft YaHei", "微软雅黑", "SimHei", "Noto Sans CJK SC" }, Mathf.RoundToInt(15f * num));
			GUIStyle val = new GUIStyle(GUI.skin.label)
			{
				font = font,
				fontSize = Mathf.RoundToInt(15f * num),
				wordWrap = true
			};
			val.normal.textColor = new Color(0.45f, 1f, 0.55f, 0.95f);
			_debugStyle = val;
		}
		ActiveSession session = Session;
		string arg = session?.CurrentCue?.Text ?? "<no active cue>";
		string text = $"V81 captions {session?.PlaybackTime ?? 0.0:F1}s | {session?.ClipName}\n{arg}";
		GUI.Label(new Rect(12f * num, 10f * num, 900f * num, 54f * num), text, _debugStyle);
	}

	private void EnsureStyle(float scale)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00d6: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Max(12, Mathf.RoundToInt((float)GetConfiguredFontSize() * scale));
		if (_subtitleStyle == null || !Mathf.Approximately(_cachedScale, scale) || _cachedFontSize != num)
		{
			Font font = Font.CreateDynamicFontFromOSFont(new string[5] { "Microsoft YaHei", "微软雅黑", "SimHei", "Noto Sans CJK SC", "Arial Unicode MS" }, num);
			_subtitleStyle = new GUIStyle(GUI.skin.label)
			{
				font = font,
				fontSize = num,
				alignment = (TextAnchor)4,
				wordWrap = true,
				padding = new RectOffset(Mathf.RoundToInt(14f * scale), Mathf.RoundToInt(14f * scale), Mathf.RoundToInt(4f * scale), Mathf.RoundToInt(4f * scale))
			};
			_subtitleStyle.normal.textColor = new Color(0.96f, 0.97f, 1f, 1f);
			_subtitleStyle.normal.background = null;
			_cachedScale = scale;
			_cachedFontSize = num;
		}
	}
}
