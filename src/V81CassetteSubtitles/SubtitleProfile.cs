using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BepInEx.Logging;
using Newtonsoft.Json;

namespace V81CassetteSubtitles;

internal sealed class SubtitleProfile
{
	[JsonProperty("id")]
	public string Id { get; set; } = string.Empty;


	[JsonProperty("sourceType")]
	public string SourceType { get; set; } = "cassette";


	[JsonProperty("itemNameRegex")]
	public string ItemNameRegex { get; set; } = string.Empty;


	[JsonProperty("objectNameRegex")]
	public string ObjectNameRegex { get; set; } = string.Empty;


	[JsonProperty("loaderNameRegex")]
	public string LoaderNameRegex { get; set; } = string.Empty;


	[JsonProperty("clipNameRegex")]
	public string ClipNameRegex { get; set; } = string.Empty;


	[JsonProperty("timeOffset")]
	public double TimeOffset { get; set; }

	[JsonProperty("cues")]
	public List<Cue> Cues { get; set; } = new List<Cue>();


	[JsonIgnore]
	private Regex? ItemMatcher { get; set; }

	[JsonIgnore]
	private Regex? ObjectMatcher { get; set; }

	[JsonIgnore]
	private Regex? LoaderMatcher { get; set; }

	[JsonIgnore]
	private Regex? ClipMatcher { get; set; }

	public void Compile()
	{
		ItemMatcher = CompilePattern(ItemNameRegex, "item");
		ObjectMatcher = CompilePattern(ObjectNameRegex, "object");
		LoaderMatcher = CompilePattern(LoaderNameRegex, "loader");
		ClipMatcher = CompilePattern(ClipNameRegex, "clip");
	}

	public bool Matches(string itemName, string loaderName, string clipName)
	{
		if (IsMatch(ItemMatcher, ItemNameRegex, itemName) && IsMatch(LoaderMatcher, LoaderNameRegex, loaderName))
		{
			return IsMatch(ClipMatcher, ClipNameRegex, clipName);
		}
		return false;
	}

	public bool MatchesAudio(string objectName, string clipName)
	{
		if (IsMatch(ObjectMatcher, ObjectNameRegex, objectName))
		{
			return IsMatch(ClipMatcher, ClipNameRegex, clipName);
		}
		return false;
	}

	public Cue? FindCue(double time)
	{
		Cue cue = null;
		foreach (Cue cue2 in Cues)
		{
			if (time >= cue2.Start && time <= cue2.End && (cue == null || cue2.Start >= cue.Start))
			{
				cue = cue2;
			}
		}
		return cue;
	}

	private static Regex? CompilePattern(string pattern, string label)
	{
		if (string.IsNullOrWhiteSpace(pattern))
		{
			return null;
		}
		try
		{
			return new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}
		catch (ArgumentException ex)
		{
			ManualLogSource? log = Plugin.Log;
			if (log != null)
			{
				log.LogError((object)("Invalid " + label + " regex '" + pattern + "': " + ex.Message));
			}
			return null;
		}
	}

	private static bool IsMatch(Regex? matcher, string pattern, string value)
	{
		if (string.IsNullOrWhiteSpace(pattern))
		{
			return true;
		}
		return matcher?.IsMatch(value ?? string.Empty) ?? false;
	}
}
