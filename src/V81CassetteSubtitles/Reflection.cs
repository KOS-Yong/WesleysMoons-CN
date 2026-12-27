using System;
using System.Reflection;

namespace V81CassetteSubtitles;

internal static class Reflection
{
	private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	public static FieldInfo? FindField(object? target, string name)
	{
		if (target == null)
		{
			return null;
		}
		Type type = target.GetType();
		while (type != null)
		{
			FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				return field;
			}
			type = type.BaseType;
		}
		return null;
	}

	public static object? ReadValue(object? target, string fieldName)
	{
		return FindField(target, fieldName)?.GetValue(target);
	}

	public static void WriteValue(object? target, string fieldName, object? value)
	{
		FieldInfo fieldInfo = FindField(target, fieldName);
		if (fieldInfo != null)
		{
			fieldInfo.SetValue(target, value);
		}
	}

	public static string? ReadString(object? target, string fieldName)
	{
		return ReadValue(target, fieldName) as string;
	}

	public static object? ReadProperty(object? target, string propertyName)
	{
		return target?.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(target);
	}
}
