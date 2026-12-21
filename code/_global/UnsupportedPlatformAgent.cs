// namespace: (global)
// kind: class
// source: dump.cs lines 443848-443994

public class UnsupportedPlatformAgent : IronSourceIAgent // TypeDefIndex: 8447
{
	// Methods

	// RVA: 0x1623550 Offset: 0x1623550 VA: 0x1623550
	public void .ctor() { }

	// RVA: 0x1623558 Offset: 0x1623558 VA: 0x1623558
	public void start() { }

	// RVA: 0x162355C Offset: 0x162355C VA: 0x162355C Slot: 4
	public void onApplicationPause(bool pause) { }

	// RVA: 0x1623560 Offset: 0x1623560 VA: 0x1623560 Slot: 5
	public void setMediationSegment(string segment) { }

	// RVA: 0x1623564 Offset: 0x1623564 VA: 0x1623564 Slot: 6
	public string getAdvertiserId() { }

	// RVA: 0x16235AC Offset: 0x16235AC VA: 0x16235AC Slot: 7
	public void validateIntegration() { }

	// RVA: 0x16235B0 Offset: 0x16235B0 VA: 0x16235B0 Slot: 8
	public void shouldTrackNetworkState(bool track) { }

	// RVA: 0x16235B4 Offset: 0x16235B4 VA: 0x16235B4 Slot: 9
	public bool setDynamicUserId(string dynamicUserId) { }

	// RVA: 0x16235BC Offset: 0x16235BC VA: 0x16235BC Slot: 10
	public void setAdaptersDebug(bool enabled) { }

	// RVA: 0x16235C0 Offset: 0x16235C0 VA: 0x16235C0 Slot: 11
	public void setMetaData(string key, string value) { }

	// RVA: 0x16235C4 Offset: 0x16235C4 VA: 0x16235C4 Slot: 12
	public void setMetaData(string key, string[] values) { }

	// RVA: 0x16235C8 Offset: 0x16235C8 VA: 0x16235C8 Slot: 13
	public void setUserId(string userId) { }

	// RVA: 0x16235CC Offset: 0x16235CC VA: 0x16235CC Slot: 14
	public void init(string appKey) { }

	// RVA: 0x16235D0 Offset: 0x16235D0 VA: 0x16235D0 Slot: 15
	public void init(string appKey, string[] adUnits) { }

	// RVA: 0x16235D4 Offset: 0x16235D4 VA: 0x16235D4 Slot: 16
	public void initISDemandOnly(string appKey, string[] adUnits) { }

	// RVA: 0x16235D8 Offset: 0x16235D8 VA: 0x16235D8 Slot: 17
	public void showRewardedVideo() { }

	// RVA: 0x16235DC Offset: 0x16235DC VA: 0x16235DC Slot: 18
	public void showRewardedVideo(string placementName) { }

	// RVA: 0x16235E0 Offset: 0x16235E0 VA: 0x16235E0 Slot: 19
	public bool isRewardedVideoAvailable() { }

	// RVA: 0x16235E8 Offset: 0x16235E8 VA: 0x16235E8 Slot: 20
	public bool isRewardedVideoPlacementCapped(string placementName) { }

	// RVA: 0x16235F0 Offset: 0x16235F0 VA: 0x16235F0 Slot: 21
	public IronSourcePlacement getPlacementInfo(string placementName) { }

	// RVA: 0x16235F8 Offset: 0x16235F8 VA: 0x16235F8 Slot: 22
	public void setRewardedVideoServerParams(Dictionary<string, string> parameters) { }

	// RVA: 0x16235FC Offset: 0x16235FC VA: 0x16235FC Slot: 23
	public void clearRewardedVideoServerParams() { }

	// RVA: 0x1623600 Offset: 0x1623600 VA: 0x1623600 Slot: 24
	public void showISDemandOnlyRewardedVideo(string instanceId) { }

	// RVA: 0x1623604 Offset: 0x1623604 VA: 0x1623604 Slot: 25
	public void loadISDemandOnlyRewardedVideo(string instanceId) { }

	// RVA: 0x1623608 Offset: 0x1623608 VA: 0x1623608 Slot: 26
	public bool isISDemandOnlyRewardedVideoAvailable(string instanceId) { }

	// RVA: 0x1623610 Offset: 0x1623610 VA: 0x1623610 Slot: 27
	public void loadInterstitial() { }

	// RVA: 0x1623614 Offset: 0x1623614 VA: 0x1623614 Slot: 28
	public void showInterstitial() { }

	// RVA: 0x1623618 Offset: 0x1623618 VA: 0x1623618 Slot: 29
	public void showInterstitial(string placementName) { }

	// RVA: 0x162361C Offset: 0x162361C VA: 0x162361C Slot: 30
	public bool isInterstitialReady() { }

	// RVA: 0x1623624 Offset: 0x1623624 VA: 0x1623624 Slot: 31
	public bool isInterstitialPlacementCapped(string placementName) { }

	// RVA: 0x162362C Offset: 0x162362C VA: 0x162362C Slot: 32
	public void loadISDemandOnlyInterstitial(string instanceId) { }

	// RVA: 0x1623630 Offset: 0x1623630 VA: 0x1623630 Slot: 33
	public void showISDemandOnlyInterstitial(string instanceId) { }

	// RVA: 0x1623634 Offset: 0x1623634 VA: 0x1623634 Slot: 34
	public bool isISDemandOnlyInterstitialReady(string instanceId) { }

	// RVA: 0x162363C Offset: 0x162363C VA: 0x162363C Slot: 35
	public void showOfferwall() { }

	// RVA: 0x1623640 Offset: 0x1623640 VA: 0x1623640 Slot: 36
	public void showOfferwall(string placementName) { }

	// RVA: 0x1623644 Offset: 0x1623644 VA: 0x1623644 Slot: 38
	public void getOfferwallCredits() { }

	// RVA: 0x1623648 Offset: 0x1623648 VA: 0x1623648 Slot: 37
	public bool isOfferwallAvailable() { }

	// RVA: 0x1623650 Offset: 0x1623650 VA: 0x1623650 Slot: 39
	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position) { }

	// RVA: 0x1623654 Offset: 0x1623654 VA: 0x1623654 Slot: 40
	public void loadBanner(IronSourceBannerSize size, IronSourceBannerPosition position, string placementName) { }

	// RVA: 0x1623658 Offset: 0x1623658 VA: 0x1623658 Slot: 41
	public void destroyBanner() { }

	// RVA: 0x162365C Offset: 0x162365C VA: 0x162365C Slot: 42
	public void displayBanner() { }

	// RVA: 0x1623660 Offset: 0x1623660 VA: 0x1623660 Slot: 43
	public void hideBanner() { }

	// RVA: 0x1623664 Offset: 0x1623664 VA: 0x1623664 Slot: 44
	public bool isBannerPlacementCapped(string placementName) { }

	// RVA: 0x162366C Offset: 0x162366C VA: 0x162366C Slot: 45
	public void setSegment(IronSourceSegment segment) { }

	// RVA: 0x1623670 Offset: 0x1623670 VA: 0x1623670 Slot: 46
	public void setConsent(bool consent) { }

	// RVA: 0x1623674 Offset: 0x1623674 VA: 0x1623674 Slot: 47
	public void loadConsentViewWithType(string consentViewType) { }

	// RVA: 0x1623678 Offset: 0x1623678 VA: 0x1623678 Slot: 48
	public void showConsentViewWithType(string consentViewType) { }
}

// Namespace: 
