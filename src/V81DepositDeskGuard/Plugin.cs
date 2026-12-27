using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace V81DepositDeskGuard;

[BepInPlugin("local.v81.depositdeskguard", "V81 Deposit Desk Null Guard", "1.1.0")]
public sealed class Plugin : BaseUnityPlugin
{
	public const string PluginGuid = "local.v81.depositdeskguard";

	public const string PluginName = "V81 Deposit Desk Null Guard";

	public const string PluginVersion = "1.1.0";

	internal static ManualLogSource? Log;

	private void Awake()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0034: Expected O, but got Unknown
		Log = ((BaseUnityPlugin)this).Logger;
		Harmony val = new Harmony("local.v81.depositdeskguard");
		TryPatch(val, "SetCompanyMood", "SetCompanyMoodPrefix");
		TryPatch(val, "UpdateEffects", "UpdateEffectsPrefix");
		Log.LogInfo((object)"V81 Deposit Desk Null Guard loaded (fallback mood mode).");
	}

	private static void TryPatch(Harmony harmony, string targetMethodName, string prefixMethodName)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		try
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(DepositItemsDesk), targetMethodName, (Type[])null, (Type[])null);
			MethodInfo methodInfo2 = AccessTools.Method(typeof(DepositDeskPatches), prefixMethodName, (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				ManualLogSource? log = Log;
				if (log != null)
				{
					log.LogWarning((object)("DepositItemsDesk." + targetMethodName + " was not found; this game version may not need this guard."));
				}
			}
			else if (methodInfo2 == null)
			{
				ManualLogSource? log2 = Log;
				if (log2 != null)
				{
					log2.LogError((object)("Guard prefix " + prefixMethodName + " was not found."));
				}
			}
			else
			{
				harmony.Patch((MethodBase)methodInfo, new HarmonyMethod(methodInfo2), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
		catch (Exception arg)
		{
			ManualLogSource? log3 = Log;
			if (log3 != null)
			{
				log3.LogError((object)$"Failed to patch DepositItemsDesk.{targetMethodName}: {arg}");
			}
		}
	}
}
