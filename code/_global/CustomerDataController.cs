// namespace: (global)
// kind: class
// source: dump.cs lines 521218-521431

public class CustomerDataController : MonoBehaviour // TypeDefIndex: 10181
{
	// Fields
	public static CustomerDataController Instance; // 0x0
	public List<NewsFeedController.InfoData> NewsFeedData; // 0x18
	public CustomerData CustomerDataHolder; // 0x20
	public DateTime minValue; // 0x28
	public bool FirstTimeUserProfile; // 0x30
	public bool TimerIsMisMatched; // 0x31
	public DateTime ServerTime; // 0x38
	private Action<bool> dailyLoginModalHandler; // 0x40
	private GameObject dailyLoginRewardOrigin; // 0x48

	// Methods

	// RVA: 0x12AF460 Offset: 0x12AF460 VA: 0x12AF460
	public void Awake() { }

	// RVA: 0x12AF580 Offset: 0x12AF580 VA: 0x12AF580
	public void Update() { }

	// RVA: 0x12AF5C8 Offset: 0x12AF5C8 VA: 0x12AF5C8
	public void OnApplicationPause(bool pause) { }

	// RVA: 0x12AF690 Offset: 0x12AF690 VA: 0x12AF690
	public void LogConsole(string log) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5DE5C Offset: 0xE5DE5C VA: 0xE5DE5C
	// RVA: 0x12AF620 Offset: 0x12AF620 VA: 0x12AF620
	private IEnumerator WaitForCorrectTime() { }

	[AsyncStateMachineAttribute] // RVA: 0xE5DEC0 Offset: 0xE5DEC0 VA: 0xE5DEC0
	// RVA: 0x12AF6C0 Offset: 0x12AF6C0 VA: 0x12AF6C0
	public void GetCustomerData() { }

	// RVA: 0x12AF780 Offset: 0x12AF780 VA: 0x12AF780
	private void GetCustomerDataCallback(UnityWebRequest response) { }

	// RVA: 0x12AFE4C Offset: 0x12AFE4C VA: 0x12AFE4C
	public void FillCustomerData(JObject parsedResult) { }

	// RVA: 0x12B06F4 Offset: 0x12B06F4 VA: 0x12B06F4
	public void UpdateCustomerData(JObject parsedResult) { }

	// RVA: 0x12B0178 Offset: 0x12B0178 VA: 0x12B0178
	public void FirstGameLaunchSetUp(bool skipAds) { }

	// RVA: 0x12B007C Offset: 0x12B007C VA: 0x12B007C
	private void FreshUserProfileSetUp() { }

	// RVA: 0x12B08A4 Offset: 0x12B08A4 VA: 0x12B08A4
	public void UpdateDeviceInformation() { }

	// RVA: 0x12B106C Offset: 0x12B106C VA: 0x12B106C
	public CustomerDeviceData GenerateNewDeviceData() { }

	// RVA: 0x12B0BF4 Offset: 0x12B0BF4 VA: 0x12B0BF4
	private string GetCountryCode() { }

	[AsyncStateMachineAttribute] // RVA: 0xE5DF24 Offset: 0xE5DF24 VA: 0xE5DF24
	// RVA: 0x12B12A0 Offset: 0x12B12A0 VA: 0x12B12A0
	public void SaveUserManagerprofileLoadingScreen(AjaxRequestUnityWebRequestCallback callback) { }

	[AsyncStateMachineAttribute] // RVA: 0xE5DF88 Offset: 0xE5DF88 VA: 0xE5DF88
	// RVA: 0x12B1364 Offset: 0x12B1364 VA: 0x12B1364
	public void SaveUserManagerProfile(AjaxRequestUnityWebRequestCallback callback, Dictionary<string, object> callBackedVars) { }

