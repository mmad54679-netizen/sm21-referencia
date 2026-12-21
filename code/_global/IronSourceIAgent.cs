// namespace: (global)
// kind: interface
// source: dump.cs lines 443462-443602

public interface IronSourceIAgent // TypeDefIndex: 8436
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void onApplicationPause(bool pause);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void setMediationSegment(string segment);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract string getAdvertiserId();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void validateIntegration();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void shouldTrackNetworkState(bool track);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool setDynamicUserId(string dynamicUserId);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void setAdaptersDebug(bool enabled);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void setMetaData(string key, string value);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void setMetaData(string key, string[] values);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void setUserId(string userId);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void init(string appKey);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract void init(string appKey, string[] adUnits);

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void initISDemandOnly(string appKey, string[] adUnits);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract void showRewardedVideo();

	// RVA: -1 Offset: -1 Slot: 14
	public abstract void showRewardedVideo(string placementName);

	// RVA: -1 Offset: -1 Slot: 15
	public abstract bool isRewardedVideoAvailable();

	// RVA: -1 Offset: -1 Slot: 16
	public abstract bool isRewardedVideoPlacementCapped(string placementName);

	// RVA: -1 Offset: -1 Slot: 17
	public abstract IronSourcePlacement getPlacementInfo(string name);

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void setRewardedVideoServerParams(Dictionary<string, string> parameters);

	// RVA: -1 Offset: -1 Slot: 19
	public abstract void clearRewardedVideoServerParams();

	// RVA: -1 Offset: -1 Slot: 20
	public abstract void showISDemandOnlyRewardedVideo(string instanceId);

	// RVA: -1 Offset: -1 Slot: 21
	public abstract void loadISDemandOnlyRewardedVideo(string instanceId);

	// RVA: -1 Offset: -1 Slot: 22
	public abstract bool isISDemandOnlyRewardedVideoAvailable(string instanceId);

	// RVA: -1 Offset: -1 Slot: 23
	public abstract void loadInterstitial();

	// RVA: -1 Offset: -1 Slot: 24
	public abstract void showInterstitial();

	// RVA: -1 Offset: -1 Slot: 25
	public abstract void showInterstitial(string placementName);

	// RVA: -1 Offset: -1 Slot: 26
	public abstract bool isInterstitialReady();

	// RVA: -1 Offset: -1 Slot: 27
	public abstract bool isInterstitialPlacementCapped(string placementName);

	// RVA: -1 Offset: -1 Slot: 28
	public abstract void loadISDemandOnlyInterstitial(string instanceId);

	// RVA: -1 Offset: -1 Slot: 29
	public abstract void showISDemandOnlyInterstitial(string instanceId);

	// RVA: -1 Offset: -1 Slot: 30
	public abstract bool isISDemandOnlyInterstitialReady(string instanceId);

	// RVA: -1 Offset: -1 Slot: 31
	public abstract void showOfferwall();

	// RVA: -1 Offset: -1 Slot: 32
	public abstract void showOfferwall(string placementName);

	// RVA: -1 Offset: -1 Slot: 33
	public abstract bool isOfferwallAvailable();

	// RVA: -1 Offset: -1 Slot: 34
	public abstract void getOfferwallCredits();

	// RVA: -1 Offset: -1 Slot: 35
	public abstract void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position);

	// RVA: -1 Offset: -1 Slot: 36
	public abstract void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position, string placementName);

	// RVA: -1 Offset: -1 Slot: 37
	public abstract void destroyBanner();

	// RVA: -1 Offset: -1 Slot: 38
	public abstract void displayBanner();

	// RVA: -1 Offset: -1 Slot: 39
	public abstract void hideBanner();

	// RVA: -1 Offset: -1 Slot: 40
	public abstract bool isBannerPlacementCapped(string placementName);

	// RVA: -1 Offset: -1 Slot: 41
	public abstract void setSegment(IronSourceSegment segment);

	// RVA: -1 Offset: -1 Slot: 42
	public abstract void setConsent(bool consent);

	// RVA: -1 Offset: -1 Slot: 43
	public abstract void loadConsentViewWithType(string consentViewType);

	// RVA: -1 Offset: -1 Slot: 44
	public abstract void showConsentViewWithType(string consentViewType);
}

// Namespace: 
