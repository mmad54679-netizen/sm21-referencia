// namespace: (global)
// kind: class
// source: dump.cs lines 442107-442263

public class AndroidAgent : IronSourceIAgent // TypeDefIndex: 8430
{
	// Fields
	private static AndroidJavaObject _androidBridge; // 0x0
	private static readonly string AndroidBridge; // 0x8
	private const string REWARD_AMOUNT = "reward_amount";
	private const string REWARD_NAME = "reward_name";
	private const string PLACEMENT_NAME = "placement_name";

	// Methods

	// RVA: 0x1312CA8 Offset: 0x1312CA8 VA: 0x1312CA8
	public void .ctor() { }

	// RVA: 0x1312CB0 Offset: 0x1312CB0 VA: 0x1312CB0
	public AndroidJavaObject getBridge() { }

	// RVA: 0x1312F04 Offset: 0x1312F04 VA: 0x1312F04 Slot: 4
	public void onApplicationPause(bool pause) { }

	// RVA: 0x131300C Offset: 0x131300C VA: 0x131300C Slot: 5
	public void setMediationSegment(string segment) { }

	// RVA: 0x13130D8 Offset: 0x13130D8 VA: 0x13130D8 Slot: 6
	public string getAdvertiserId() { }

	// RVA: 0x13131D4 Offset: 0x13131D4 VA: 0x13131D4 Slot: 7
	public void validateIntegration() { }

	// RVA: 0x13132C8 Offset: 0x13132C8 VA: 0x13132C8 Slot: 8
	public void shouldTrackNetworkState(bool track) { }

	// RVA: 0x13133B4 Offset: 0x13133B4 VA: 0x13133B4 Slot: 9
	public bool setDynamicUserId(string dynamicUserId) { }

	// RVA: 0x1313488 Offset: 0x1313488 VA: 0x1313488 Slot: 10
	public void setAdaptersDebug(bool enabled) { }

	// RVA: 0x1313574 Offset: 0x1313574 VA: 0x1313574 Slot: 11
	public void setMetaData(string key, string value) { }

	// RVA: 0x131366C Offset: 0x131366C VA: 0x131366C Slot: 12
	public void setMetaData(string key, string[] values) { }

	// RVA: 0x1313764 Offset: 0x1313764 VA: 0x1313764 Slot: 13
	public void setUserId(string userId) { }

	// RVA: 0x1313830 Offset: 0x1313830 VA: 0x1313830 Slot: 14
	public void init(string appKey) { }

	// RVA: 0x13139DC Offset: 0x13139DC VA: 0x13139DC Slot: 15
	public void init(string appKey, string[] adUnits) { }

	// RVA: 0x1313BB4 Offset: 0x1313BB4 VA: 0x1313BB4 Slot: 16
	public void initISDemandOnly(string appKey, string[] adUnits) { }

	// RVA: 0x1313D8C Offset: 0x1313D8C VA: 0x1313D8C Slot: 17
	public void showRewardedVideo() { }

	// RVA: 0x1313E80 Offset: 0x1313E80 VA: 0x1313E80 Slot: 18
	public void showRewardedVideo(string placementName) { }

	// RVA: 0x1313F4C Offset: 0x1313F4C VA: 0x1313F4C Slot: 19
	public bool isRewardedVideoAvailable() { }

	// RVA: 0x1314048 Offset: 0x1314048 VA: 0x1314048 Slot: 20
	public bool isRewardedVideoPlacementCapped(string placementName) { }

	// RVA: 0x131411C Offset: 0x131411C VA: 0x131411C Slot: 21
	public IronSourcePlacement getPlacementInfo(string placementName) { }

	// RVA: 0x1314334 Offset: 0x1314334 VA: 0x1314334 Slot: 22
	public void setRewardedVideoServerParams(Dictionary<string, string> parameters) { }

	// RVA: 0x1314410 Offset: 0x1314410 VA: 0x1314410 Slot: 23
	public void clearRewardedVideoServerParams() { }

