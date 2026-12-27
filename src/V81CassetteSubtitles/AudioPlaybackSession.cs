namespace V81CassetteSubtitles;

internal sealed class AudioPlaybackSession
{
	public object Source { get; }

	public SubtitleProfile Profile { get; private set; }

	public string ObjectName { get; }

	public string ClipName { get; }

	public double Duration { get; }

	public float Pitch { get; set; }

	public double PlaybackTime { get; set; }

	public double ElapsedRealtime { get; set; }

	public double ScaledElapsed { get; set; }

	public double LastMediaTime { get; set; } = -1.0;


	public int LastLoggedSecond { get; set; } = -1;


	public Cue? CurrentCue { get; set; }

	public AudioPlaybackSession(object source, SubtitleProfile profile, string objectName, string clipName, double duration, float pitch)
	{
		Source = source;
		Profile = profile;
		ObjectName = objectName;
		ClipName = clipName;
		Duration = duration;
		Pitch = pitch;
	}

	public void Restart()
	{
		PlaybackTime = 0.0;
		ElapsedRealtime = 0.0;
		ScaledElapsed = 0.0;
		LastMediaTime = -1.0;
		LastLoggedSecond = -1;
		CurrentCue = null;
	}

	public void RebindProfile(SubtitleProfile profile)
	{
		Profile = profile;
		CurrentCue = null;
		LastLoggedSecond = -1;
	}
}
