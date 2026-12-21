// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 401117-401168

public class Promo // TypeDefIndex: 7343
{
	// Fields
	private static JSONStore s_PromoPurchaser; // 0x0
	private static IStoreCallback s_Unity; // 0x8
	private static RuntimePlatform s_RuntimePlatform; // 0x10
	private static ILogger s_Logger; // 0x18
	private static string s_Version; // 0x20
	private static IUtil s_Util; // 0x28
	private static IAsyncWebUtil s_WebUtil; // 0x30
	private static bool s_IsReady; // 0x38
	private static string s_ProductJSON; // 0x40

	// Methods

	[PreserveAttribute] // RVA: 0xE251A4 Offset: 0xE251A4 VA: 0xE251A4
	// RVA: 0x1BAB3A8 Offset: 0x1BAB3A8 VA: 0x1BAB3A8
	public static bool IsReady() { }

	[PreserveAttribute] // RVA: 0xE251B4 Offset: 0xE251B4 VA: 0xE251B4
	// RVA: 0x1BAB3F8 Offset: 0x1BAB3F8 VA: 0x1BAB3F8
	public static string Version() { }

	// RVA: 0x1BAB448 Offset: 0x1BAB448 VA: 0x1BAB448
	internal static void InitPromo(RuntimePlatform platform, ILogger logger, string version, IUtil util, IAsyncWebUtil webUtil) { }

	// RVA: 0x1BAB51C Offset: 0x1BAB51C VA: 0x1BAB51C
	private static HashSet<Product> UpdatePromoProductList() { }

	// RVA: 0x1B98EDC Offset: 0x1B98EDC VA: 0x1B98EDC
	internal static void ProvideProductsToAds(JSONStore purchaser, IStoreCallback manager, bool shouldLog = False) { }

	// RVA: 0x1BAB7C8 Offset: 0x1BAB7C8 VA: 0x1BAB7C8
	private static void ProvideProductsToAds(HashSet<Product> productsForAds, bool shouldLog) { }

	[PreserveAttribute] // RVA: 0xE251C4 Offset: 0xE251C4 VA: 0xE251C4
	// RVA: 0x1BABD18 Offset: 0x1BABD18 VA: 0x1BABD18
	public static string QueryPromoProducts() { }

	[PreserveAttribute] // RVA: 0xE251D4 Offset: 0xE251D4 VA: 0xE251D4
	// RVA: 0x1BABD68 Offset: 0x1BABD68 VA: 0x1BABD68
	public static bool InitiatePromoPurchase(string itemRequest) { }

	[PreserveAttribute] // RVA: 0xE251E4 Offset: 0xE251E4 VA: 0xE251E4
	// RVA: 0x1BABD6C Offset: 0x1BABD6C VA: 0x1BABD6C
	public static bool InitiatePurchasingCommand(string command) { }

	// RVA: 0x1BAC728 Offset: 0x1BAC728 VA: 0x1BAC728
	internal static bool ExecPromoPurchase(string itemRequest) { }
}

// Namespace: UnityEngine.Purchasing
