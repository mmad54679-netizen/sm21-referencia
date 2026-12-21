using System.Collections.Generic;
using UnityEngine;

public class IronSourceConfig
{
	private const string unsupportedPlatformStr = "Unsupported Platform";

	private static IronSourceConfig _instance;

	private static AndroidJavaObject _androidBridge;

	private static readonly string AndroidBridge;

	public static IronSourceConfig Instance
	{
		get
		{
			throw null;
		}
	}

	public IronSourceConfig()
	{
		throw null;
	}

	public void setLanguage(string language)
	{
		throw null;
	}

	public void setClientSideCallbacks(bool status)
	{
		throw null;
	}

	public void setRewardedVideoCustomParams(Dictionary<string, string> rewardedVideoCustomParams)
	{
		throw null;
	}

	public void setOfferwallCustomParams(Dictionary<string, string> offerwallCustomParams)
	{
		throw null;
	}

	static IronSourceConfig()
	{
		throw null;
	}
}
