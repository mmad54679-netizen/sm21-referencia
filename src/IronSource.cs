using System.Collections.Generic;

public class IronSource : IronSourceIAgent
{
	private IronSourceIAgent _platformAgent;

	private static IronSource _instance;

	private const string UNITY_PLUGIN_VERSION = "7.1.0.2-r";

	private static bool isUnsupportedPlatform;

	public static IronSource Agent
	{
		get
		{
			throw null;
		}
	}

	private IronSource()
	{
		throw null;
	}

	public static string pluginVersion()
	{
		throw null;
	}

	public static string unityVersion()
	{
		throw null;
	}

	public static void setUnsupportedPlatform()
	{
		throw null;
	}

	public void onApplicationPause(bool pause)
	{
		throw null;
	}

	public void setMediationSegment(string segment)
	{
		throw null;
	}

	public string getAdvertiserId()
	{
		throw null;
	}

	public void validateIntegration()
	{
		throw null;
	}

	public void shouldTrackNetworkState(bool track)
	{
		throw null;
	}

	public bool setDynamicUserId(string dynamicUserId)
	{
		throw null;
	}

	public void setAdaptersDebug(bool enabled)
	{
		throw null;
	}

	public void setMetaData(string key, string value)
	{
		throw null;
	}

	public void setMetaData(string key, string[] values)
	{
		throw null;
	}

	public void setUserId(string userId)
	{
		throw null;
	}

	public void init(string appKey)
	{
		throw null;
	}

	public void init(string appKey, string[] adUnits)
	{
		throw null;
	}

	public void initISDemandOnly(string appKey, string[] adUnits)
	{
		throw null;
	}

	public void showRewardedVideo()
	{
		throw null;
	}

	public void showRewardedVideo(string placementName)
	{
		throw null;
	}

	public IronSourcePlacement getPlacementInfo(string placementName)
	{
		throw null;
	}

	public bool isRewardedVideoAvailable()
	{
		throw null;
	}

	public bool isRewardedVideoPlacementCapped(string placementName)
	{
		throw null;
	}

	public void setRewardedVideoServerParams(Dictionary<string, string> parameters)
	{
		throw null;
	}

	public void clearRewardedVideoServerParams()
	{
		throw null;
	}

	public void showISDemandOnlyRewardedVideo(string instanceId)
	{
		throw null;
	}

	public void loadISDemandOnlyRewardedVideo(string instanceId)
	{
		throw null;
	}

	public bool isISDemandOnlyRewardedVideoAvailable(string instanceId)
	{
		throw null;
	}

	public void loadInterstitial()
	{
		throw null;
	}

	public void showInterstitial()
	{
		throw null;
	}

	public void showInterstitial(string placementName)
	{
		throw null;
	}

	public bool isInterstitialReady()
	{
		throw null;
	}

	public bool isInterstitialPlacementCapped(string placementName)
	{
		throw null;
	}

	public void loadISDemandOnlyInterstitial(string instanceId)
	{
		throw null;
	}

	public void showISDemandOnlyInterstitial(string instanceId)
	{
		throw null;
	}

	public bool isISDemandOnlyInterstitialReady(string instanceId)
	{
		throw null;
	}

	public void showOfferwall()
	{
		throw null;
	}

	public void showOfferwall(string placementName)
	{
		throw null;
	}

	public void getOfferwallCredits()
	{
		throw null;
	}

	public bool isOfferwallAvailable()
	{
		throw null;
	}

	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position)
	{
		throw null;
	}

	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position, string placementName)
	{
		throw null;
	}

	public void destroyBanner()
	{
		throw null;
	}

	public void displayBanner()
	{
		throw null;
	}

	public void hideBanner()
	{
		throw null;
	}

	public bool isBannerPlacementCapped(string placementName)
	{
		throw null;
	}

	public void setSegment(IronSourceSegment segment)
	{
		throw null;
	}

	public void setConsent(bool consent)
	{
		throw null;
	}

	public void loadConsentViewWithType(string consentViewType)
	{
		throw null;
	}

	public void showConsentViewWithType(string consentViewType)
	{
		throw null;
	}
}