	[AsyncStateMachineAttribute] // RVA: 0xE5DFEC Offset: 0xE5DFEC VA: 0xE5DFEC
	// RVA: 0x12B1430 Offset: 0x12B1430 VA: 0x12B1430
	private Task<string> GetAdvertisingID() { }

	// RVA: 0x12B1528 Offset: 0x12B1528 VA: 0x12B1528
	public void UpdateMetaData(JObject parsedMetaDeta) { }

	// RVA: 0x12B1624 Offset: 0x12B1624 VA: 0x12B1624
	public bool HaveEnoughCredits(int creditsToTake) { }

	// RVA: 0x12B167C Offset: 0x12B167C VA: 0x12B167C
	public bool HasPurchasedItem(string itemName) { }

	// RVA: 0x12B04B4 Offset: 0x12B04B4 VA: 0x12B04B4
	public bool IsValidApplicationVersion() { }

	// RVA: 0x12B1760 Offset: 0x12B1760 VA: 0x12B1760
	public void SaveUserDataCallback(UnityWebRequest response) { }

	// RVA: 0x12B0534 Offset: 0x12B0534 VA: 0x12B0534
	public void GetNewsFeedData() { }

	// RVA: 0x12B1E20 Offset: 0x12B1E20 VA: 0x12B1E20
	public void GetNewsFeedDataCallBack(UnityWebRequest response) { }

