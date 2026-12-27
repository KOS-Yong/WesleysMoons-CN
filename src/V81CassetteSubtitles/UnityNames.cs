using UnityEngine;

namespace V81CassetteSubtitles;

internal static class UnityNames
{
	public static string GameObjectName(object componentOrObject)
	{
		Component val = (Component)((componentOrObject is Component) ? componentOrObject : null);
		if (val != null)
		{
			if (!((Object)(object)val.gameObject != (Object)null))
			{
				return string.Empty;
			}
			return ((Object)val.gameObject).name;
		}
		return ObjectName(componentOrObject);
	}

	public static string ObjectName(object? unityObject)
	{
		Object val = (Object)((unityObject is Object) ? unityObject : null);
		if (val == null)
		{
			return string.Empty;
		}
		return val.name;
	}

	public static string CassetteClipName(object cassette)
	{
		string text = ObjectName(Reflection.ReadValue(cassette, "Video"));
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return ObjectName(Reflection.ReadProperty(Reflection.ReadValue(cassette, "AudioLog"), "clip"));
	}
}
