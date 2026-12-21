// namespace: (global)
// kind: class
// source: dump.cs lines 435073-435286

public class CustomerDataControllerDupe : MonoBehaviour // TypeDefIndex: 8159
{
	// Fields
	public static CustomerDataControllerDupe Instance; // 0x0
	public List<NewsFeedController.InfoData> NewsFeedData; // 0x18
	public CustomerData CustomerDataHolder; // 0x20
	public DateTime minValue; // 0x28
	public bool FirstTimeUserProfile; // 0x30
	public bool TimerIsMisMatched; // 0x31
	public DateTime ServerTime; // 0x38
	private Action<bool> dailyLoginModalHandler; // 0x40
	private GameObject dailyLoginRewardOrigin; // 0x48

	// Methods

	// RVA: 0x12B58C4 Offset: 0x12B58C4 VA: 0x12B58C4
	public void Awake() { }

	// RVA: 0x12B59E4 Offset: 0x12B59E4 VA: 0x12B59E4
	public void Update() { }

	// RVA: 0x12B5A2C Offset: 0x12B5A2C VA: 0x12B5A2C
	public void OnApplicationPause(bool pause) { }

	// RVA: 0x12B5AF4 Offset: 0x12B5AF4 VA: 0x12B5AF4
	public void LogConsole(string log) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4BA6C Offset: 0xE4BA6C VA: 0xE4BA6C
	// RVA: 0x12B5A84 Offset: 0x12B5A84 VA: 0x12B5A84
	private IEnumerator WaitForCorrectTime() { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BAD0 Offset: 0xE4BAD0 VA: 0xE4BAD0
	// RVA: 0x12B5B24 Offset: 0x12B5B24 VA: 0x12B5B24
	public void GetCustomerData() { }

	// RVA: 0x12B5BE4 Offset: 0x12B5BE4 VA: 0x12B5BE4
	private void GetCustomerDataCallback(UnityWebRequest response) { }

	// RVA: 0x12B62B0 Offset: 0x12B62B0 VA: 0x12B62B0
	public void FillCustomerData(JObject parsedResult) { }

	// RVA: 0x12B6A64 Offset: 0x12B6A64 VA: 0x12B6A64
	public void UpdateCustomerData(JObject parsedResult) { }

	// RVA: 0x12B6508 Offset: 0x12B6508 VA: 0x12B6508
	public void FirstGameLaunchSetUp(bool skipAds) { }

	// RVA: 0x12B640C Offset: 0x12B640C VA: 0x12B640C
	private void FreshUserProfileSetUp() { }

	// RVA: 0x12B6C14 Offset: 0x12B6C14 VA: 0x12B6C14
	public void UpdateDeviceInformation() { }

	// RVA: 0x12B72BC Offset: 0x12B72BC VA: 0x12B72BC
	public CustomerDeviceData GenerateNewDeviceData() { }

	// RVA: 0x12B6E44 Offset: 0x12B6E44 VA: 0x12B6E44
	private string GetCountryCode() { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BB34 Offset: 0xE4BB34 VA: 0xE4BB34
	// RVA: 0x12B74F0 Offset: 0x12B74F0 VA: 0x12B74F0
	public void SaveUserManagerprofileLoadingScreen(AjaxRequestUnityWebRequestCallbackDupe callback) { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BB98 Offset: 0xE4BB98 VA: 0xE4BB98
	// RVA: 0x12B75B4 Offset: 0x12B75B4 VA: 0x12B75B4
	public void SaveUserManagerProfile(AjaxRequestUnityWebRequestCallbackDupe callback) { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BBFC Offset: 0xE4BBFC VA: 0xE4BBFC
	// RVA: 0x12B7678 Offset: 0x12B7678 VA: 0x12B7678
	private Task<string> GetAdvertisingID() { }

	// RVA: 0x12B7770 Offset: 0x12B7770 VA: 0x12B7770
	public void UpdateMetaData(JObject parsedMetaDeta) { }

	// RVA: 0x12B786C Offset: 0x12B786C VA: 0x12B786C
	public bool HaveEnoughCredits(int creditsToTake) { }

	// RVA: 0x12B78C4 Offset: 0x12B78C4 VA: 0x12B78C4
	public bool HasPurchasedItem(string itemName) { }

	// RVA: 0x12B6824 Offset: 0x12B6824 VA: 0x12B6824
	public bool IsValidApplicationVersion() { }

	// RVA: 0x12B79A8 Offset: 0x12B79A8 VA: 0x12B79A8
	public void SaveUserDataCallback(UnityWebRequest response) { }

	// RVA: 0x12B68A4 Offset: 0x12B68A4 VA: 0x12B68A4
	public void GetNewsFeedData() { }

	// RVA: 0x12B7F78 Offset: 0x12B7F78 VA: 0x12B7F78
	public void GetNewsFeedDataCallBack(UnityWebRequest response) { }

	// RVA: 0x12B8598 Offset: 0x12B8598 VA: 0x12B8598
	public bool IsNewsJsonNotRubbish(NewsFeedController.InfoData newsFeedDataObj) { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BC60 Offset: 0xE4BC60 VA: 0xE4BC60
	// RVA: 0x12B861C Offset: 0x12B861C VA: 0x12B861C
	public void ConsumeItem(int boostAmount, int creditAmount, AjaxRequestUnityWebRequestCallbackDupe callback, Dictionary<string, object> callBackedVars) { }

	// RVA: 0x12B8700 Offset: 0x12B8700 VA: 0x12B8700
	public void RequstPreorderBonusSet() { }

	// RVA: 0x12B8880 Offset: 0x12B8880 VA: 0x12B8880
	private void RequstPreorderBonusSetCallBack(UnityWebRequest response) { }

	// RVA: 0x12B8A34 Offset: 0x12B8A34 VA: 0x12B8A34
	private void ShowNotEnoughModal(bool isCredits) { }

	// RVA: 0x12B8D84 Offset: 0x12B8D84 VA: 0x12B8D84
	public int GetSaveSlots() { }

	// RVA: 0x12B8DAC Offset: 0x12B8DAC VA: 0x12B8DAC
	public void SetSaveSlots(int value) { }

	// RVA: 0x12B8DD4 Offset: 0x12B8DD4 VA: 0x12B8DD4
	public bool HasVipLite() { }

	// RVA: 0x12B8E24 Offset: 0x12B8E24 VA: 0x12B8E24
	public bool HasVip() { }

	// RVA: 0x12B8E5C Offset: 0x12B8E5C VA: 0x12B8E5C
	public bool HasGoldVip() { }

	// RVA: 0x12B8E84 Offset: 0x12B8E84 VA: 0x12B8E84
	public void SetVip(bool value) { }

	// RVA: 0x12B7898 Offset: 0x12B7898 VA: 0x12B7898
	public int GetUserCurCreditAmount() { }

	// RVA: 0x12B8EB0 Offset: 0x12B8EB0 VA: 0x12B8EB0
	public void SetCreditAmount(int creditAmount) { }

	// RVA: 0x12B8ED8 Offset: 0x12B8ED8 VA: 0x12B8ED8
	public void AddCredits(int creditAmount, GameObject creditLocation) { }

	// RVA: 0x12B8FEC Offset: 0x12B8FEC VA: 0x12B8FEC
	public int GetCurUserBoostAmount() { }

	// RVA: 0x12B9018 Offset: 0x12B9018 VA: 0x12B9018
	public void SetCurUserBoostAmount(int value) { }

	// RVA: 0x12B9040 Offset: 0x12B9040 VA: 0x12B9040
	public void AddBoosts(int value, bool isShop, GameObject boostLocation) { }

	// RVA: 0x12B913C Offset: 0x12B913C VA: 0x12B913C
	public DateTime GetFreePackEndTime() { }

	// RVA: 0x12B9220 Offset: 0x12B9220 VA: 0x12B9220
	public double DaysPassedSincelastPurchase() { }

	// RVA: 0x12B934C Offset: 0x12B934C VA: 0x12B934C
	private double DaysPassedSincePurchasedItem(long purchaseDateData) { }

	// RVA: 0x12B9434 Offset: 0x12B9434 VA: 0x12B9434
	public bool HasBoughtCurrentSpecialOffer() { }

	// RVA: 0x12B965C Offset: 0x12B965C VA: 0x12B965C
	public double GetMoneySpentInPastTime(int days) { }

	// RVA: 0x12B9984 Offset: 0x12B9984 VA: 0x12B9984
	public double CurUserSpentAmount() { }

	// RVA: 0x12B99CC Offset: 0x12B99CC VA: 0x12B99CC
	public DateTime GetSpecialOfferEndTime() { }

	// RVA: 0x12B9ADC Offset: 0x12B9ADC VA: 0x12B9ADC
	public string GetSpecialOfferType() { }

	// RVA: 0x12B9B0C Offset: 0x12B9B0C VA: 0x12B9B0C
	public void UpdateFreePackTime(long Val) { }

	// RVA: 0x12B9B34 Offset: 0x12B9B34 VA: 0x12B9B34
	public void AddSaveSlots(int val) { }

	// RVA: 0x12B6B2C Offset: 0x12B6B2C VA: 0x12B6B2C
	public string GetCurUserID() { }

	// RVA: 0x12B9BE4 Offset: 0x12B9BE4 VA: 0x12B9BE4
	public void ClaimDailyLoginRewards(Action<bool> dailyLoginModalHandler, GameObject rewardOrigin) { }

	// RVA: 0x12B9CC8 Offset: 0x12B9CC8 VA: 0x12B9CC8
	private void ClaimDailyLoginRewardsCallBack(UnityWebRequest response) { }

	// RVA: 0x12B9F10 Offset: 0x12B9F10 VA: 0x12B9F10
	public bool CanShowPreOrderBonusClaim() { }

	// RVA: 0x12BA0B4 Offset: 0x12BA0B4 VA: 0x12BA0B4
	public void SimulationTestForDailyLoginRewards(int credits, int boosts, GameObject origin) { }

	// RVA: 0x12B6190 Offset: 0x12B6190 VA: 0x12B6190
	public bool JsonDataGetSuccess(JObject data) { }

	// RVA: 0x12BA15C Offset: 0x12BA15C VA: 0x12BA15C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4BCC4 Offset: 0xE4BCC4 VA: 0xE4BCC4
	// RVA: 0x12BA1FC Offset: 0x12BA1FC VA: 0x12BA1FC
	private bool <WaitForCorrectTime>b__13_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4BCD4 Offset: 0xE4BCD4 VA: 0xE4BCD4
	// RVA: 0x12BA20C Offset: 0x12BA20C VA: 0x12BA20C
	private void <SaveUserDataCallback>b__30_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4BCE4 Offset: 0xE4BCE4 VA: 0xE4BCE4
	// RVA: 0x12BA280 Offset: 0x12BA280 VA: 0x12BA280
	private void <SaveUserDataCallback>b__30_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4BCF4 Offset: 0xE4BCF4 VA: 0xE4BCF4
	// RVA: 0x12BA2F4 Offset: 0x12BA2F4 VA: 0x12BA2F4
	private void <GetNewsFeedDataCallBack>b__32_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE38F08 Offset: 0xE38F08 VA: 0xE38F08