	// RVA: 0x12B2400 Offset: 0x12B2400 VA: 0x12B2400
	public bool IsNewsJsonNotRubbish(NewsFeedController.InfoData newsFeedDataObj) { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E050 Offset: 0xE5E050 VA: 0xE5E050
	// RVA: 0x12B2484 Offset: 0x12B2484 VA: 0x12B2484
	public void ConsumeItem(int boostAmount, int creditAmount, AjaxRequestUnityWebRequestCallback callback, Dictionary<string, object> callBackedVars) { }

	// RVA: 0x12B2568 Offset: 0x12B2568 VA: 0x12B2568
	public void RequstPreorderBonusSet() { }

	// RVA: 0x12B26E8 Offset: 0x12B26E8 VA: 0x12B26E8
	private void RequstPreorderBonusSetCallBack(UnityWebRequest response) { }

	// RVA: 0x12B289C Offset: 0x12B289C VA: 0x12B289C
	private void ShowNotEnoughModal(bool isCredits) { }

	// RVA: 0x12B2BEC Offset: 0x12B2BEC VA: 0x12B2BEC
	public int GetSaveSlots() { }

	// RVA: 0x12B2C14 Offset: 0x12B2C14 VA: 0x12B2C14
	public void SetSaveSlots(int value) { }

	// RVA: 0x12B2C3C Offset: 0x12B2C3C VA: 0x12B2C3C
	public bool HasVipLite() { }

	// RVA: 0x12B2C8C Offset: 0x12B2C8C VA: 0x12B2C8C
	public bool HasVip() { }

	// RVA: 0x12B2CC4 Offset: 0x12B2CC4 VA: 0x12B2CC4
	public bool HasGoldVip() { }

	// RVA: 0x12B2CEC Offset: 0x12B2CEC VA: 0x12B2CEC
	public void SetVip(bool value) { }

	// RVA: 0x12B1650 Offset: 0x12B1650 VA: 0x12B1650
	public int GetUserCurCreditAmount() { }

	// RVA: 0x12B2D18 Offset: 0x12B2D18 VA: 0x12B2D18
	public void SetCreditAmount(int creditAmount) { }

	// RVA: 0x12B2D40 Offset: 0x12B2D40 VA: 0x12B2D40
	public void AddCredits(int creditAmount, GameObject creditLocation) { }

	// RVA: 0x12B2E54 Offset: 0x12B2E54 VA: 0x12B2E54
	public int GetCurUserBoostAmount() { }

	// RVA: 0x12B2E80 Offset: 0x12B2E80 VA: 0x12B2E80
	public void SetCurUserBoostAmount(int value) { }

	// RVA: 0x12B2EA8 Offset: 0x12B2EA8 VA: 0x12B2EA8
	public void AddBoosts(int value, bool isShop, GameObject boostLocation) { }

	// RVA: 0x12B2FA4 Offset: 0x12B2FA4 VA: 0x12B2FA4
	public DateTime GetFreePackEndTime() { }

	// RVA: 0x12B3088 Offset: 0x12B3088 VA: 0x12B3088
	public double DaysPassedSincelastPurchase() { }

	// RVA: 0x12B31B4 Offset: 0x12B31B4 VA: 0x12B31B4
	private double DaysPassedSincePurchasedItem(long purchaseDateData) { }

	// RVA: 0x12B329C Offset: 0x12B329C VA: 0x12B329C
	public bool HasBoughtCurrentSpecialOffer() { }

	// RVA: 0x12B34C4 Offset: 0x12B34C4 VA: 0x12B34C4
	public double GetMoneySpentInPastTime(int days) { }

	// RVA: 0x12B37EC Offset: 0x12B37EC VA: 0x12B37EC
	public double CurUserSpentAmount() { }

	// RVA: 0x12B3834 Offset: 0x12B3834 VA: 0x12B3834
	public DateTime GetSpecialOfferEndTime() { }

	// RVA: 0x12B3944 Offset: 0x12B3944 VA: 0x12B3944
	public string GetSpecialOfferType() { }

	// RVA: 0x12B3974 Offset: 0x12B3974 VA: 0x12B3974
	public void UpdateFreePackTime(long Val) { }

	// RVA: 0x12B399C Offset: 0x12B399C VA: 0x12B399C
	public void AddSaveSlots(int val) { }

	// RVA: 0x12B07BC Offset: 0x12B07BC VA: 0x12B07BC
	public string GetCurUserID() { }

	// RVA: 0x12B3A4C Offset: 0x12B3A4C VA: 0x12B3A4C
	public void ClaimDailyLoginRewards(Action<bool> dailyLoginModalHandler, GameObject rewardOrigin) { }

	// RVA: 0x12B3B30 Offset: 0x12B3B30 VA: 0x12B3B30
	private void ClaimDailyLoginRewardsCallBack(UnityWebRequest response) { }

	// RVA: 0x12B3D78 Offset: 0x12B3D78 VA: 0x12B3D78
	public bool CanShowPreOrderBonusClaim() { }

	// RVA: 0x12B3F1C Offset: 0x12B3F1C VA: 0x12B3F1C
	public void SimulationTestForDailyLoginRewards(int credits, int boosts, GameObject origin) { }

	// RVA: 0x12AFD2C Offset: 0x12AFD2C VA: 0x12AFD2C
	public bool JsonDataGetSuccess(JObject data) { }

	// RVA: 0x12B3FC4 Offset: 0x12B3FC4 VA: 0x12B3FC4
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E0B4 Offset: 0xE5E0B4 VA: 0xE5E0B4
	// RVA: 0x12B4064 Offset: 0x12B4064 VA: 0x12B4064
	private bool <WaitForCorrectTime>b__13_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E0C4 Offset: 0xE5E0C4 VA: 0xE5E0C4
	// RVA: 0x12B4074 Offset: 0x12B4074 VA: 0x12B4074
	private void <SaveUserDataCallback>b__30_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E0D4 Offset: 0xE5E0D4 VA: 0xE5E0D4
	// RVA: 0x12B40EC Offset: 0x12B40EC VA: 0x12B40EC
	private void <SaveUserDataCallback>b__30_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E0E4 Offset: 0xE5E0E4 VA: 0xE5E0E4
	// RVA: 0x12B4164 Offset: 0x12B4164 VA: 0x12B4164
	private void <GetNewsFeedDataCallBack>b__32_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B1E8 Offset: 0xE3B1E8 VA: 0xE3B1E8
