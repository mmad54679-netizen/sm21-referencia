// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 353171-353196

internal class StoreListenerProxy : IInternalStoreListener // TypeDefIndex: 6067
{
	// Fields
	private AnalyticsReporter m_Analytics; // 0x10
	private IStoreListener m_ForwardTo; // 0x18
	private IExtensionProvider m_Extensions; // 0x20

	// Methods

	// RVA: 0x2B68A68 Offset: 0x2B68A68 VA: 0x2B68A68
	public void .ctor(IStoreListener forwardTo, AnalyticsReporter analytics, IExtensionProvider extensions) { }

	// RVA: 0x2B68AA8 Offset: 0x2B68AA8 VA: 0x2B68AA8 Slot: 7
	public void OnInitialized(IStoreController controller) { }

	// RVA: 0x2B68B74 Offset: 0x2B68B74 VA: 0x2B68B74 Slot: 4
	public void OnInitializeFailed(InitializationFailureReason error) { }

	// RVA: 0x2B68C34 Offset: 0x2B68C34 VA: 0x2B68C34 Slot: 5
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) { }

	// RVA: 0x2B68D0C Offset: 0x2B68D0C VA: 0x2B68D0C Slot: 6
	public void OnPurchaseFailed(Product i, PurchaseFailureReason p) { }
}

// Namespace: UnityEngine.Purchasing
