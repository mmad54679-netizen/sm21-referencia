// namespace: (global)
// kind: class
// source: dump.cs lines 518185-518423

public class AdsController : MonoBehaviour // TypeDefIndex: 10154
{
	// Fields
	public static AdsController Instance; // 0x0
	public const int FreePackRewardCash = 2000000;
	public const int FreePackRewardBoost = 2;
	public const int FreePackRewardCreditsOne = 10;
	public const int FreePackRewardCreditsTwo = 25;
	public const int DoubleFreePackRewardCash = 4000000;
	public const int DoubleFreePackRewardBoost = 4;
	public const int DoubleFreePackRewardCreditsOne = 20;
	public const int DoubleFreePackRewardCreditsTwo = 50;
	public const string IRNSFreePackRewardVideoBoostString = "FreePackRewardVideoBoosts";
	public const string IRNSFreePackRewardVideoCreditsOneString = "FreePackRewardVideoCreditsOne";
	public const string IRNSFreePackRewardVideoCreditsTwoString = "FreePackRewardVideoCreditsTwo";
	public const string IRNSFreePackRewardVideoBoostVIPString = "FreePackRewardVideoBoostsVIP";
	public const string IRNSFreePackRewardVideoCreditsOneVIPString = "FPRewardVideoCreditsOneVIP";
	public const string IRNSFreePackRewardVideoCreditsTwoVIPString = "FPRewardVideoCreditsTwoVIP";
	private int scoreCountUp; // 0x18
	private int amount; // 0x1C
	private int target; // 0x20
	private float timer; // 0x24
	private float duration; // 0x28
	private Text textlocation; // 0x30
	private bool canCountUp; // 0x38
	private RewardVideoType rewardVideoType; // 0x3C
	private bool shouldGiveReward; // 0x40
	private bool rewardVideoAvailable; // 0x41
	public int playerId; // 0x44
	public bool watchedPrematchBoostRewardAd; // 0x48
	public bool sawAdLastMatch; // 0x49
	public bool justWatchedInterstital; // 0x4A
	public bool forcedFirstInterstital; // 0x4B
	public int lastWatchAdCurSessionMatchNumber; // 0x4C
	public int matchPlayedCurSession; // 0x50
	private bool runonce; // 0x54

	// Methods

	// RVA: 0x130AA48 Offset: 0x130AA48 VA: 0x130AA48
	public void Awake() { }

	// RVA: 0x130AB68 Offset: 0x130AB68 VA: 0x130AB68
	public bool ShouldShowInterstitial() { }

	// RVA: 0x130AD10 Offset: 0x130AD10 VA: 0x130AD10
	private bool PayingUserInterstitalLogic() { }

	// RVA: 0x130AE3C Offset: 0x130AE3C VA: 0x130AE3C
	public bool NonPayingUserInterstitalLogic() { }

	// RVA: 0x130B08C Offset: 0x130B08C VA: 0x130B08C
	public RewardVideoType RandomisedFreePackVideoReward() { }

	// RVA: 0x130B318 Offset: 0x130B318 VA: 0x130B318
	public void ShowRewardVideo(RewardVideoType rewardType, int playerID = -1) { }

	// RVA: 0x130B534 Offset: 0x130B534 VA: 0x130B534
	public void ShowRewardVideoPlacementRandomReward() { }

	// RVA: 0x130B758 Offset: 0x130B758 VA: 0x130B758
	public void ShowRewardVideoPlacement(RewardVideoType rewardType, string placementName) { }

	// RVA: 0x130B8E8 Offset: 0x130B8E8 VA: 0x130B8E8
	public void RegisterUser(string customerID) { }

	// RVA: 0x130B4BC Offset: 0x130B4BC VA: 0x130B4BC
	public void SetDynamicUserID(string customerID) { }

	// RVA: 0x130B960 Offset: 0x130B960 VA: 0x130B960
	public void AcceptConsent() { }

	// RVA: 0x130B988 Offset: 0x130B988 VA: 0x130B988
	public void RejectConsent() { }

	// RVA: 0x130B9B0 Offset: 0x130B9B0 VA: 0x130B9B0
	public void ResetVariables() { }

