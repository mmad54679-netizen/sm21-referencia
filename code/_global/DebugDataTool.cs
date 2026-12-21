// namespace: (global)
// kind: class
// source: dump.cs lines 467233-467331

public class DebugDataTool : MonoBehaviour // TypeDefIndex: 9035
{
	// Fields
	public bool hasInit; // 0x18
	private DebugDataTool.Tabs currentTab; // 0x1C
	private Dictionary<string, Dictionary<string, object>> ChangesMade; // 0x20
	private bool facilityChangesMade; // 0x28
	private bool managerTraitChangesMade; // 0x29
	private static Dictionary<DebugDataTool.Tabs, string> TabNames; // 0x0

	// Methods

	// RVA: 0x127D0B4 Offset: 0x127D0B4 VA: 0x127D0B4
	public void Init() { }

	// RVA: 0x127D6D4 Offset: 0x127D6D4 VA: 0x127D6D4
	private void InitExportButton() { }

	// RVA: 0x127D10C Offset: 0x127D10C VA: 0x127D10C
	private void DrawTabs() { }

	// RVA: 0x127D588 Offset: 0x127D588 VA: 0x127D588
	private void ToggleHeading(DebugDataTool.Tabs tab) { }

	// RVA: 0x127D3D8 Offset: 0x127D3D8 VA: 0x127D3D8
	private void DrawData(DebugDataTool.Tabs tab) { }

	// RVA: 0x127D7E0 Offset: 0x127D7E0 VA: 0x127D7E0
	private void DestroyOldRows() { }

	// RVA: 0x127DE34 Offset: 0x127DE34 VA: 0x127DE34
	private void DrawGenericData(DebugDataTool.Tabs tab, Dictionary<string, object> values) { }

	// RVA: 0x127DFA8 Offset: 0x127DFA8 VA: 0x127DFA8
	private void CreateRowForData(KeyValuePair<string, object> data, int count, DebugDataTool.Tabs tab) { }

	// RVA: 0x127E340 Offset: 0x127E340 VA: 0x127E340
	private void EditValueFromTab(DebugDataTool.Tabs tab, KeyValuePair<string, object> data, string newVal) { }

	// RVA: 0x127E5B4 Offset: 0x127E5B4 VA: 0x127E5B4
	private void AddChangeToDictionary(string className, KeyValuePair<string, object> data) { }

	// RVA: 0x127E71C Offset: 0x127E71C VA: 0x127E71C
	private void ClearOrAddClassToChanges(string className) { }

	// RVA: 0x127DAC0 Offset: 0x127DAC0 VA: 0x127DAC0
	private void DrawFacilityTreeData(DebugDataTool.Tabs tab, Dictionary<int, FacilityTree> values) { }

	// RVA: 0x127E9B0 Offset: 0x127E9B0 VA: 0x127E9B0
	private void DrawFacilityValues(FacilityLevel level, int tree) { }

	// RVA: 0x127ED8C Offset: 0x127ED8C VA: 0x127ED8C
	private void EditFacility(GameObject row, int id, int tree) { }

	// RVA: 0x127E80C Offset: 0x127E80C VA: 0x127E80C
	private void CreateFacilityTreeHeader(int tree) { }

	// RVA: 0x127DD18 Offset: 0x127DD18 VA: 0x127DD18
	private void DrawManagerTraitData(DebugDataTool.Tabs tab, List<ManagerTrait> values) { }

	// RVA: 0x127F124 Offset: 0x127F124 VA: 0x127F124
	private void DrawManagerTrait(ManagerTrait trait) { }

	// RVA: 0x127F900 Offset: 0x127F900 VA: 0x127F900
	private void EditManagerTrait(GameObject row, int traitID) { }

	// RVA: 0x127E4D0 Offset: 0x127E4D0 VA: 0x127E4D0
	private object GetClassFromTab(DebugDataTool.Tabs tab) { }

	// RVA: 0x127DE10 Offset: 0x127DE10 VA: 0x127DE10
	private Dictionary<string, object> GetValuesFromClass(DebugDataTool.Tabs tab) { }

	// RVA: 0x128000C Offset: 0x128000C VA: 0x128000C
	private Dictionary<string, object> GetValuesFromFields(object classType) { }

	// RVA: 0x1280160 Offset: 0x1280160 VA: 0x1280160
	private Dictionary<string, object> GetValuesFromFacilities(object classType) { }

	// RVA: 0x12801C4 Offset: 0x12801C4 VA: 0x12801C4
	public void CreateGenericJSONFiles() { }

	// RVA: 0x128032C Offset: 0x128032C VA: 0x128032C
	public void CreateFacilitiesJSONFile() { }

	// RVA: 0x12804C4 Offset: 0x12804C4 VA: 0x12804C4
	public void CreateManagerTraitsJSONFile() { }

	// RVA: 0x1280598 Offset: 0x1280598 VA: 0x1280598
	public void .ctor() { }

	// RVA: 0x1280608 Offset: 0x1280608 VA: 0x1280608
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F6D8 Offset: 0xE4F6D8 VA: 0xE4F6D8
	// RVA: 0x1280734 Offset: 0x1280734 VA: 0x1280734
	private void <InitExportButton>b__8_0() { }
}

// Namespace: 
