// namespace: UnityEngine.Analytics
// kind: class
// source: dump.cs lines 305821-305860

public static class Analytics // TypeDefIndex: 4908
{
	// Methods

	[ThreadSafeAttribute] // RVA: 0xDEE15C Offset: 0xDEE15C VA: 0xDEE15C
	// RVA: 0x2BC53B8 Offset: 0x2BC53B8 VA: 0x2BC53B8
	internal static bool IsInitialized() { }

	[StaticAccessorAttribute] // RVA: 0xDEE16C Offset: 0xDEE16C VA: 0xDEE16C
	// RVA: 0x2BC53EC Offset: 0x2BC53EC VA: 0x2BC53EC
	private static AnalyticsResult Transaction(string productId, double amount, string currency, string receiptPurchaseData, string signature, bool usingIAPService) { }

	[StaticAccessorAttribute] // RVA: 0xDEE1A8 Offset: 0xDEE1A8 VA: 0xDEE1A8
	// RVA: 0x2BC546C Offset: 0x2BC546C VA: 0x2BC546C
	private static AnalyticsResult SendCustomEventName(string customEventName) { }

	[StaticAccessorAttribute] // RVA: 0xDEE1E4 Offset: 0xDEE1E4 VA: 0xDEE1E4
	// RVA: 0x2BC54AC Offset: 0x2BC54AC VA: 0x2BC54AC
	private static AnalyticsResult SendCustomEvent(CustomEventData eventData) { }

	[ThreadSafeAttribute] // RVA: 0xDEE220 Offset: 0xDEE220 VA: 0xDEE220
	[StaticAccessorAttribute] // RVA: 0xDEE220 Offset: 0xDEE220 VA: 0xDEE220
	// RVA: 0x2BC54EC Offset: 0x2BC54EC VA: 0x2BC54EC
	internal static bool QueueEvent(string eventName, object parameters, int ver, string prefix) { }

	// RVA: 0x2BC5554 Offset: 0x2BC5554 VA: 0x2BC5554
	public static AnalyticsResult SetUserId(string userId) { }

	// RVA: 0x2BC5604 Offset: 0x2BC5604 VA: 0x2BC5604
	private static AnalyticsResult SendUserInfoEvent(object param) { }

	// RVA: 0x2BC56D4 Offset: 0x2BC56D4 VA: 0x2BC56D4
	public static AnalyticsResult Transaction(string productId, Decimal amount, string currency, string receiptPurchaseData, string signature, bool usingIAPService) { }

	// RVA: 0x2BC58B0 Offset: 0x2BC58B0 VA: 0x2BC58B0
	public static AnalyticsResult CustomEvent(string customEventName, IDictionary<string, object> eventData) { }
}

// Namespace: 
[Serializable]