	// RVA: 0x130B9C4 Offset: 0x130B9C4 VA: 0x130B9C4
	public void GiveMatchReward() { }

	// RVA: 0x130BD78 Offset: 0x130BD78 VA: 0x130BD78
	public void GiveCashReward() { }

	// RVA: 0x130BEF0 Offset: 0x130BEF0 VA: 0x130BEF0
	public void GiveTeamFitnessReward() { }

	// RVA: 0x130C090 Offset: 0x130C090 VA: 0x130C090
	public void GiveSuspensionBoostReward() { }

	// RVA: 0x130C618 Offset: 0x130C618 VA: 0x130C618
	public void GiveChemistryBoostReward() { }

	// RVA: 0x130CA08 Offset: 0x130CA08 VA: 0x130CA08
	public void GiveHealBoostReward() { }

	// RVA: 0x130CCB4 Offset: 0x130CCB4 VA: 0x130CCB4
	public void GiveFitnessBoostReward() { }

	// RVA: 0x130CF60 Offset: 0x130CF60 VA: 0x130CF60
	public void GiveMoraleBoostReward() { }

	// RVA: 0x130D1D8 Offset: 0x130D1D8 VA: 0x130D1D8
	public void GiveScoutReportReward() { }

	// RVA: 0x130D3F4 Offset: 0x130D3F4 VA: 0x130D3F4
	public void GiveTrainingReward() { }

	// RVA: 0x130D4E8 Offset: 0x130D4E8 VA: 0x130D4E8
	public void GiveFacilityUpgradeReduceReward() { }

	// RVA: 0x130D714 Offset: 0x130D714 VA: 0x130D714
	public void GiveStadiumUpgradeReduceReward() { }

	// RVA: 0x130DB20 Offset: 0x130DB20 VA: 0x130DB20
	public void GivePreMatchPlayerBoostReward() { }

	// RVA: 0x130DC38 Offset: 0x130DC38 VA: 0x130DC38
	public void GiveFreePackReward(int packID) { }

	// RVA: 0x130DC6C Offset: 0x130DC6C VA: 0x130DC6C
	public void LoadInterstitial() { }

	// RVA: 0x130DDCC Offset: 0x130DDCC VA: 0x130DDCC
	public void ShowInterstitial() { }

	// RVA: 0x130DEA8 Offset: 0x130DEA8 VA: 0x130DEA8
	private void RewardVideoFreePackHandle(RewardVideoType rewardType) { }

	// RVA: 0x130DF28 Offset: 0x130DF28 VA: 0x130DF28
	private void Update() { }

	// RVA: 0x130E59C Offset: 0x130E59C VA: 0x130E59C
	private void TrackRewardAdWatched() { }

	// RVA: 0x130E7C4 Offset: 0x130E7C4 VA: 0x130E7C4
	public void SetBaseAdValues() { }

	// RVA: 0x130E830 Offset: 0x130E830 VA: 0x130E830
	public void Init() { }

	// RVA: 0x130EDF4 Offset: 0x130EDF4 VA: 0x130EDF4
	private void OnApplicationPause(bool isPaused) { }

	// RVA: 0x130EE28 Offset: 0x130EE28 VA: 0x130EE28
	public bool IsRewardVideoAvailable() { }

	// RVA: 0x130EE30 Offset: 0x130EE30 VA: 0x130EE30
	private void RewardedVideoAdOpenedEvent() { }

	// RVA: 0x130EE90 Offset: 0x130EE90 VA: 0x130EE90
	private void RewardedVideoAdClosedEvent() { }

	// RVA: 0x130EEF0 Offset: 0x130EEF0 VA: 0x130EEF0
	private void RewardedVideoAvailabilityChangedEvent(bool available) { }

	// RVA: 0x130EEFC Offset: 0x130EEFC VA: 0x130EEFC
	private void RewardedVideoAdStartedEvent() { }

	// RVA: 0x130EF00 Offset: 0x130EF00 VA: 0x130EF00
	private void RewardedVideoAdEndedEvent() { }

