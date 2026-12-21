// namespace: (global)
// kind: class
// source: dump.cs lines 312784-312863

public abstract class DebugUI.Widget // TypeDefIndex: 5105
{
	// Fields
	protected DebugUI.Panel m_Panel; // 0x10
	protected DebugUI.IContainer m_Parent; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDF57EC Offset: 0xDF57EC VA: 0xDF57EC
	private DebugUI.Flags <flags>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDF57FC Offset: 0xDF57FC VA: 0xDF57FC
	private string <displayName>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDF580C Offset: 0xDF580C VA: 0xDF580C
	private string <queryPath>k__BackingField; // 0x30

	// Properties
	public virtual DebugUI.Panel panel { get; set; }
	public virtual DebugUI.IContainer parent { get; set; }
	public DebugUI.Flags flags { get; set; }
	public string displayName { get; set; }
	public string queryPath { get; set; }
	public bool isEditorOnly { get; }
	public bool isRuntimeOnly { get; }
	public bool isInactiveInEditor { get; }

	// Methods

	// RVA: 0x1DB660C Offset: 0x1DB660C VA: 0x1DB660C Slot: 4
	public virtual DebugUI.Panel get_panel() { }

	// RVA: 0x1DB6614 Offset: 0x1DB6614 VA: 0x1DB6614 Slot: 5
	internal virtual void set_panel(DebugUI.Panel value) { }

	// RVA: 0x1DB661C Offset: 0x1DB661C VA: 0x1DB661C Slot: 6
	public virtual DebugUI.IContainer get_parent() { }

	// RVA: 0x1DB6624 Offset: 0x1DB6624 VA: 0x1DB6624 Slot: 7
	internal virtual void set_parent(DebugUI.IContainer value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF74A0 Offset: 0xDF74A0 VA: 0xDF74A0
	// RVA: 0x1DB662C Offset: 0x1DB662C VA: 0x1DB662C
	public DebugUI.Flags get_flags() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF74B0 Offset: 0xDF74B0 VA: 0xDF74B0
	// RVA: 0x1DB6634 Offset: 0x1DB6634 VA: 0x1DB6634
	public void set_flags(DebugUI.Flags value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF74C0 Offset: 0xDF74C0 VA: 0xDF74C0
	// RVA: 0x1DB663C Offset: 0x1DB663C VA: 0x1DB663C Slot: 8
	public string get_displayName() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF74D0 Offset: 0xDF74D0 VA: 0xDF74D0
	// RVA: 0x1DB6644 Offset: 0x1DB6644 VA: 0x1DB6644 Slot: 9
	public void set_displayName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF74E0 Offset: 0xDF74E0 VA: 0xDF74E0
	// RVA: 0x1DB664C Offset: 0x1DB664C VA: 0x1DB664C Slot: 10
	public string get_queryPath() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF74F0 Offset: 0xDF74F0 VA: 0xDF74F0
	// RVA: 0x1DB6654 Offset: 0x1DB6654 VA: 0x1DB6654
	private void set_queryPath(string value) { }

	// RVA: 0x1DB665C Offset: 0x1DB665C VA: 0x1DB665C
	public bool get_isEditorOnly() { }

	// RVA: 0x1DB6668 Offset: 0x1DB6668 VA: 0x1DB6668
	public bool get_isRuntimeOnly() { }

	// RVA: 0x1DB6674 Offset: 0x1DB6674 VA: 0x1DB6674
	public bool get_isInactiveInEditor() { }

	// RVA: 0x1DB47FC Offset: 0x1DB47FC VA: 0x1DB47FC Slot: 11
	internal virtual void GenerateQueryPath() { }

	// RVA: 0x1DB66A4 Offset: 0x1DB66A4 VA: 0x1DB66A4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1DB4058 Offset: 0x1DB4058 VA: 0x1DB4058
	protected void .ctor() { }
}

// Namespace: 
