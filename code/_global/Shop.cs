// namespace: (global)
// kind: class
// source: dump.cs lines 523553-523658

public class Shop : MonoBehaviour // TypeDefIndex: 10236
{
	// Fields
	private const int YouthSpotlightCapRating = 88;
	public static bool onDrawOpenPack; // 0x0
	public static GameObject buttonSource; // 0x8
	public static GameObject giveClubPointsSource; // 0x10
	public static string buyClubPointsProductName; // 0x18
	public static int buyClubPointsCost; // 0x20
	public static int buyClubPointsAmount; // 0x24
	public static GameObject giveCashInjectionSource; // 0x28
	private static PurchasedProductData localSavedData; // 0x30

	// Methods

	// RVA: 0x12220FC Offset: 0x12220FC VA: 0x12220FC
	public static Dictionary<string, string> GetShopPrices() { }

	// RVA: 0x1222330 Offset: 0x1222330 VA: 0x1222330
	public static Dictionary<string, Decimal> GetShopPricesDecimal() { }

	// RVA: 0x1222554 Offset: 0x1222554 VA: 0x1222554
	public static void PurchaseInAppProduct(string id, GameObject source) { }

	// RVA: 0x1222ADC Offset: 0x1222ADC VA: 0x1222ADC
	public static void GiveDynamicPurchasedProduct(JObject rewards, PurchasedProductData sendupData) { }

	// RVA: 0x1223260 Offset: 0x1223260 VA: 0x1223260
	private static void CheckBoughtBoost(string ProductId) { }

	// RVA: 0x1223504 Offset: 0x1223504 VA: 0x1223504
	public static void AnimateProduct(string productID) { }

	// RVA: 0x1223954 Offset: 0x1223954 VA: 0x1223954
	private static void AnimateVIP() { }

	// RVA: 0x122415C Offset: 0x122415C VA: 0x122415C
	public static void PurchaseNONIapItem(string productID) { }

	// RVA: 0x1224344 Offset: 0x1224344 VA: 0x1224344
	private static int GetInGameCreditCost(string productID) { }

	// RVA: 0x122461C Offset: 0x122461C VA: 0x122461C
	public static void PurchaseNonIAPItemCallBack(UnityWebRequest response) { }

	// RVA: 0x12235FC Offset: 0x12235FC VA: 0x12235FC
	private static void AnimateCredits(string productID) { }

	// RVA: 0x1223B90 Offset: 0x1223B90 VA: 0x1223B90
	private static void AnimateBundle(string productID) { }

	// RVA: 0x12252C0 Offset: 0x12252C0 VA: 0x12252C0
	public static void GiveClubPoints(int clubPoints, int creditsToTake, GameObject source) { }

	// RVA: 0x1225550 Offset: 0x1225550 VA: 0x1225550
	public static void GiveClubPointsCallback(UnityWebRequest response) { }

	// RVA: 0x1225734 Offset: 0x1225734 VA: 0x1225734
	public static void updateClubPoints(int balance, int points) { }

	// RVA: 0x1224E84 Offset: 0x1224E84 VA: 0x1224E84
	private static void ShowNotEnoughCreditsModal() { }

	// RVA: 0x12258E0 Offset: 0x12258E0 VA: 0x12258E0
	public static void GiveBundle(int credits, double cash, int[] boosts, GameObject source, bool save = True) { }

	// RVA: 0x1225A0C Offset: 0x1225A0C VA: 0x1225A0C
	public static void GiveCashInjection(double amount, GameObject source, int creditsToTake) { }

	// RVA: 0x1225CF8 Offset: 0x1225CF8 VA: 0x1225CF8
	public static void GiveCashInjectionCallback(UnityWebRequest response) { }

	// RVA: 0x1225014 Offset: 0x1225014 VA: 0x1225014
	public static void UpdateCashInjection(int balance, double amount) { }

	// RVA: 0x1222F74 Offset: 0x1222F74 VA: 0x1222F74
	public static void BundleCashInjection(double amount, PurchasedProductData sendUpData) { }

	// RVA: 0x1225F84 Offset: 0x1225F84 VA: 0x1225F84
	public static void SendUpMissingPurchaseItem(PurchasedProductData sendupData) { }

	// RVA: 0x12260B0 Offset: 0x12260B0 VA: 0x12260B0
	private static void SendUpMissingPurchaseItemCallBack(UnityWebRequest response) { }

	// RVA: 0x122625C Offset: 0x122625C VA: 0x122625C
	public static double AverageTeamRatingForShopPrices(int numPlayers = 15) { }

	// RVA: 0x1226444 Offset: 0x1226444 VA: 0x1226444
	public static double AverageTeamRatingForShopPricesYouth(int numPlayers = 15) { }

	// RVA: 0x1226638 Offset: 0x1226638 VA: 0x1226638
	public static void ResetFacilities() { }

	// RVA: 0x1226800 Offset: 0x1226800 VA: 0x1226800
	public static void ResetFacilitiesCallback(UnityWebRequest response) { }

	// RVA: 0x1226A74 Offset: 0x1226A74 VA: 0x1226A74
	public void .ctor() { }

	// RVA: 0x1226A7C Offset: 0x1226A7C VA: 0x1226A7C
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B408 Offset: 0xE3B408 VA: 0xE3B408
[Serializable]
