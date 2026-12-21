using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdsController : MonoBehaviour
{
	public static AdsController Instance;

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

	private int scoreCountUp;

	private int amount;

	private int target;

	private float timer;

	private float duration;

	private Text textlocation;

	private bool canCountUp;

	private RewardVideoType rewardVideoType;

	private bool shouldGiveReward;

	private bool rewardVideoAvailable;

	public int playerId;

	public bool watchedPrematchBoostRewardAd;

	public bool sawAdLastMatch;

	public bool justWatchedInterstital;

	public bool forcedFirstInterstital;

	public int lastWatchAdCurSessionMatchNumber;

	public int matchPlayedCurSession;

	private bool runonce;

	public void Awake()
	{
		throw null;
	}

	public bool ShouldShowInterstitial()
	{
		throw null;
	}

	private bool PayingUserInterstitalLogic()
	{
		throw null;
	}

	public bool NonPayingUserInterstitalLogic()
	{
		throw null;
	}

	public RewardVideoType RandomisedFreePackVideoReward()
	{
		throw null;
	}

	public void ShowRewardVideo(RewardVideoType rewardType, int playerID = -1)
	{
		throw null;
	}

	public void ShowRewardVideoPlacementRandomReward()
	{
		throw null;
	}

	public void ShowRewardVideoPlacement(RewardVideoType rewardType, string placementName)
	{
		throw null;
	}

	public void RegisterUser(string customerID)
	{
		throw null;
	}

	public void SetDynamicUserID(string customerID)
	{
		throw null;
	}

	public void AcceptConsent()
	{
		throw null;
	}

	public void RejectConsent()
	{
		throw null;
	}

	public void ResetVariables()
	{
		throw null;
	}

	public void GiveMatchReward()
	{
		throw null;
	}

	public void GiveCashReward()
	{
		throw null;
	}

	public void GiveTeamFitnessReward()
	{
		throw null;
	}

	public void GiveSuspensionBoostReward()
	{
		throw null;
	}

	public void GiveChemistryBoostReward()
	{
		throw null;
	}

	public void GiveHealBoostReward()
	{
		throw null;
	}

	public void GiveFitnessBoostReward()
	{
		throw null;
	}

	public void GiveMoraleBoostReward()
	{
		throw null;
	}

	public void GiveScoutReportReward()
	{
		throw null;
	}

	public void GiveTrainingReward()
	{
		throw null;
	}

	public void GiveFacilityUpgradeReduceReward()
	{
		throw null;
	}

	public void GiveStadiumUpgradeReduceReward()
	{
		throw null;
	}

	public void GivePreMatchPlayerBoostReward()
	{
		throw null;
	}

	public void GiveFreePackReward(int packID)
	{
		throw null;
	}

	public void LoadInterstitial()
	{
		throw null;
	}

	public void ShowInterstitial()
	{
		throw null;
	}

	private void RewardVideoFreePackHandle(RewardVideoType rewardType)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void TrackRewardAdWatched()
	{
		throw null;
	}

	public void SetBaseAdValues()
	{
		throw null;
	}

	public void Init()
	{
		throw null;
	}

	private void OnApplicationPause(bool isPaused)
	{
		throw null;
	}

	public bool IsRewardVideoAvailable()
	{
		throw null;
	}

	private void RewardedVideoAdOpenedEvent()
	{
		throw null;
	}

	private void RewardedVideoAdClosedEvent()
	{
		throw null;
	}

	private void RewardedVideoAvailabilityChangedEvent(bool available)
	{
		throw null;
	}

	private void RewardedVideoAdStartedEvent()
	{
		throw null;
	}

	private void RewardedVideoAdEndedEvent()
	{
		throw null;
	}

	private void RewardedVideoAdRewardedEvent(IronSourcePlacement placement)
	{
		throw null;
	}

	private void RewardedVideoAdShowFailedEvent(IronSourceError error)
	{
		throw null;
	}

	private void InterstitialAdLoadFailedEvent(IronSourceError error)
	{
		throw null;
	}

	private void InterstitialAdShowSucceededEvent()
	{
		throw null;
	}

	private void InterstitialAdShowFailedEvent(IronSourceError error)
	{
		throw null;
	}

	private void InterstitialAdClickedEvent()
	{
		throw null;
	}

	private void InterstitialAdClosedEvent()
	{
		throw null;
	}

	private void InterstitialAdReadyEvent()
	{
		throw null;
	}

	private void InterstitialAdOpenedEvent()
	{
		throw null;
	}

	public void ShowOfferwall(OfferWallPlacement placement)
	{
		throw null;
	}

	private void SendOfferwallOpenedTrackingEvent(string placement)
	{
		throw null;
	}

	public void OfferwallAvailableEvent(bool canShowOfferwall)
	{
		throw null;
	}

	public void OfferwallOpenedEvent()
	{
		throw null;
	}

	public void OfferwallShowFailedEvent(IronSourceError error)
	{
		throw null;
	}

	public void OfferwallAdCreditedEvent(Dictionary<string, object> eventCredits)
	{
		throw null;
	}

	public void GetOfferwallCreditsFailedEvent(IronSourceError error)
	{
		throw null;
	}

	public void OfferwallClosedEvent()
	{
		throw null;
	}

	public AdsController()
	{
		throw null;
	}

	private bool _003CGiveSuspensionBoostReward_003Eb__48_0(TacticsPlayer i)
	{
		throw null;
	}

	private bool _003CGiveChemistryBoostReward_003Eb__49_0(TacticsPlayer i)
	{
		throw null;
	}

	private bool _003CGiveHealBoostReward_003Eb__50_0(TacticsPlayer i)
	{
		throw null;
	}

	private bool _003CGiveFitnessBoostReward_003Eb__51_0(TacticsPlayer i)
	{
		throw null;
	}

	private bool _003CGiveMoraleBoostReward_003Eb__52_0(TacticsPlayer i)
	{
		throw null;
	}
}
