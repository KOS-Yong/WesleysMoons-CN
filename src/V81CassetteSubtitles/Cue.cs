using Newtonsoft.Json;

namespace V81CassetteSubtitles;

internal sealed class Cue
{
	[JsonProperty("start")]
	public double Start { get; set; }

	[JsonProperty("end")]
	public double End { get; set; }

	[JsonProperty("text")]
	public string Text { get; set; } = string.Empty;

}
