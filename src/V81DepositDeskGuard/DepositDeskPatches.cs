using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace V81DepositDeskGuard;

internal static class DepositDeskPatches
{
	private static readonly FieldInfo? TimeSinceLoweringPatienceField = AccessTools.Field(typeof(DepositItemsDesk), "timeSinceLoweringPatience");

	private static readonly FieldInfo? TimeSinceMakingWarningNoiseField = AccessTools.Field(typeof(DepositItemsDesk), "timeSinceMakingWarningNoise");

	private static readonly HashSet<int> WarnedDesks = new HashSet<int>();

	private static CompanyMood? _fallbackMood;

	private static AudioClip? _silentClip;

	private static CompanyMood FallbackMood
	{
		get
		{
			if ((Object)(object)_fallbackMood != (Object)null)
			{
				return _fallbackMood;
			}
			CompanyMood val = ScriptableObject.CreateInstance<CompanyMood>();
			((Object)val).name = "V81FallbackCompanyMood";
			((Object)val).hideFlags = (HideFlags)61;
			val.timeToWaitBeforeGrabbingItem = 10f;
			val.irritability = 1f;
			val.judgementSpeed = 1f;
			val.startingPatience = 3f;
			val.desiresSilence = false;
			val.mustBeWokenUp = false;
			val.maximumItemsToAnger = -1;
			val.sensitivity = 1f;
			val.stopWallSFXWhenOpening = false;
			val.maxPlayersToKillBeforeSatisfied = 1;
			val.grabPlayerAnimationTime = 2f;
			val.enableMonsterAnimationIndex = null;
			AudioClip val2 = (val.wallAttackSFX = (val.behindWallSFX = (val.insideWindowSFX = (val.noiseBehindWallSFX = SilentClip))));
			val.grabItemsSFX = (AudioClip[])(object)new AudioClip[1] { val2 };
			val.angerSFX = (AudioClip[])(object)new AudioClip[1] { val2 };
			val.attackSFX = (AudioClip[])(object)new AudioClip[1] { val2 };
			_fallbackMood = val;
			return val;
		}
	}

	private static AudioClip SilentClip
	{
		get
		{
			if ((Object)(object)_silentClip != (Object)null)
			{
				return _silentClip;
			}
			_silentClip = AudioClip.Create("V81SilentCompanyMoodClip", 4410, 1, 44100, false);
			((Object)_silentClip).hideFlags = (HideFlags)61;
			return _silentClip;
		}
	}

	public static bool SetCompanyMoodPrefix(DepositItemsDesk __instance, ref CompanyMood __0)
	{
		bool flag = false;
		if ((Object)(object)__0 == (Object)null)
		{
			__0 = FallbackMood;
			flag = true;
		}
		if ((Object)(object)__instance.doorWindowAudio == (Object)null || (Object)(object)__instance.constantWallAudio == (Object)null)
		{
			__instance.currentMood = __0;
			__instance.patienceLevel = __0.startingPatience;
			WarnOnce(__instance, flag, (Object)(object)__instance.doorWindowAudio == (Object)null, (Object)(object)__instance.constantWallAudio == (Object)null);
			return false;
		}
		if (flag)
		{
			WarnOnce(__instance, missingMood: true, missingDoorAudio: false, missingWallAudio: false);
		}
		return true;
	}

	public static bool UpdateEffectsPrefix(DepositItemsDesk __instance)
	{
		if ((Object)(object)__instance.currentMood != (Object)null && (Object)(object)__instance.doorWindowAudio != (Object)null && (Object)(object)__instance.constantWallAudio != (Object)null)
		{
			return true;
		}
		AdvanceTimer(TimeSinceLoweringPatienceField, __instance);
		AdvanceTimer(TimeSinceMakingWarningNoiseField, __instance);
		return false;
	}

	private static void AdvanceTimer(FieldInfo? field, DepositItemsDesk desk)
	{
		if (field == null)
		{
			return;
		}
		try
		{
			float num2 = ((field.GetValue(desk) is float num) ? num : 0f);
			field.SetValue(desk, num2 + Time.deltaTime);
		}
		catch
		{
		}
	}

	private static void WarnOnce(DepositItemsDesk desk, bool missingMood, bool missingDoorAudio, bool missingWallAudio)
	{
		int item;
		string text;
		try
		{
			item = ((!((Object)(object)desk == (Object)null)) ? ((Object)desk).GetInstanceID() : 0);
			text = (((Object)(object)desk == (Object)null) ? "null" : ((Object)desk).name);
		}
		catch
		{
			item = 0;
			text = "destroyed DepositItemsDesk";
		}
		if (WarnedDesks.Add(item))
		{
			List<string> list = new List<string>();
			if (missingMood)
			{
				list.Add("CompanyMood");
			}
			if (missingDoorAudio)
			{
				list.Add("doorWindowAudio");
			}
			if (missingWallAudio)
			{
				list.Add("constantWallAudio");
			}
			ManualLogSource? log = Plugin.Log;
			if (log != null)
			{
				log.LogWarning((object)("[DepositDeskGuard] DepositItemsDesk '" + text + "' is missing: " + string.Join(", ", list) + ". Applied a neutral fallback company mood so noise, door and selling logic keep working instead of throwing every frame. This is a custom-level/mod asset issue; repeated messages for the same desk are suppressed."));
			}
		}
	}
}
