// namespace: (global)
// kind: class
// source: dump.cs lines 442264-442428

public class IronSource : IronSourceIAgent // TypeDefIndex: 8431
{
	// Fields
	private IronSourceIAgent _platformAgent; // 0x10
	private static IronSource _instance; // 0x0
	private const string UNITY_PLUGIN_VERSION = "7.1.0.2-r";
	private static bool isUnsupportedPlatform; // 0x8

	// Properties
	public static IronSource Agent { get; }

	// Methods

	// RVA: 0x1BFC970 Offset: 0x1BFC970 VA: 0x1BFC970
	private void .ctor() { }

	// RVA: 0x1BFCAF0 Offset: 0x1BFCAF0 VA: 0x1BFCAF0
	public static IronSource get_Agent() { }

	// RVA: 0x1BFCB6C Offset: 0x1BFCB6C VA: 0x1BFCB6C
	public static string pluginVersion() { }

	// RVA: 0x1BFCBB4 Offset: 0x1BFCBB4 VA: 0x1BFCBB4
	public static string unityVersion() { }

	// RVA: 0x1BFCBBC Offset: 0x1BFCBBC VA: 0x1BFCBBC
	public static void setUnsupportedPlatform() { }

	// RVA: 0x1BFCC10 Offset: 0x1BFCC10 VA: 0x1BFCC10 Slot: 4
	public void onApplicationPause(bool pause) { }

	// RVA: 0x1BFCCD0 Offset: 0x1BFCCD0 VA: 0x1BFCCD0 Slot: 5
	public void setMediationSegment(string segment) { }

	// RVA: 0x1BFCD94 Offset: 0x1BFCD94 VA: 0x1BFCD94 Slot: 6
	public string getAdvertiserId() { }

	// RVA: 0x1BFCE48 Offset: 0x1BFCE48 VA: 0x1BFCE48 Slot: 7
	public void validateIntegration() { }

	// RVA: 0x1BFCEFC Offset: 0x1BFCEFC VA: 0x1BFCEFC Slot: 8
	public void shouldTrackNetworkState(bool track) { }

	// RVA: 0x1BFCFC0 Offset: 0x1BFCFC0 VA: 0x1BFCFC0 Slot: 9
	public bool setDynamicUserId(string dynamicUserId) { }

	// RVA: 0x1BFD084 Offset: 0x1BFD084 VA: 0x1BFD084 Slot: 10
	public void setAdaptersDebug(bool enabled) { }

	// RVA: 0x1BFD148 Offset: 0x1BFD148 VA: 0x1BFD148 Slot: 11
	public void setMetaData(string key, string value) { }

	// RVA: 0x1BFD214 Offset: 0x1BFD214 VA: 0x1BFD214 Slot: 12
	public void setMetaData(string key, string[] values) { }

	// RVA: 0x1BFD2E0 Offset: 0x1BFD2E0 VA: 0x1BFD2E0 Slot: 13
	public void setUserId(string userId) { }

	// RVA: 0x1BFD3A4 Offset: 0x1BFD3A4 VA: 0x1BFD3A4 Slot: 14
	public void init(string appKey) { }

	// RVA: 0x1BFD468 Offset: 0x1BFD468 VA: 0x1BFD468 Slot: 15
	public void init(string appKey, string[] adUnits) { }

	// RVA: 0x1BFD534 Offset: 0x1BFD534 VA: 0x1BFD534 Slot: 16
	public void initISDemandOnly(string appKey, string[] adUnits) { }

	// RVA: 0x1BFD600 Offset: 0x1BFD600 VA: 0x1BFD600 Slot: 17
	public void showRewardedVideo() { }

	// RVA: 0x1BFD6B4 Offset: 0x1BFD6B4 VA: 0x1BFD6B4 Slot: 18
	public void showRewardedVideo(string placementName) { }

	// RVA: 0x1BFD778 Offset: 0x1BFD778 VA: 0x1BFD778 Slot: 21
	public IronSourcePlacement getPlacementInfo(string placementName) { }

	// RVA: 0x1BFD83C Offset: 0x1BFD83C VA: 0x1BFD83C Slot: 19
	public bool isRewardedVideoAvailable() { }

	// RVA: 0x1BFD8F0 Offset: 0x1BFD8F0 VA: 0x1BFD8F0 Slot: 20
	public bool isRewardedVideoPlacementCapped(string placementName) { }

	// RVA: 0x1BFD9B4 Offset: 0x1BFD9B4 VA: 0x1BFD9B4 Slot: 22
	public void setRewardedVideoServerParams(Dictionary<string, string> parameters) { }