	// RVA: 0x130EF04 Offset: 0x130EF04 VA: 0x130EF04
	private void RewardedVideoAdRewardedEvent(IronSourcePlacement placement) { }

	// RVA: 0x130EF10 Offset: 0x130EF10 VA: 0x130EF10
	private void RewardedVideoAdShowFailedEvent(IronSourceError error) { }

	// RVA: 0x130EF7C Offset: 0x130EF7C VA: 0x130EF7C
	private void InterstitialAdLoadFailedEvent(IronSourceError error) { }

	// RVA: 0x130EFE8 Offset: 0x130EFE8 VA: 0x130EFE8
	private void InterstitialAdShowSucceededEvent() { }

	// RVA: 0x130F110 Offset: 0x130F110 VA: 0x130F110
	private void InterstitialAdShowFailedEvent(IronSourceError error) { }

	// RVA: 0x130F17C Offset: 0x130F17C VA: 0x130F17C
	private void InterstitialAdClickedEvent() { }

	// RVA: 0x130F180 Offset: 0x130F180 VA: 0x130F180
	private void InterstitialAdClosedEvent() { }

	// RVA: 0x130F1E0 Offset: 0x130F1E0 VA: 0x130F1E0
	private void InterstitialAdReadyEvent() { }

	// RVA: 0x130F1E4 Offset: 0x130F1E4 VA: 0x130F1E4
	private void InterstitialAdOpenedEvent() { }

	// RVA: 0x130F244 Offset: 0x130F244 VA: 0x130F244
	public void ShowOfferwall(OfferWallPlacement placement) { }

	// RVA: 0x130F44C Offset: 0x130F44C VA: 0x130F44C
	private void SendOfferwallOpenedTrackingEvent(string placement) { }

	// RVA: 0x130F4E4 Offset: 0x130F4E4 VA: 0x130F4E4
	public void OfferwallAvailableEvent(bool canShowOfferwall) { }

	// RVA: 0x130F4E8 Offset: 0x130F4E8 VA: 0x130F4E8
	public void OfferwallOpenedEvent() { }

	// RVA: 0x130F548 Offset: 0x130F548 VA: 0x130F548
	public void OfferwallShowFailedEvent(IronSourceError error) { }

	// RVA: 0x130F5A8 Offset: 0x130F5A8 VA: 0x130F5A8
	public void OfferwallAdCreditedEvent(Dictionary<string, object> eventCredits) { }

	// RVA: 0x130F5AC Offset: 0x130F5AC VA: 0x130F5AC
	public void GetOfferwallCreditsFailedEvent(IronSourceError error) { }

	// RVA: 0x130F5B0 Offset: 0x130F5B0 VA: 0x130F5B0
	public void OfferwallClosedEvent() { }

	// RVA: 0x130F610 Offset: 0x130F610 VA: 0x130F610
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C4CC Offset: 0xE5C4CC VA: 0xE5C4CC
	// RVA: 0x130F628 Offset: 0x130F628 VA: 0x130F628
	private bool <GiveSuspensionBoostReward>b__48_0(TacticsPlayer i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C4DC Offset: 0xE5C4DC VA: 0xE5C4DC
	// RVA: 0x130F64C Offset: 0x130F64C VA: 0x130F64C
	private bool <GiveChemistryBoostReward>b__49_0(TacticsPlayer i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C4EC Offset: 0xE5C4EC VA: 0xE5C4EC
	// RVA: 0x130F670 Offset: 0x130F670 VA: 0x130F670
	private bool <GiveHealBoostReward>b__50_0(TacticsPlayer i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C4FC Offset: 0xE5C4FC VA: 0xE5C4FC
	// RVA: 0x130F694 Offset: 0x130F694 VA: 0x130F694
	private bool <GiveFitnessBoostReward>b__51_0(TacticsPlayer i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C50C Offset: 0xE5C50C VA: 0xE5C50C
	// RVA: 0x130F6B8 Offset: 0x130F6B8 VA: 0x130F6B8
	private bool <GiveMoraleBoostReward>b__52_0(TacticsPlayer i) { }
}

// Namespace: 
[Serializable]
