// namespace: (global)
// kind: class
// source: dump.cs lines 312649-312752

public class DebugUI.Panel : DebugUI.IContainer, IComparable<DebugUI.Panel> // TypeDefIndex: 5102
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF579C Offset: 0xDF579C VA: 0xDF579C
	private DebugUI.Flags <flags>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF57AC Offset: 0xDF57AC VA: 0xDF57AC
	private string <displayName>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDF57BC Offset: 0xDF57BC VA: 0xDF57BC
	private int <groupIndex>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDF57CC Offset: 0xDF57CC VA: 0xDF57CC
	private ObservableList<DebugUI.Widget> <children>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDF57DC Offset: 0xDF57DC VA: 0xDF57DC
	private Action<DebugUI.Panel> onSetDirty; // 0x30

	// Properties
	public DebugUI.Flags flags { get; set; }
	public string displayName { get; set; }
	public int groupIndex { get; set; }
	public string queryPath { get; }
	public bool isEditorOnly { get; }
	public bool isRuntimeOnly { get; }
	public bool isInactiveInEditor { get; }
	public bool editorForceUpdate { get; }
	public ObservableList<DebugUI.Widget> children { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF7400 Offset: 0xDF7400 VA: 0xDF7400
	// RVA: 0x1DB5B80 Offset: 0x1DB5B80 VA: 0x1DB5B80
	public DebugUI.Flags get_flags() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7410 Offset: 0xDF7410 VA: 0xDF7410
	// RVA: 0x1DB5B88 Offset: 0x1DB5B88 VA: 0x1DB5B88
	public void set_flags(DebugUI.Flags value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7420 Offset: 0xDF7420 VA: 0xDF7420
	// RVA: 0x1DB5B90 Offset: 0x1DB5B90 VA: 0x1DB5B90 Slot: 5
	public string get_displayName() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7430 Offset: 0xDF7430 VA: 0xDF7430
	// RVA: 0x1DB5B98 Offset: 0x1DB5B98 VA: 0x1DB5B98 Slot: 6
	public void set_displayName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7440 Offset: 0xDF7440 VA: 0xDF7440
	// RVA: 0x1DB5BA0 Offset: 0x1DB5BA0 VA: 0x1DB5BA0
	public int get_groupIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7450 Offset: 0xDF7450 VA: 0xDF7450
	// RVA: 0x1DB5BA8 Offset: 0x1DB5BA8 VA: 0x1DB5BA8
	public void set_groupIndex(int value) { }

	// RVA: 0x1DB5BB0 Offset: 0x1DB5BB0 VA: 0x1DB5BB0 Slot: 7
	public string get_queryPath() { }

	// RVA: 0x1DB5BB8 Offset: 0x1DB5BB8 VA: 0x1DB5BB8
	public bool get_isEditorOnly() { }

	// RVA: 0x1DB5BC4 Offset: 0x1DB5BC4 VA: 0x1DB5BC4
	public bool get_isRuntimeOnly() { }

	// RVA: 0x1DB5BD0 Offset: 0x1DB5BD0 VA: 0x1DB5BD0
	public bool get_isInactiveInEditor() { }

	// RVA: 0x1DB5C00 Offset: 0x1DB5C00 VA: 0x1DB5C00
	public bool get_editorForceUpdate() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7460 Offset: 0xDF7460 VA: 0xDF7460
	// RVA: 0x1DB5C0C Offset: 0x1DB5C0C VA: 0x1DB5C0C Slot: 4
	public ObservableList<DebugUI.Widget> get_children() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7470 Offset: 0xDF7470 VA: 0xDF7470
	// RVA: 0x1DB5C14 Offset: 0x1DB5C14 VA: 0x1DB5C14
	private void set_children(ObservableList<DebugUI.Widget> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7480 Offset: 0xDF7480 VA: 0xDF7480
	// RVA: 0x1DB5C1C Offset: 0x1DB5C1C VA: 0x1DB5C1C
	public void add_onSetDirty(Action<DebugUI.Panel> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7490 Offset: 0xDF7490 VA: 0xDF7490
	// RVA: 0x1DB5CC0 Offset: 0x1DB5CC0 VA: 0x1DB5CC0
	public void remove_onSetDirty(Action<DebugUI.Panel> value) { }

	// RVA: 0x1DB5D64 Offset: 0x1DB5D64 VA: 0x1DB5D64
	public void .ctor() { }

	// RVA: 0x1DB5F0C Offset: 0x1DB5F0C VA: 0x1DB5F0C Slot: 9
	protected virtual void OnItemAdded(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e) { }

	// RVA: 0x1DB5F68 Offset: 0x1DB5F68 VA: 0x1DB5F68 Slot: 10
	protected virtual void OnItemRemoved(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e) { }

	// RVA: 0x1DB4950 Offset: 0x1DB4950 VA: 0x1DB4950
	public void SetDirty() { }

	// RVA: 0x1DB5FC4 Offset: 0x1DB5FC4 VA: 0x1DB5FC4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1DB6200 Offset: 0x1DB6200 VA: 0x1DB6200 Slot: 8
	private int System.IComparable<UnityEngine.Rendering.DebugUI.Panel>.CompareTo(DebugUI.Panel other) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF51AC Offset: 0xDF51AC VA: 0xDF51AC
[Serializable]
