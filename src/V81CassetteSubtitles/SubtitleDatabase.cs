using System.Collections.Generic;
using Newtonsoft.Json;

namespace V81CassetteSubtitles;

internal sealed class SubtitleDatabase
{
	[JsonProperty("enabled")]
	public bool Enabled { get; set; } = true;


	[JsonProperty("fontSize")]
	public int FontSize { get; set; } = 22;


	[JsonProperty("bottomMargin")]
	public float BottomMargin { get; set; } = 112f;


	[JsonProperty("outline")]
	public bool Outline { get; set; } = true;


	[JsonProperty("debugLogging")]
	public bool DebugLogging { get; set; }

	[JsonProperty("hideWhenPaused")]
	public bool HideWhenPaused { get; set; } = true;


	[JsonProperty("latestCueOnly")]
	public bool LatestCueOnly { get; set; } = true;


	[JsonProperty("profiles")]
	public List<SubtitleProfile> Profiles { get; set; } = new List<SubtitleProfile>();


	[JsonIgnore]
	public int TotalCueCount { get; private set; }

	public void Compile()
	{
		TotalCueCount = 0;
		foreach (SubtitleProfile profile in Profiles)
		{
			profile.Compile();
			TotalCueCount += profile.Cues.Count;
		}
	}
}
