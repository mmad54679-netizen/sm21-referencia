// namespace: (global)
// kind: class
// source: dump.cs lines 413487-413606

public class ES2AutoSave : MonoBehaviour, IES2Selectable // TypeDefIndex: 7660
{
	// Fields
	[SerializeField] // RVA: 0xE2BB34 Offset: 0xE2BB34 VA: 0xE2BB34
	public List<ES2AutoSaveVariableInfo> variableCache; // 0x18
	[SerializeField] // RVA: 0xE2BB44 Offset: 0xE2BB44 VA: 0xE2BB44
	public List<ES2AutoSaveComponentInfo> components; // 0x20
	[SerializeField] // RVA: 0xE2BB54 Offset: 0xE2BB54 VA: 0xE2BB54
	public ES2AutoSaveVariableInfo activeSelfVariable; // 0x28
	[SerializeField] // RVA: 0xE2BB64 Offset: 0xE2BB64 VA: 0xE2BB64
	public ES2AutoSaveVariableInfo nameVariable; // 0x30
	[SerializeField] // RVA: 0xE2BB74 Offset: 0xE2BB74 VA: 0xE2BB74
	public ES2AutoSaveVariableInfo tagVariable; // 0x38
	[SerializeField] // RVA: 0xE2BB84 Offset: 0xE2BB84 VA: 0xE2BB84
	public ES2AutoSaveVariableInfo layerVariable; // 0x40
	[SerializeField] // RVA: 0xE2BB94 Offset: 0xE2BB94 VA: 0xE2BB94
	public ES2AutoSaveVariableInfo parentVariable; // 0x48
	[SerializeField] // RVA: 0xE2BBA4 Offset: 0xE2BBA4 VA: 0xE2BBA4
	public string id; // 0x50
	[SerializeField] // RVA: 0xE2BBB4 Offset: 0xE2BBB4 VA: 0xE2BBB4
	public string prefabID; // 0x58
	[SerializeField] // RVA: 0xE2BBC4 Offset: 0xE2BBC4 VA: 0xE2BBC4
	public bool isInitialised; // 0x60
	[SerializeField] // RVA: 0xE2BBD4 Offset: 0xE2BBD4 VA: 0xE2BBD4
	public bool _selected; // 0x61
	[CompilerGeneratedAttribute] // RVA: 0xE2BBE4 Offset: 0xE2BBE4 VA: 0xE2BBE4
	private bool <selectionChanged>k__BackingField; // 0x62
	[SerializeField] // RVA: 0xE2BBF4 Offset: 0xE2BBF4 VA: 0xE2BBF4
	public bool saveButtonSelected; // 0x63
	[CompilerGeneratedAttribute] // RVA: 0xE2BC04 Offset: 0xE2BC04 VA: 0xE2BC04
	private bool <buttonSelectionChanged>k__BackingField; // 0x64
	[SerializeField] // RVA: 0xE2BC14 Offset: 0xE2BC14 VA: 0xE2BC14
	public Color color; // 0x68
	[SerializeField] // RVA: 0xE2BC24 Offset: 0xE2BC24 VA: 0xE2BC24
	public Transform transform; // 0x78

	// Properties
	public Object undoRecordObject { get; }
	public bool selected { get; set; }
	public bool selectionChanged { get; set; }
	public bool buttonSelected { get; set; }
	public bool buttonSelectionChanged { get; set; }
	public bool hasButtonSelectedComponents { get; }
	public bool isPrefab { get; }

	// Methods

	// RVA: 0x222249C Offset: 0x222249C VA: 0x222249C Slot: 12
	public Object get_undoRecordObject() { }

	// RVA: 0x22224A0 Offset: 0x22224A0 VA: 0x22224A0 Slot: 4
	public bool get_selected() { }

	// RVA: 0x22224A8 Offset: 0x22224A8 VA: 0x22224A8 Slot: 5
	public void set_selected(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE33E70 Offset: 0xE33E70 VA: 0xE33E70
	// RVA: 0x22224BC Offset: 0x22224BC VA: 0x22224BC Slot: 6
	public bool get_selectionChanged() { }

	[CompilerGeneratedAttribute] // RVA: 0xE33E80 Offset: 0xE33E80 VA: 0xE33E80
	// RVA: 0x22224C4 Offset: 0x22224C4 VA: 0x22224C4 Slot: 7
	public void set_selectionChanged(bool value) { }

	// RVA: 0x22224D0 Offset: 0x22224D0 VA: 0x22224D0 Slot: 8
	public bool get_buttonSelected() { }

	// RVA: 0x22224D8 Offset: 0x22224D8 VA: 0x22224D8 Slot: 9
	public void set_buttonSelected(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE33E90 Offset: 0xE33E90 VA: 0xE33E90
	// RVA: 0x22224EC Offset: 0x22224EC VA: 0x22224EC Slot: 10
	public bool get_buttonSelectionChanged() { }

	[CompilerGeneratedAttribute] // RVA: 0xE33EA0 Offset: 0xE33EA0 VA: 0xE33EA0
	// RVA: 0x22224F4 Offset: 0x22224F4 VA: 0x22224F4 Slot: 11
	public void set_buttonSelectionChanged(bool value) { }

	// RVA: 0x2222500 Offset: 0x2222500 VA: 0x2222500
	public bool get_hasButtonSelectedComponents() { }

	// RVA: 0x22225F4 Offset: 0x22225F4 VA: 0x22225F4
	public bool get_isPrefab() { }

	// RVA: 0x2222618 Offset: 0x2222618 VA: 0x2222618
	public ES2AutoSaveVariableInfo GetCachedVariableInfo(string id) { }

	// RVA: 0x2222728 Offset: 0x2222728 VA: 0x2222728
	public ES2AutoSaveVariableInfo CacheVariableInfo(ES2AutoSaveVariableInfo variable) { }

	// RVA: 0x2222798 Offset: 0x2222798 VA: 0x2222798
	public void RemoveCachedVariableInfo(string id) { }

	// RVA: 0x22228C0 Offset: 0x22228C0 VA: 0x22228C0
	public void Awake() { }

	// RVA: 0x2222DB0 Offset: 0x2222DB0 VA: 0x2222DB0
	public ES2AutoSaveComponentInfo GetComponentInfo(Component c) { }

	// RVA: 0x2222EC0 Offset: 0x2222EC0 VA: 0x2222EC0
	public ES2AutoSaveComponentInfo GetComponentInfo(string id) { }

	// RVA: 0x2222FB0 Offset: 0x2222FB0 VA: 0x2222FB0
	public ES2AutoSaveComponentInfo AddComponentInfo(ES2AutoSaveComponentInfo info) { }

	// RVA: 0x2223020 Offset: 0x2223020 VA: 0x2223020
	public static ES2AutoSave AddAutoSave(GameObject go, Color color, bool hide, bool generateID, string id) { }

	// RVA: 0x22233C4 Offset: 0x22233C4 VA: 0x22233C4
	public static ES2AutoSave GetAutoSave(GameObject go) { }

	// RVA: 0x2222BE4 Offset: 0x2222BE4 VA: 0x2222BE4
	public static string GenerateID() { }

	// RVA: 0x222341C Offset: 0x222341C VA: 0x222341C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
