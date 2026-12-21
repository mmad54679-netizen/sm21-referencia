// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399522-399555

internal class UDPImpl : JSONStore, IUDPExtensions, IStoreExtension // TypeDefIndex: 7282
{
	// Fields
	private INativeUDPStore m_Bindings; // 0xA0
	private object m_UserInfo; // 0xA8
	private string m_LastInitError; // 0xB0
	private bool m_Initialized; // 0xB8

	// Methods

	// RVA: 0x2B05EBC Offset: 0x2B05EBC VA: 0x2B05EBC
	public void SetNativeStore(INativeUDPStore nativeUdpStore) { }

	// RVA: 0x2B05EC4 Offset: 0x2B05EC4 VA: 0x2B05EC4 Slot: 8
	public override void Initialize(IStoreCallback callback) { }

	// RVA: 0x2B05ECC Offset: 0x2B05ECC VA: 0x2B05ECC Slot: 9
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products) { }

	// RVA: 0x2B060B0 Offset: 0x2B060B0 VA: 0x2B060B0 Slot: 10
	public override void Purchase(ProductDefinition product, string developerPayload) { }

	// RVA: 0x2B061F0 Offset: 0x2B061F0 VA: 0x2B061F0 Slot: 11
	public override void FinishTransaction(ProductDefinition product, string transactionId) { }

	// RVA: 0x2B062DC Offset: 0x2B062DC VA: 0x2B062DC
	private static void DictionaryToStringProperty(Dictionary<string, object> dic, object info) { }

	// RVA: 0x2B0645C Offset: 0x2B0645C VA: 0x2B0645C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24770 Offset: 0xE24770 VA: 0xE24770