	// RVA: 0x1314504 Offset: 0x1314504 VA: 0x1314504 Slot: 24
	public void showISDemandOnlyRewardedVideo(string instanceId) { }

	// RVA: 0x13145D0 Offset: 0x13145D0 VA: 0x13145D0 Slot: 25
	public void loadISDemandOnlyRewardedVideo(string instanceId) { }

	// RVA: 0x131469C Offset: 0x131469C VA: 0x131469C Slot: 26
	public bool isISDemandOnlyRewardedVideoAvailable(string instanceId) { }

	// RVA: 0x1314770 Offset: 0x1314770 VA: 0x1314770 Slot: 27
	public void loadInterstitial() { }

	// RVA: 0x1314864 Offset: 0x1314864 VA: 0x1314864 Slot: 28
	public void showInterstitial() { }

	// RVA: 0x1314958 Offset: 0x1314958 VA: 0x1314958 Slot: 29
	public void showInterstitial(string placementName) { }

	// RVA: 0x1314A24 Offset: 0x1314A24 VA: 0x1314A24 Slot: 30
	public bool isInterstitialReady() { }

	// RVA: 0x1314B20 Offset: 0x1314B20 VA: 0x1314B20 Slot: 31
	public bool isInterstitialPlacementCapped(string placementName) { }

	// RVA: 0x1314BF4 Offset: 0x1314BF4 VA: 0x1314BF4 Slot: 32
	public void loadISDemandOnlyInterstitial(string instanceId) { }

	// RVA: 0x1314CC0 Offset: 0x1314CC0 VA: 0x1314CC0 Slot: 33
	public void showISDemandOnlyInterstitial(string instanceId) { }

	// RVA: 0x1314D8C Offset: 0x1314D8C VA: 0x1314D8C Slot: 34
	public bool isISDemandOnlyInterstitialReady(string instanceId) { }

	// RVA: 0x1314E60 Offset: 0x1314E60 VA: 0x1314E60 Slot: 35
	public void showOfferwall() { }

	// RVA: 0x1314F54 Offset: 0x1314F54 VA: 0x1314F54 Slot: 36
	public void showOfferwall(string placementName) { }

	// RVA: 0x1315020 Offset: 0x1315020 VA: 0x1315020 Slot: 38
	public void getOfferwallCredits() { }

	// RVA: 0x1315114 Offset: 0x1315114 VA: 0x1315114 Slot: 37
	public bool isOfferwallAvailable() { }

	// RVA: 0x1315210 Offset: 0x1315210 VA: 0x1315210 Slot: 39
	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position) { }

	// RVA: 0x1315270 Offset: 0x1315270 VA: 0x1315270 Slot: 40
	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position, string placementName) { }

	// RVA: 0x1315454 Offset: 0x1315454 VA: 0x1315454 Slot: 41
	public void destroyBanner() { }

	// RVA: 0x1315548 Offset: 0x1315548 VA: 0x1315548 Slot: 42
	public void displayBanner() { }

	// RVA: 0x131563C Offset: 0x131563C VA: 0x131563C Slot: 43
	public void hideBanner() { }

	// RVA: 0x1315730 Offset: 0x1315730 VA: 0x1315730 Slot: 44
	public bool isBannerPlacementCapped(string placementName) { }

	// RVA: 0x1315804 Offset: 0x1315804 VA: 0x1315804 Slot: 45
	public void setSegment(IronSourceSegment segment) { }

	// RVA: 0x13158EC Offset: 0x13158EC VA: 0x13158EC Slot: 46
	public void setConsent(bool consent) { }

	// RVA: 0x13159D8 Offset: 0x13159D8 VA: 0x13159D8 Slot: 47
	public void loadConsentViewWithType(string consentViewType) { }

	// RVA: 0x13159DC Offset: 0x13159DC VA: 0x13159DC Slot: 48
	public void showConsentViewWithType(string consentViewType) { }

	// RVA: 0x13159E0 Offset: 0x13159E0 VA: 0x13159E0
	private static void .cctor() { }
}

// Namespace: 
