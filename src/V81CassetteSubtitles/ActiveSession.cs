namespace V81CassetteSubtitles;

internal sealed class ActiveSession
{
	public object Loader { get; }

	public SubtitleProfile Profile { get; private set; }

	public string ItemName { get; }

	public string LoaderName { get; }

	public string ClipName { get; set; }

	public object? CassetteAudioSource { get; }

	public double PlaybackTime { get; set; }

	public double ElapsedRealtime { get; set; }

	public double LastMediaTime { get; set; } = -1.0;


	public bool HasMediaTime { get; set; }

	public double FrozenElapsed { get; set; }

	public int LastLoggedSecond { get; set; } = -1;


	public Cue? CurrentCue { get; set; }

	public ActiveSession(object loader, SubtitleProfile profile, string itemName, string loaderName, string clipName, object? cassetteAudioSource)
	{
		Loader = loader;
		Profile = profile;
		ItemName = itemName;
		LoaderName = loaderName;
		ClipName = clipName;
		CassetteAudioSource = cassetteAudioSource;
	}

	public void RebindProfile(SubtitleProfile profile)
	{
		Profile = profile;
		CurrentCue = null;
		LastLoggedSecond = -1;
		HasMediaTime = false;
		FrozenElapsed = 0.0;
	}
}
