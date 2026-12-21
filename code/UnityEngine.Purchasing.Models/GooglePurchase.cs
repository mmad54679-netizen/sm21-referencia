// namespace: UnityEngine.Purchasing.Models
// kind: class
// source: dump.cs lines 401911-401935

internal class GooglePurchase // TypeDefIndex: 7370
{
	// Fields
	public AndroidJavaObject javaPurchase; // 0x10
	public int purchaseState; // 0x18
	public string sku; // 0x20
	public string orderId; // 0x28
	public string receipt; // 0x30
	public string signature; // 0x38
	public string originalJson; // 0x40
	public string purchaseToken; // 0x48

	// Methods

	// RVA: 0x1BA8A44 Offset: 0x1BA8A44 VA: 0x1BA8A44
	internal void .ctor(AndroidJavaObject purchase, AndroidJavaObject skuDetails) { }

	// RVA: 0x1BA8F58 Offset: 0x1BA8F58 VA: 0x1BA8F58 Slot: 4
	public virtual bool IsAcknowledged() { }

	// RVA: 0x1BA9064 Offset: 0x1BA9064 VA: 0x1BA9064 Slot: 5
	public virtual bool IsPurchased() { }
}

// Namespace: UnityEngine.Purchasing.Models
