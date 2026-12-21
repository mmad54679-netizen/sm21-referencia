// namespace: UnityEngine.Rendering.UI
// kind: class
// source: dump.cs lines 316943-316985

public class DebugUIHandlerBitField : DebugUIHandlerWidget // TypeDefIndex: 5214
{
	// Fields
	public Text nameLabel; // 0x58
	public UIFoldout valueToggle; // 0x60
	public List<DebugUIHandlerIndirectToggle> toggles; // 0x68
	private DebugUI.BitField m_Field; // 0x70
	private DebugUIHandlerContainer m_Container; // 0x78

	// Methods

	// RVA: 0x1DBF834 Offset: 0x1DBF834 VA: 0x1DBF834 Slot: 5
	internal override void SetWidget(DebugUI.Widget widget) { }

	// RVA: 0x1DBFB2C Offset: 0x1DBFB2C VA: 0x1DBFB2C
	private bool GetValue(int index) { }

	// RVA: 0x1DBFBE8 Offset: 0x1DBFBE8 VA: 0x1DBFBE8
	private void SetValue(int index, bool value) { }

	// RVA: 0x1DBFF00 Offset: 0x1DBFF00 VA: 0x1DBFF00 Slot: 6
	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	// RVA: 0x1DC0164 Offset: 0x1DC0164 VA: 0x1DC0164 Slot: 7
	public override void OnDeselection() { }

	// RVA: 0x1DC0194 Offset: 0x1DC0194 VA: 0x1DC0194 Slot: 9
	public override void OnIncrement(bool fast) { }

	// RVA: 0x1DC01B4 Offset: 0x1DC01B4 VA: 0x1DC01B4 Slot: 10
	public override void OnDecrement(bool fast) { }

	// RVA: 0x1DC01D4 Offset: 0x1DC01D4 VA: 0x1DC01D4 Slot: 8
	public override void OnAction() { }

	// RVA: 0x1DC01FC Offset: 0x1DC01FC VA: 0x1DC01FC Slot: 12
	public override DebugUIHandlerWidget Next() { }

	// RVA: 0x1DC0368 Offset: 0x1DC0368 VA: 0x1DC0368
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.UI
