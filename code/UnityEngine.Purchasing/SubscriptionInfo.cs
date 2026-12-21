// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 401426-401453

public class SubscriptionInfo // TypeDefIndex: 7349
{
	// Fields
	private Result is_subscribed; // 0x10
	private Result is_expired; // 0x14
	private Result is_cancelled; // 0x18
	private Result is_free_trial; // 0x1C
	private Result is_auto_renewing; // 0x20
	private Result is_introductory_price_period; // 0x24
	private string productId; // 0x28
	private DateTime purchaseDate; // 0x30
	private DateTime subscriptionExpireDate; // 0x38
	private DateTime subscriptionCancelDate; // 0x40
	private TimeSpan remainedTime; // 0x48
	private string introductory_price; // 0x50
	private TimeSpan introductory_price_period; // 0x58
	private long introductory_price_cycles; // 0x60

	// Methods

	// RVA: 0x2B03F70 Offset: 0x2B03F70 VA: 0x2B03F70
	public void .ctor(AppleInAppPurchaseReceipt r, string intro_json) { }

	// RVA: 0x2B046EC Offset: 0x2B046EC VA: 0x2B046EC
	public Result isExpired() { }
}

// Namespace: UnityEngine.Purchasing
