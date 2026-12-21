// namespace: (global)
// kind: class
// source: dump.cs lines 311872-311918

public class DebugUI.Foldout : DebugUI.Container, DebugUI.IValueField // TypeDefIndex: 5084
{
	// Fields
	public bool opened; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xDF570C Offset: 0xDF570C VA: 0xDF570C
	private string[] <columnLabels>k__BackingField; // 0x48

	// Properties
	public bool isReadOnly { get; }
	public string[] columnLabels { get; set; }

	// Methods

	// RVA: 0x1DB5718 Offset: 0x1DB5718 VA: 0x1DB5718
	public bool get_isReadOnly() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF72E0 Offset: 0xDF72E0 VA: 0xDF72E0
	// RVA: 0x1DB5720 Offset: 0x1DB5720 VA: 0x1DB5720
	public string[] get_columnLabels() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF72F0 Offset: 0xDF72F0 VA: 0xDF72F0
	// RVA: 0x1DB5728 Offset: 0x1DB5728 VA: 0x1DB5728
	public void set_columnLabels(string[] value) { }

	// RVA: 0x1DB5730 Offset: 0x1DB5730 VA: 0x1DB5730
	public void .ctor() { }

	// RVA: 0x1DB5734 Offset: 0x1DB5734 VA: 0x1DB5734
	public void .ctor(string displayName, ObservableList<DebugUI.Widget> children, string[] columnLabels) { }

	// RVA: 0x1DB575C Offset: 0x1DB575C VA: 0x1DB575C
	public bool GetValue() { }

	// RVA: 0x1DB5764 Offset: 0x1DB5764 VA: 0x1DB5764 Slot: 18
	private object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }

	// RVA: 0x1DB57C8 Offset: 0x1DB57C8 VA: 0x1DB57C8 Slot: 19
	public void SetValue(object value) { }

	// RVA: 0x1DB5850 Offset: 0x1DB5850 VA: 0x1DB5850 Slot: 20
	public object ValidateValue(object value) { }

	// RVA: 0x1DB5858 Offset: 0x1DB5858 VA: 0x1DB5858
	public void SetValue(bool value) { }
}

// Namespace: 
