using System;
using BepInEx.Logging;
using UnityEngine;

namespace V81CassetteSubtitles;

internal static class CassetteHooks
{
	public static void RebindActiveProfile()
	{
		ActiveSession session = Plugin.Session;
		if (session == null)
		{
			return;
		}
		foreach (SubtitleProfile profile in Plugin.Database.Profiles)
		{
			if (profile.Matches(session.ItemName, session.LoaderName, session.ClipName))
			{
				session.RebindProfile(profile);
				ManualLogSource? log = Plugin.Log;
				if (log != null)
				{
					log.LogInfo((object)("[cassette] reloaded profile '" + profile.Id + "' for clip='" + session.ClipName + "'."));
				}
				break;
			}
		}
	}

	public static void LoadCassettePostfix(object __instance, object cassette)
	{
		try
		{
			if (cassette == null)
			{
				Plugin.Session = null;
				return;
			}
			string text = UnityNames.GameObjectName(cassette);
			string text2 = Reflection.ReadString(cassette, "LoaderName") ?? Reflection.ReadString(__instance, "LoaderName") ?? string.Empty;
			string text3 = UnityNames.CassetteClipName(cassette);
			object obj = Reflection.ReadValue(cassette, "AudioLog");
			SubtitleProfile subtitleProfile = null;
			foreach (SubtitleProfile profile in Plugin.Database.Profiles)
			{
				if (profile.Matches(text, text2, text3))
				{
					subtitleProfile = profile;
					break;
				}
			}
			Plugin.Session = ((subtitleProfile == null) ? null : new ActiveSession(__instance, subtitleProfile, text, text2, text3, obj));
			ManualLogSource? log = Plugin.Log;
			if (log != null)
			{
				log.LogInfo((object)("[cassette] load item='" + text + "' loader='" + text2 + "' clip='" + text3 + "' profile='" + (subtitleProfile?.Id ?? "<none>") + "' " + $"audioLog={obj != null} cues={subtitleProfile?.Cues.Count ?? 0}"));
			}
			Plugin.Instance?.SyncCaptionOverlay();
		}
		catch (Exception arg)
		{
			ManualLogSource? log2 = Plugin.Log;
			if (log2 != null)
			{
				log2.LogWarning((object)$"[cassette] load postfix failed: {arg}");
			}
		}
	}

	public static void UpdatePostfix(object __instance)
	{
		ActiveSession session = Plugin.Session;
		if (session == null || __instance != session.Loader)
		{
			return;
		}
		try
		{
			if (!Convert.ToBoolean(Reflection.ReadValue(__instance, "isTapePlaying")))
			{
				session.CurrentCue = null;
				session.FrozenElapsed = 0.0;
				Plugin.Instance?.SyncCaptionOverlay();
				return;
			}
			double num = Time.unscaledDeltaTime;
			double? num2 = TryGetMediaTime(__instance, session);
			if (Plugin.Database.HideWhenPaused && IsMediaClockFrozen(session, num2, num))
			{
				session.CurrentCue = null;
				Plugin.Instance?.SyncCaptionOverlay();
				return;
			}
			session.ElapsedRealtime += num;
			double elapsedRealtime = session.ElapsedRealtime;
			double num3 = elapsedRealtime;
			string text = "realtime";
			if (num2.HasValue)
			{
				double num4 = (session.LastMediaTime = num2.Value);
				bool num5 = num4 <= 0.05 && elapsedRealtime > 1.0;
				bool flag = num4 >= -0.25 && num4 <= Math.Max(elapsedRealtime + 4.0, 8.0);
				bool flag2 = Math.Abs(num4 - elapsedRealtime) <= 3.0;
				if (!num5 && flag && flag2)
				{
					num3 = num4;
					text = "media";
				}
			}
			double num7 = (session.PlaybackTime = num3 + session.Profile.TimeOffset);
			session.CurrentCue = session.Profile.FindCue(num7);
			if (Plugin.Database.DebugLogging)
			{
				int num8 = Mathf.FloorToInt((float)num7);
				if (num8 != session.LastLoggedSecond)
				{
					session.LastLoggedSecond = num8;
					ManualLogSource? log = Plugin.Log;
					if (log != null)
					{
						log.LogInfo((object)("[cassette-time] clip='" + session.ClipName + "' clock=" + text + " " + string.Format("elapsed={0:F2} media={1} ", elapsedRealtime, num2?.ToString("F2") ?? "<null>") + string.Format("lookup={0:F2} cue='{1}'", num7, session.CurrentCue?.Text ?? "<none>")));
					}
				}
			}
			Plugin.Instance?.SyncCaptionOverlay();
		}
		catch (Exception arg)
		{
			ManualLogSource? log2 = Plugin.Log;
			if (log2 != null)
			{
				log2.LogWarning((object)$"[cassette] update postfix failed: {arg}");
			}
			Plugin.Session = null;
			Plugin.Instance?.SyncCaptionOverlay();
		}
	}

