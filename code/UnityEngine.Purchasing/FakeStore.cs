// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400180-400242

internal class FakeStore : JSONStore, IStoreExtension, INativeStore // TypeDefIndex: 7312
{
	// Fields
	private IStoreCallback m_Biller; // 0xA0
	private List<string> m_PurchasedProducts; // 0xA8
	public bool purchaseCalled; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE249C4 Offset: 0xE249C4 VA: 0xE249C4
	private string <unavailableProductId>k__BackingField; // 0xB8
	public FakeStoreUIMode UIMode; // 0xC0

	// Properties
	public string unavailableProductId { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE24DB8 Offset: 0xE24DB8 VA: 0xE24DB8
	// RVA: 0x1B9D348 Offset: 0x1B9D348 VA: 0x1B9D348 Slot: 23
	public string get_unavailableProductId() { }

	// RVA: 0x1B9D350 Offset: 0x1B9D350 VA: 0x1B9D350 Slot: 8
	public override void Initialize(IStoreCallback biller) { }

	// RVA: 0x1B9D510 Offset: 0x1B9D510 VA: 0x1B9D510 Slot: 20
	public void RetrieveProducts(string json) { }

	// RVA: 0x1B9DC20 Offset: 0x1B9DC20 VA: 0x1B9DC20
	public void StoreRetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefinitions) { }

	// RVA: 0x1B9E4C8 Offset: 0x1B9E4C8 VA: 0x1B9E4C8 Slot: 21
	public void Purchase(string productJSON, string developerPayload) { }

	// RVA: 0x1B9E764 Offset: 0x1B9E764 VA: 0x1B9E764
	private void FakePurchase(ProductDefinition product, string developerPayload) { }

	// RVA: 0x1B9E95C Offset: 0x1B9E95C VA: 0x1B9E95C Slot: 22
	public void FinishTransaction(string productJSON, string transactionID) { }

	// RVA: 0x1B9E960 Offset: 0x1B9E960 VA: 0x1B9E960 Slot: 11
	public override void FinishTransaction(ProductDefinition product, string transactionId) { }

	// RVA: -1 Offset: -1 Slot: 24
	protected virtual bool StartUI<T>(object model, FakeStore.DialogType dialogType, Action<bool, T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AC2E8 Offset: 0x16AC2E8 VA: 0x16AC2E8
	|-FakeStore.StartUI<Int32Enum>
	|-FakeStore.StartUI<InitializationFailureReason>
	|-FakeStore.StartUI<PurchaseFailureReason>
	|
	|-RVA: 0x16AC2F0 Offset: 0x16AC2F0 VA: 0x16AC2F0
	|-FakeStore.StartUI<object>
	*/

	// RVA: 0x1B9E964 Offset: 0x1B9E964 VA: 0x1B9E964
	public void .ctor() { }

	[DebuggerHiddenAttribute] // RVA: 0xE24DC8 Offset: 0xE24DC8 VA: 0xE24DC8
	[CompilerGeneratedAttribute] // RVA: 0xE24DC8 Offset: 0xE24DC8 VA: 0xE24DC8
	// RVA: 0x1B9E9D0 Offset: 0x1B9E9D0 VA: 0x1B9E9D0
	private void <>n__0(string id, string receipt, string transactionID) { }
}

// Namespace: 