	// RVA: 0x1BFDA78 Offset: 0x1BFDA78 VA: 0x1BFDA78 Slot: 23
	public void clearRewardedVideoServerParams() { }

	// RVA: 0x1BFDB2C Offset: 0x1BFDB2C VA: 0x1BFDB2C Slot: 24
	public void showISDemandOnlyRewardedVideo(string instanceId) { }

	// RVA: 0x1BFDBF0 Offset: 0x1BFDBF0 VA: 0x1BFDBF0 Slot: 25
	public void loadISDemandOnlyRewardedVideo(string instanceId) { }

	// RVA: 0x1BFDCB4 Offset: 0x1BFDCB4 VA: 0x1BFDCB4 Slot: 26
	public bool isISDemandOnlyRewardedVideoAvailable(string instanceId) { }

	// RVA: 0x1BFDD78 Offset: 0x1BFDD78 VA: 0x1BFDD78 Slot: 27
	public void loadInterstitial() { }

	// RVA: 0x1BFDE2C Offset: 0x1BFDE2C VA: 0x1BFDE2C Slot: 28
	public void showInterstitial() { }

	// RVA: 0x1BFDEE0 Offset: 0x1BFDEE0 VA: 0x1BFDEE0 Slot: 29
	public void showInterstitial(string placementName) { }

	// RVA: 0x1BFDFA4 Offset: 0x1BFDFA4 VA: 0x1BFDFA4 Slot: 30
	public bool isInterstitialReady() { }

	// RVA: 0x1BFE058 Offset: 0x1BFE058 VA: 0x1BFE058 Slot: 31
	public bool isInterstitialPlacementCapped(string placementName) { }

	// RVA: 0x1BFE11C Offset: 0x1BFE11C VA: 0x1BFE11C Slot: 32
	public void loadISDemandOnlyInterstitial(string instanceId) { }

	// RVA: 0x1BFE1E0 Offset: 0x1BFE1E0 VA: 0x1BFE1E0 Slot: 33
	public void showISDemandOnlyInterstitial(string instanceId) { }

	// RVA: 0x1BFE2A4 Offset: 0x1BFE2A4 VA: 0x1BFE2A4 Slot: 34
	public bool isISDemandOnlyInterstitialReady(string instanceId) { }

	// RVA: 0x1BFE368 Offset: 0x1BFE368 VA: 0x1BFE368 Slot: 35
	public void showOfferwall() { }

	// RVA: 0x1BFE41C Offset: 0x1BFE41C VA: 0x1BFE41C Slot: 36
	public void showOfferwall(string placementName) { }

	// RVA: 0x1BFE4E0 Offset: 0x1BFE4E0 VA: 0x1BFE4E0 Slot: 38
	public void getOfferwallCredits() { }

	// RVA: 0x1BFE594 Offset: 0x1BFE594 VA: 0x1BFE594 Slot: 37
	public bool isOfferwallAvailable() { }

	// RVA: 0x1BFE648 Offset: 0x1BFE648 VA: 0x1BFE648 Slot: 39
	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position) { }

	// RVA: 0x1BFE714 Offset: 0x1BFE714 VA: 0x1BFE714 Slot: 40
	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position, string placementName) { }

	// RVA: 0x1BFE7F0 Offset: 0x1BFE7F0 VA: 0x1BFE7F0 Slot: 41
	public void destroyBanner() { }

	// RVA: 0x1BFE8A4 Offset: 0x1BFE8A4 VA: 0x1BFE8A4 Slot: 42
	public void displayBanner() { }

	// RVA: 0x1BFE958 Offset: 0x1BFE958 VA: 0x1BFE958 Slot: 43
	public void hideBanner() { }

	// RVA: 0x1BFEA0C Offset: 0x1BFEA0C VA: 0x1BFEA0C Slot: 44
	public bool isBannerPlacementCapped(string placementName) { }

	// RVA: 0x1BFEAD0 Offset: 0x1BFEAD0 VA: 0x1BFEAD0 Slot: 45
	public void setSegment(IronSourceSegment segment) { }

	// RVA: 0x1BFEB94 Offset: 0x1BFEB94 VA: 0x1BFEB94 Slot: 46
	public void setConsent(bool consent) { }

	// RVA: 0x1BFEC58 Offset: 0x1BFEC58 VA: 0x1BFEC58 Slot: 47
	public void loadConsentViewWithType(string consentViewType) { }

	// RVA: 0x1BFED1C Offset: 0x1BFED1C VA: 0x1BFED1C Slot: 48
	public void showConsentViewWithType(string consentViewType) { }
}

// Namespace: 