	private static bool IsMediaClockFrozen(ActiveSession session, double? mediaTime, double frameDelta)
	{
		if (!mediaTime.HasValue || frameDelta <= 0.0)
		{
			session.FrozenElapsed = 0.0;
			return false;
		}
		double value = mediaTime.Value;
		if (value <= 0.05)
		{
			session.HasMediaTime = true;
			session.LastMediaTime = value;
			session.FrozenElapsed = 0.0;
			return false;
		}
		if (!session.HasMediaTime)
		{
			session.HasMediaTime = true;
			session.LastMediaTime = value;
			session.FrozenElapsed = 0.0;
			return false;
		}
		bool num = value < session.LastMediaTime - 0.5;
		bool flag = Math.Abs(value - session.LastMediaTime) > 0.02;
		if (num || flag)
		{
			session.LastMediaTime = value;
			session.FrozenElapsed = 0.0;
			return false;
		}
		session.FrozenElapsed += frameDelta;
		return session.FrozenElapsed >= 0.2;
	}

	private static double? TryGetMediaTime(object loader, ActiveSession session)
	{
		object cassetteAudioSource = session.CassetteAudioSource;
		if (cassetteAudioSource != null && Convert.ToBoolean(Reflection.ReadProperty(cassetteAudioSource, "isPlaying") ?? ((object)false)))
		{
			object obj = Reflection.ReadProperty(cassetteAudioSource, "time");
			if (obj != null)
			{
				return Convert.ToDouble(obj);
			}
		}
		object obj2 = Reflection.ReadValue(loader, "screenPlayer");
		if (obj2 != null)
		{
			object obj3 = Reflection.ReadProperty(obj2, "clip");
			if (obj3 != null)
			{
				session.ClipName = UnityNames.ObjectName(obj3);
			}
			object obj4 = Reflection.ReadProperty(obj2, "time");
			if (obj4 != null)
			{
				return Convert.ToDouble(obj4);
			}
		}
		object obj5 = Reflection.ReadProperty(Reflection.ReadValue(loader, "audioPlayer"), "time");
		if (obj5 != null)
		{
			return Convert.ToDouble(obj5);
		}
		return null;
	}

	public static void TapeEndedPostfix(object __instance)
	{
		if (Plugin.Session != null && __instance == Plugin.Session.Loader)
		{
			Plugin.Session.CurrentCue = null;
			Plugin.Session = null;
			Plugin.Instance?.SyncCaptionOverlay();
		}
	}

	public static void ShipReadyToLandPostfix()
	{
		ActiveSession session = Plugin.Session;
		if (session != null)
		{
			session.CurrentCue = null;
			session.FrozenElapsed = 0.0;
			Plugin.Session = null;
			ManualLogSource? log = Plugin.Log;
			if (log != null)
			{
				log.LogInfo((object)("[cassette] orbit reset clip='" + session.ClipName + "'; subtitle session cleared."));
			}
		}
		Plugin.Instance?.SyncCaptionOverlay();
	}
}
