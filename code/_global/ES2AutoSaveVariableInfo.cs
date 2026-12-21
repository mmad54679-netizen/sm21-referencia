// namespace: (global)
// kind: class
// source: dump.cs lines 413627-413728

public class ES2AutoSaveVariableInfo : IES2Selectable // TypeDefIndex: 7662
{
	// Fields
	[SerializeField] // RVA: 0xE2BC44 Offset: 0xE2BC44 VA: 0xE2BC44
	public string name; // 0x10
	[SerializeField] // RVA: 0xE2BC54 Offset: 0xE2BC54 VA: 0xE2BC54
	public string id; // 0x18
	[SerializeField] // RVA: 0xE2BC64 Offset: 0xE2BC64 VA: 0xE2BC64
	public string previousID; // 0x20
	[SerializeField] // RVA: 0xE2BC74 Offset: 0xE2BC74 VA: 0xE2BC74
	public bool isComponent; // 0x28
	[SerializeField] // RVA: 0xE2BC84 Offset: 0xE2BC84 VA: 0xE2BC84
	private bool _selected; // 0x29
	[CompilerGeneratedAttribute] // RVA: 0xE2BC94 Offset: 0xE2BC94 VA: 0xE2BC94
	private bool <selectionChanged>k__BackingField; // 0x2A
	[SerializeField] // RVA: 0xE2BCA4 Offset: 0xE2BCA4 VA: 0xE2BCA4
	private bool saveButtonSelected; // 0x2B
	[SerializeField] // RVA: 0xE2BCB4 Offset: 0xE2BCB4 VA: 0xE2BCB4
	public bool isProperty; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE2BCC4 Offset: 0xE2BCC4 VA: 0xE2BCC4
	private bool <buttonSelectionChanged>k__BackingField; // 0x2D
	public string assemblyQualifiedTypeName; // 0x30
	public List<string> variableIDs; // 0x38
	public GameObject gameObject; // 0x40
	public ES2AutoSave _autoSave; // 0x48

	// Properties
	public bool selected { get; set; }
	[SerializeField] // RVA: 0xE37740 Offset: 0xE37740 VA: 0xE37740
	public bool selectionChanged { get; set; }
	public bool buttonSelected { get; set; }
	public bool buttonSelectionChanged { get; set; }
	public ES2AutoSave autoSave { get; set; }
	public Object undoRecordObject { get; }
	public Type type { get; set; }
	public bool HasButtonSelectedVariables { get; }

	// Methods

	// RVA: 0x2227828 Offset: 0x2227828 VA: 0x2227828 Slot: 4
	public bool get_selected() { }

	// RVA: 0x2227830 Offset: 0x2227830 VA: 0x2227830 Slot: 5
	public void set_selected(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE33EB0 Offset: 0xE33EB0 VA: 0xE33EB0
	// RVA: 0x2227844 Offset: 0x2227844 VA: 0x2227844 Slot: 6
	public bool get_selectionChanged() { }

	[CompilerGeneratedAttribute] // RVA: 0xE33EC0 Offset: 0xE33EC0 VA: 0xE33EC0
	// RVA: 0x222784C Offset: 0x222784C VA: 0x222784C Slot: 7
	public void set_selectionChanged(bool value) { }

	// RVA: 0x2227858 Offset: 0x2227858 VA: 0x2227858 Slot: 8
	public bool get_buttonSelected() { }

	// RVA: 0x2227860 Offset: 0x2227860 VA: 0x2227860 Slot: 9
	public void set_buttonSelected(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE33ED0 Offset: 0xE33ED0 VA: 0xE33ED0
	// RVA: 0x2227874 Offset: 0x2227874 VA: 0x2227874 Slot: 10
	public bool get_buttonSelectionChanged() { }

	[CompilerGeneratedAttribute] // RVA: 0xE33EE0 Offset: 0xE33EE0 VA: 0xE33EE0
	// RVA: 0x222787C Offset: 0x222787C VA: 0x222787C Slot: 11
	public void set_buttonSelectionChanged(bool value) { }

	// RVA: 0x2227888 Offset: 0x2227888 VA: 0x2227888
	public ES2AutoSave get_autoSave() { }

	// RVA: 0x22236D0 Offset: 0x22236D0 VA: 0x22236D0
	public void set_autoSave(ES2AutoSave value) { }

	// RVA: 0x2227928 Offset: 0x2227928 VA: 0x2227928 Slot: 12
	public Object get_undoRecordObject() { }

	// RVA: 0x222363C Offset: 0x222363C VA: 0x222363C
	public Type get_type() { }

	// RVA: 0x22235FC Offset: 0x22235FC VA: 0x22235FC
	public void set_type(Type value) { }

	// RVA: 0x222792C Offset: 0x222792C VA: 0x222792C
	public bool get_HasButtonSelectedVariables() { }

	// RVA: 0x22234D8 Offset: 0x22234D8 VA: 0x22234D8
	public void .ctor() { }

	// RVA: 0x22232BC Offset: 0x22232BC VA: 0x22232BC
	public void .ctor(string name, Type type, bool isProperty, ES2AutoSave autoSave, ES2AutoSaveVariableInfo previous) { }

	// RVA: 0x2227A30 Offset: 0x2227A30 VA: 0x2227A30
	public ES2AutoSaveVariableInfo GetVariableInfo(string name) { }

	// RVA: 0x2227B10 Offset: 0x2227B10 VA: 0x2227B10
	public ES2AutoSaveVariableInfo AddVariableInfo(string name, Type type, bool isProperty, ES2AutoSave autoSave, ES2AutoSaveVariableInfo previous) { }

	// RVA: 0x2227C2C Offset: 0x2227C2C VA: 0x2227C2C
	public void DeleteVariableInfo(string id) { }
}

// Namespace: 
