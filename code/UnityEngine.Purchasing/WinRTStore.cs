// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 401562-401597

internal class WinRTStore : AbstractStore, IWindowsIAPCallback, IMicrosoftExtensions, IStoreExtension // TypeDefIndex: 7362
{
	// Fields
	private IWindowsIAP win8; // 0x10
	private IStoreCallback callback; // 0x18
	private IUtil util; // 0x20
	private ILogger logger; // 0x28
	private bool m_CanReceivePurchases; // 0x30

	// Methods

	// RVA: 0x2B098C0 Offset: 0x2B098C0 VA: 0x2B098C0
	public void .ctor(IWindowsIAP win8, IUtil util, ILogger logger) { }

	// RVA: 0x2B09900 Offset: 0x2B09900 VA: 0x2B09900 Slot: 8
	public override void Initialize(IStoreCallback biller) { }

	// RVA: 0x2B09908 Offset: 0x2B09908 VA: 0x2B09908 Slot: 9
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefs) { }

	// RVA: 0x2B09C70 Offset: 0x2B09C70 VA: 0x2B09C70 Slot: 11
	public override void FinishTransaction(ProductDefinition product, string transactionId) { }

	// RVA: 0x2B09B40 Offset: 0x2B09B40 VA: 0x2B09B40
	private void init(int delay) { }

	// RVA: 0x2B09D34 Offset: 0x2B09D34 VA: 0x2B09D34 Slot: 10
	public override void Purchase(ProductDefinition product, string developerPayload) { }

	// RVA: 0x2B09E00 Offset: 0x2B09E00 VA: 0x2B09E00
	public void restoreTransactions(bool pausing) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE248C8 Offset: 0xE248C8 VA: 0xE248C8
[Serializable]
