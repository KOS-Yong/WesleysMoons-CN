using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace V81CassetteSubtitles;

internal static class AudioPlaybackHooks
{
	private static float _nextScanTime;

	private static readonly HashSet<string> DiagnosedPlaybackKeys = new HashSet<string>();

	private static readonly Dictionary<int, AudioClip> LastDialogueClip = new Dictionary<int, AudioClip>();

	private static readonly Regex RecorderNamePattern = new Regex("Forgotten\\s*Log|Tape\\s*Player\\s*Log|Scientist\\s*Log|Cunningham\\s*Log|JNoisemakerProp", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly HashSet<string> ExportedClipKeys = new HashSet<string>();

	public static void Tick()
	{
		AudioPlaybackSession audioSession = Plugin.AudioSession;
		if (audioSession != null)
		{
			UpdateSession(audioSession);
		}
		else if (!(Time.realtimeSinceStartup < _nextScanTime))
		{
			_nextScanTime = Time.realtimeSinceStartup + 0.25f;
			ScanForAudio();
		}
	}

	public static void RebindActiveProfile()
	{
		AudioPlaybackSession audioSession = Plugin.AudioSession;
		if (audioSession == null)
		{
			return;
		}
		foreach (SubtitleProfile profile in Plugin.Database.Profiles)
		{
			if (string.Equals(profile.SourceType, "audio", StringComparison.OrdinalIgnoreCase) && profile.MatchesAudio(audioSession.ObjectName, audioSession.ClipName))
			{
				audioSession.RebindProfile(profile);
				ManualLogSource? log = Plugin.Log;
				if (log != null)
				{
					log.LogInfo((object)("[audio] reloaded profile '" + profile.Id + "' for clip='" + audioSession.ClipName + "'."));
				}
				break;
			}
		}
	}

	public static void PlayOneShotPostfix(AudioSource? __instance, AudioClip? clip)
	{
		if ((Object)(object)__instance == (Object)null)
		{
			return;
		}
		if ((Object)(object)clip == (Object)null)
		{
			ConfigEntry<bool>? logAudioDiagnosticsEntry = Plugin.LogAudioDiagnosticsEntry;
			if (logAudioDiagnosticsEntry == null || !logAudioDiagnosticsEntry.Value)
			{
				return;
			}
			string item = "null-oneshot|" + ((Object)((Component)__instance).gameObject).name;
			if (DiagnosedPlaybackKeys.Add(item))
			{
				ManualLogSource? log = Plugin.Log;
				if (log != null)
				{
					log.LogWarning((object)("[audio-diag] PlayOneShot with null clip object='" + ((Object)((Component)__instance).gameObject).name + "'."));
				}
			}
		}
		else
		{
			HandleObservedPlayback(__instance, clip, "PlayOneShot");
		}
	}

	public static void PlayPostfix(AudioSource? __instance)
	{
		if (!((Object)(object)__instance == (Object)null) && !((Object)(object)__instance.clip == (Object)null))
		{
			HandleObservedPlayback(__instance, __instance.clip, "Play");
		}
	}

	private static void HandleObservedPlayback(AudioSource source, AudioClip clip, string transport)
	{
		string text = (((Object)(object)((Component)source).gameObject != (Object)null) ? ((Object)((Component)source).gameObject).name : string.Empty);
		foreach (SubtitleProfile profile in Plugin.Database.Profiles)
		{
			if (string.Equals(profile.SourceType, "audio", StringComparison.OrdinalIgnoreCase) && profile.MatchesAudio(text, ((Object)clip).name))
			{
				RememberDialogueClip(source, clip);
				StartSession(source, clip, profile, text);
				return;
			}
		}
		bool flag = Plugin.LogAudioDiagnosticsEntry?.Value ?? false;
		bool flag2 = Plugin.CaptureAudioEntry?.Value ?? false;
		if (!flag && !flag2)
		{
			return;
		}
		string item = $"{transport}|{text}|{((Object)clip).name}|{clip.length:F2}|{clip.frequency}";
		bool num = Regex.IsMatch(text + " " + ((Object)clip).name, "tape|player|log|record|research|message|radio|cassette|wipeout|harrington|geoffrey|cunningham", RegexOptions.IgnoreCase);
		bool flag3 = clip.length >= 5f;
		if (!num && !flag3)
		{
			return;
		}
		if (flag && DiagnosedPlaybackKeys.Add(item))
		{
			ManualLogSource? log = Plugin.Log;
			if (log != null)
			{
				log.LogInfo((object)("[audio-diag] " + transport + " object='" + text + "' clip='" + ((Object)clip).name + "' " + $"duration={clip.length:F2}s frequency={clip.frequency} channels={clip.channels}."));
			}
		}
		if (flag2 && clip.length >= 3f)
		{
			ExportClipOnce(text, clip);
		}
	}

	private static void ExportClipOnce(string objectName, AudioClip clip)
	{
		string item = $"{objectName}|{((Object)clip).name}|{clip.length:F2}|{clip.frequency}";
		if (!ExportedClipKeys.Add(item))
		{
			return;
		}
		try
		{
			string text = Path.Combine(Paths.PluginPath, "V81CassetteSubtitles", "captured-audio");
			Directory.CreateDirectory(text);
			string text2 = Regex.Replace(objectName + "__" + ((Object)clip).name, "[^A-Za-z0-9_.-]+", "_");
			if (text2.Length > 72)
			{
				text2 = text2.Substring(0, 72);
			}
			string text3 = Path.Combine(text, $"{text2}_{Math.Round(clip.length)}s_{clip.frequency}hz.wav");
			if (!File.Exists(text3))
			{
				clip.LoadAudioData();
				float[] array = new float[clip.samples * clip.channels];
				clip.GetData(array, 0);
				WritePcm16Wav(text3, array, clip.frequency, clip.channels);
				ManualLogSource? log = Plugin.Log;
				if (log != null)
				{
					log.LogInfo((object)("[audio-diag] exported '" + ((Object)clip).name + "' to " + text3));
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource? log2 = Plugin.Log;
			if (log2 != null)
			{
				log2.LogWarning((object)("[audio-diag] export failed for '" + ((Object)clip).name + "': " + ex.Message));
			}
		}
	}

	private static void WritePcm16Wav(string path, float[] samples, int sampleRate, int channels)
	{
		using FileStream output = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		int num = 16;
		int num2 = channels * num / 8;
		int value = sampleRate * num2;
		int num3 = samples.Length * 2;
		binaryWriter.Write(new byte[4] { 82, 73, 70, 70 });
		binaryWriter.Write(36 + num3);
		binaryWriter.Write(new byte[4] { 87, 65, 86, 69 });
		binaryWriter.Write(new byte[4] { 102, 109, 116, 32 });
		binaryWriter.Write(16);
		binaryWriter.Write((short)1);
		binaryWriter.Write((short)channels);
		binaryWriter.Write(sampleRate);
		binaryWriter.Write(value);
		binaryWriter.Write((short)num2);
		binaryWriter.Write((short)num);
		binaryWriter.Write(new byte[4] { 100, 97, 116, 97 });
		binaryWriter.Write(num3);
		for (int i = 0; i < samples.Length; i++)
		{
			float num4 = Mathf.Clamp(samples[i], -1f, 1f);
			binaryWriter.Write((short)Math.Round(num4 * 32767f));
		}
	}

	public static void NoisemakerActivatePostfix(object __instance)
	{
		try
		{
			Component val = (Component)((__instance is Component) ? __instance : null);
			if (val == null)
			{
				return;
			}
			float num = Convert.ToSingle(Reflection.ReadValue(__instance, "lastUsedTime") ?? ((object)(-999f)));
			if (Math.Abs(Time.realtimeSinceStartup - num) > 0.1f)
			{
				return;
			}
			object? obj = Reflection.ReadValue(__instance, "noiseAudio");
			AudioSource val2 = (AudioSource)((obj is AudioSource) ? obj : null);
			IList list = Reflection.ReadValue(__instance, "noiseSFX") as IList;
			if ((Object)(object)val2 == (Object)null || list == null || list.Count == 0)
			{
				return;
			}
			string objectName = (((Object)(object)val.gameObject != (Object)null) ? ((Object)val.gameObject).name : string.Empty);
			foreach (object item in list)
			{
				AudioClip val3 = (AudioClip)((item is AudioClip) ? item : null);
				if (val3 == null)
				{
					continue;
				}
				foreach (SubtitleProfile profile in Plugin.Database.Profiles)
				{
					if (string.Equals(profile.SourceType, "audio", StringComparison.OrdinalIgnoreCase) && profile.MatchesAudio(objectName, ((Object)val3).name))
					{
						RememberDialogueClip(val2, val3);
						StartSession(val2, val3, profile, objectName);
						return;
					}
				}
			}
		}
		catch (Exception arg)
		{
			ManualLogSource? log = Plugin.Log;
			if (log != null)
			{
				log.LogWarning((object)$"[audio] noisemaker activate postfix failed: {arg}");
			}
		}
	}

	private static bool IsRecorderLike(string objectName, string typeName)
	{
		if (!RecorderNamePattern.IsMatch(objectName))
		{
			return RecorderNamePattern.IsMatch(typeName);
		}
		return true;
	}

	private static void RememberDialogueClip(AudioSource source, AudioClip clip)
	{
		try
		{
			LastDialogueClip[((Object)source).GetInstanceID()] = clip;
		}
		catch
		{
		}
	}

	private static bool RecorderAudioIsUsable(object instance, out AudioSource? audio, out AudioClip? clip)
	{
		audio = null;
		clip = null;
		try
		{
			object? obj = Reflection.ReadValue(instance, "noiseAudio");
			audio = (AudioSource?)((obj is AudioSource) ? obj : null);
			IList list = Reflection.ReadValue(instance, "noiseSFX") as IList;
			if ((Object)(object)audio == (Object)null || list == null || list.Count == 0)
			{
				return false;
			}
			if (!(Reflection.ReadValue(instance, "noiseSFXFar") is IList { Count: not 0 }))
			{
				Reflection.WriteValue(instance, "noiseAudioFar", null);
			}
			foreach (object item in list)
			{
				AudioClip val = (AudioClip)((item is AudioClip) ? item : null);
				if (val != null && (Object)(object)val != (Object)null)
				{
					clip = val;
					return true;
				}
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	public static bool RecorderInteractLeftRightPrefix(object? __instance, bool right)
	{
		try
		{
			if (!right)
			{
				ToggleRecorder(__instance, allowOriginal: false);
			}
		}
		catch
		{
		}
		return true;
	}

	private static bool ToggleRecorder(object? __instance, bool allowOriginal)
	{
		try
		{
			Component val = (Component)((__instance is Component) ? __instance : null);
			if (val == null)
			{
				return true;
			}
			string text = (((Object)(object)val.gameObject != (Object)null) ? ((Object)val.gameObject).name : string.Empty);
			string name = __instance.GetType().Name;
			if (!IsRecorderLike(text, name))
			{
				return true;
			}
			AudioSource[] componentsInChildren = val.GetComponentsInChildren<AudioSource>(true);
			bool flag = false;
			AudioSource[] array = componentsInChildren;
			foreach (AudioSource val2 in array)
			{
				if ((Object)(object)val2 != (Object)null && IsActiveSource(val2))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				array = componentsInChildren;
				foreach (AudioSource val3 in array)
				{
					if (!((Object)(object)val3 == (Object)null))
					{
						val3.Stop();
						AudioPlaybackSession audioSession = Plugin.AudioSession;
						if (audioSession != null && audioSession.Source == val3)
						{
							EndSession(audioSession);
						}
					}
				}
				ManualLogSource? log = Plugin.Log;
				if (log != null)
				{
					log.LogInfo((object)("[interaction-guard] stopped recorder audio on '" + text + "' (" + name + ")."));
				}
				return false;
			}
			array = componentsInChildren;
			foreach (AudioSource val4 in array)
			{
				if (!((Object)(object)val4 == (Object)null) && LastDialogueClip.TryGetValue(((Object)val4).GetInstanceID(), out AudioClip value) && (Object)(object)value != (Object)null)
				{
					val4.PlayOneShot(value);
					ManualLogSource? log2 = Plugin.Log;
					if (log2 != null)
					{
						log2.LogInfo((object)("[interaction-guard] restarted recorder clip '" + ((Object)value).name + "' on '" + text + "'."));
					}
					return false;
				}
			}
			if (RecorderAudioIsUsable(__instance, out AudioSource audio, out AudioClip clip))
			{
				if (allowOriginal)
				{
					ManualLogSource? log3 = Plugin.Log;
					if (log3 != null)
					{
						log3.LogInfo((object)("[interaction-guard] allowing first recorder activation on '" + text + "' (" + name + "); clip='" + ((clip != null) ? ((Object)clip).name : null) + "'."));
					}
					return true;
				}
				if ((Object)(object)audio != (Object)null && (Object)(object)clip != (Object)null)
				{
					audio.PlayOneShot(clip);
					ManualLogSource? log4 = Plugin.Log;
					if (log4 != null)
					{
						log4.LogInfo((object)("[interaction-guard] started recorder clip '" + ((Object)clip).name + "' on left-click '" + text + "' (" + name + ")."));
					}
					return false;
				}
			}
			ManualLogSource? log5 = Plugin.Log;
			if (log5 != null)
			{
				log5.LogInfo((object)("[interaction-guard] skipped broken recorder activation on '" + text + "' (" + name + ")."));
			}
			return false;
		}
		catch (Exception arg)
		{
			ManualLogSource? log6 = Plugin.Log;
			if (log6 != null)
			{
				log6.LogWarning((object)$"[interaction-guard] toggle failed: {arg}");
			}
			return true;
		}
		static bool IsActiveSource(AudioSource source)
		{
			if (!source.isPlaying)
			{
				AudioPlaybackSession audioSession2 = Plugin.AudioSession;
				if (audioSession2 != null)
				{
					return audioSession2.Source == source;
				}
				return false;
			}
			return true;
		}
	}

	public static bool RecorderActivationPrefix(object? __instance, bool used, bool buttonDown)
	{
		return ToggleRecorder(__instance, allowOriginal: true);
	}

	public static Exception? RecorderActivationGuardFinalizer(object? __instance, Exception? __exception)
	{
		if (!(__exception is IndexOutOfRangeException))
		{
			return __exception;
		}
		string text = string.Empty;
		string text2 = __instance?.GetType().Name ?? string.Empty;
		try
		{
			Component val = (Component)((__instance is Component) ? __instance : null);
			if (val != null)
			{
				text = (((Object)(object)val.gameObject != (Object)null) ? ((Object)val.gameObject).name : string.Empty);
			}
		}
		catch
		{
			text = string.Empty;
		}
		if (!IsRecorderLike(text, text2))
		{
			return __exception;
		}
		ManualLogSource? log = Plugin.Log;
		if (log != null)
		{
			log.LogWarning((object)("[interaction-guard] suppressed IndexOutOfRange on '" + text + "' (" + text2 + "): " + __exception.Message));
		}
		return null;
	}

	private static void ScanForAudio()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		AudioSource val = null;
		AudioClip val2 = null;
		SubtitleProfile subtitleProfile = null;
		string objectName = string.Empty;
		float num = float.MaxValue;
		AudioSource[] array = Resources.FindObjectsOfTypeAll<AudioSource>();
		Camera main = Camera.main;
		Vector3 val3 = (((Object)(object)main != (Object)null) ? ((Component)main).transform.position : Vector3.zero);
		AudioSource[] array2 = array;
		foreach (AudioSource val4 in array2)
		{
			if ((Object)(object)val4 == (Object)null || !((Behaviour)val4).isActiveAndEnabled || !val4.isPlaying)
			{
				continue;
			}
			Scene scene = ((Component)val4).gameObject.scene;
			if (!((Scene)(ref scene)).IsValid() || (Object)(object)val4.clip == (Object)null)
			{
				continue;
			}
			string name = ((Object)((Component)val4).gameObject).name;
			string name2 = ((Object)val4.clip).name;
			foreach (SubtitleProfile profile in Plugin.Database.Profiles)
			{
				if (string.Equals(profile.SourceType, "audio", StringComparison.OrdinalIgnoreCase) && profile.MatchesAudio(name, name2))
				{
					float num2 = (((Object)(object)main == (Object)null) ? 0f : Vector3.Distance(val3, ((Component)val4).transform.position));
					if (subtitleProfile == null || num2 < num)
					{
						val = val4;
						val2 = val4.clip;
						subtitleProfile = profile;
						objectName = name;
						num = num2;
					}
					break;
				}
			}
		}
		if (!((Object)(object)val == (Object)null) && !((Object)(object)val2 == (Object)null) && subtitleProfile != null)
		{
			StartSession(val, val2, subtitleProfile, objectName);
		}
	}

	private static void StartSession(AudioSource source, AudioClip clip, SubtitleProfile profile, string objectName)
	{
		AudioPlaybackSession audioSession = Plugin.AudioSession;
		if (audioSession != null && audioSession.Source == source && string.Equals(audioSession.ClipName, ((Object)clip).name, StringComparison.OrdinalIgnoreCase))
		{
			audioSession.Restart();
			return;
		}
		float num = ((source.pitch <= 0.01f) ? 1f : source.pitch);
		Plugin.AudioSession = new AudioPlaybackSession(source, profile, objectName, ((Object)clip).name, clip.length, num);
		ActiveSession session = Plugin.Session;
		if (session != null)
		{
			session.CurrentCue = null;
		}
		ManualLogSource? log = Plugin.Log;
		if (log != null)
		{
			log.LogInfo((object)("[audio] play object='" + objectName + "' clip='" + ((Object)clip).name + "' " + $"profile='{profile.Id}' duration={clip.length:F2} pitch={num:F2} " + $"cues={profile.Cues.Count}"));
		}
		Plugin.Instance?.SyncCaptionOverlay();
	}

	private static void UpdateSession(AudioPlaybackSession session)
	{
		object source = session.Source;
		AudioSource val = (AudioSource)((source is AudioSource) ? source : null);
		if ((Object)(object)val == (Object)null || !Object.op_Implicit((Object)(object)val) || !((Behaviour)val).isActiveAndEnabled)
		{
			EndSession(session);
			return;
		}
		if (Plugin.Database.HideWhenPaused && !val.isPlaying)
		{
			session.CurrentCue = null;
			EndSession(session);
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float num2 = (session.Pitch = ((val.pitch <= 0.01f) ? 1f : val.pitch));
		session.ElapsedRealtime += unscaledDeltaTime;
		session.ScaledElapsed += unscaledDeltaTime * num2;
		double num3 = val.time;
		if (num3 < session.LastMediaTime - 0.5)
		{
			session.ElapsedRealtime = 0.0;
			session.ScaledElapsed = 0.0;
		}
		session.LastMediaTime = num3;
		double num4 = session.ScaledElapsed;
		if (num3 >= -0.25 && session.Duration > 0.0 && num3 <= session.Duration + 1.0 && Math.Abs(num3 - session.ScaledElapsed) <= 3.0)
		{
			num4 = num3;
		}
		bool num5 = session.Duration > 0.0 && num4 >= session.Duration + 0.25;
		bool flag = !val.isPlaying && session.ElapsedRealtime > 0.5;
		if (num5 || flag)
		{
			EndSession(session);
			return;
		}
		double num7 = (session.PlaybackTime = num4 + session.Profile.TimeOffset);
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
					log.LogInfo((object)($"[audio-time] clip='{session.ClipName}' elapsed={session.ElapsedRealtime:F2} " + $"scaled={session.ScaledElapsed:F2} media={num3:F2} " + string.Format("lookup={0:F2} cue='{1}'", num7, session.CurrentCue?.Text ?? "<none>")));
				}
			}
		}
		Plugin.Instance?.SyncCaptionOverlay();
	}

	private static void EndSession(AudioPlaybackSession session)
	{
		if (Plugin.AudioSession == session)
		{
			session.CurrentCue = null;
			Plugin.AudioSession = null;
			Plugin.Instance?.SyncCaptionOverlay();
			ManualLogSource? log = Plugin.Log;
			if (log != null)
			{
				log.LogInfo((object)("[audio] stop clip='" + session.ClipName + "'."));
			}
		}
	}
}
