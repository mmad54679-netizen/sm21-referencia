// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400286-400377

internal class UIFakeStore : FakeStore // TypeDefIndex: 7316
{
	// Fields
	private UIFakeStore.DialogRequest m_CurrentDialog; // 0xC8
	private int m_LastSelectedDropdownIndex; // 0xD0
	private GameObject UIFakeStoreCanvasPrefab; // 0xD8
	private Canvas m_Canvas; // 0xE0
	private GameObject m_EventSystem; // 0xE8
	private string m_ParentGameObjectPath; // 0xF0

	// Methods

	// RVA: 0x2B07128 Offset: 0x2B07128 VA: 0x2B07128
	public void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 24
	protected override bool StartUI<T>(object model, FakeStore.DialogType dialogType, Action<bool, T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AC500 Offset: 0x16AC500 VA: 0x16AC500
	|-UIFakeStore.StartUI<Int32Enum>
	|
	|-RVA: 0x16ACA48 Offset: 0x16ACA48 VA: 0x16ACA48
	|-UIFakeStore.StartUI<object>
	*/

	// RVA: 0x2B07130 Offset: 0x2B07130 VA: 0x2B07130
	private bool StartUI(string queryText, string okayButtonText, string cancelButtonText, List<string> options, Action<bool, int> callback) { }

	// RVA: 0x2B07204 Offset: 0x2B07204 VA: 0x2B07204
	private void InstantiateDialog() { }

	// RVA: 0x2B07C78 Offset: 0x2B07C78 VA: 0x2B07C78
	private string CreatePurchaseQuestion(ProductDefinition definition) { }

	// RVA: 0x2B07CE0 Offset: 0x2B07CE0 VA: 0x2B07CE0
	private string CreateRetrieveProductsQuestion(ReadOnlyCollection<ProductDefinition> definitions) { }

	// RVA: 0x2B07A8C Offset: 0x2B07A8C VA: 0x2B07A8C
	private Button GetOkayButton() { }

	// RVA: 0x2B07B00 Offset: 0x2B07B00 VA: 0x2B07B00
	private Button GetCancelButton() { }

	// RVA: 0x2B07C1C Offset: 0x2B07C1C VA: 0x2B07C1C
	private GameObject GetCancelButtonGameObject() { }

	// RVA: 0x2B078E4 Offset: 0x2B078E4 VA: 0x2B078E4
	private Text GetOkayButtonText() { }

	// RVA: 0x2B07958 Offset: 0x2B07958 VA: 0x2B07958
	private Text GetCancelButtonText() { }

	// RVA: 0x2B079CC Offset: 0x2B079CC VA: 0x2B079CC
	private Dropdown GetDropdown() { }

	// RVA: 0x2B07BC0 Offset: 0x2B07BC0 VA: 0x2B07BC0
	private GameObject GetDropdownContainerGameObject() { }

	// RVA: 0x2B07EA4 Offset: 0x2B07EA4 VA: 0x2B07EA4
	private void OkayButtonClicked() { }

	// RVA: 0x2B080C4 Offset: 0x2B080C4 VA: 0x2B080C4
	private void CancelButtonClicked() { }

	// RVA: 0x2B08168 Offset: 0x2B08168 VA: 0x2B08168
	private void DropdownValueChanged(int selectedItem) { }

	// RVA: 0x2B07F6C Offset: 0x2B07F6C VA: 0x2B07F6C
	private void CloseDialog() { }

	// RVA: 0x2B071EC Offset: 0x2B071EC VA: 0x2B071EC
	public bool IsShowingDialog() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24E00 Offset: 0xE24E00 VA: 0xE24E00
	// RVA: 0x2B08170 Offset: 0x2B08170 VA: 0x2B08170
	private void <InstantiateDialog>b__16_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24E10 Offset: 0xE24E10 VA: 0xE24E10
	// RVA: 0x2B08178 Offset: 0x2B08178 VA: 0x2B08178
	private void <InstantiateDialog>b__16_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24E20 Offset: 0xE24E20 VA: 0xE24E20
	// RVA: 0x2B0817C Offset: 0x2B0817C VA: 0x2B0817C
	private void <InstantiateDialog>b__16_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE24E30 Offset: 0xE24E30 VA: 0xE24E30
	// RVA: 0x2B08180 Offset: 0x2B08180 VA: 0x2B08180
	private void <InstantiateDialog>b__16_3(int selectedItem) { }
}

// Namespace: 
