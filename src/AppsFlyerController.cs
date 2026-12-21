using System.Collections.Generic;
using AppsFlyerSDK;
using UnityEngine;

public class AppsFlyerController : MonoBehaviour, IAppsFlyerConversionData
{
	private bool isSetUp;

	private bool isDebug;

	private static AppsFlyerController _003CInstance_003Ek__BackingField;

	public const string appsFlyerDevKey_EU = "Cn3nHZLTH9ZyRBy7KWBMkQ";

	public const string appsFlyerIOSAppstoreID_EU = "1499328884";

	public const string appsFlyerDevKey_CHINA = "";

	public const string appsFlyerIOSAppstoreID_CHINA = "Cn3nHZLTH9ZyRBy7KWBMkQ";

	public static AppsFlyerController Instance
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	public void SetupAppsFlyer()
	{
		throw null;
	}

	public void SetupAppsFlyerMethod()
	{
		throw null;
	}

	private void SetupAppsFlyerSoccerManager()
	{
		throw null;
	}

	private void SetupAppsFlyerCrazySports()
	{
		throw null;
	}

	public void SetCustomerUserID(string customerID)
	{
		throw null;
	}

	public void TrackEvent(string eventName, string paramName, string paramValue)
	{
		throw null;
	}

	public void TrackEvent(string eventName, Dictionary<string, string> eventDictionary)
	{
		throw null;
	}

	public void TrackValuelessEvent(string eventName)
	{
		throw null;
	}

	public void onConversionDataSuccess(string conversionData)
	{
		throw null;
	}

	public void onConversionDataFail(string error)
	{
		throw null;
	}

	public void onAppOpenAttribution(string attributionData)
	{
		throw null;
	}

	public void onAppOpenAttributionFailure(string error)
	{
		throw null;
	}

	public AppsFlyerController()
	{
		throw null;
	}
}
