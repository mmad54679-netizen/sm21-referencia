// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193588-193625

internal class ForwardAxis // TypeDefIndex: 2125
{
	// Fields
	private DoubleLinkAxis topNode; // 0x10
	private DoubleLinkAxis rootNode; // 0x18
	private bool isAttribute; // 0x20
	private bool isDss; // 0x21
	private bool isSelfAxis; // 0x22

	// Properties
	internal DoubleLinkAxis RootNode { get; }
	internal DoubleLinkAxis TopNode { get; }
	internal bool IsAttribute { get; }
	internal bool IsDss { get; }
	internal bool IsSelfAxis { get; }

	// Methods

	// RVA: 0x15FBA6C Offset: 0x15FBA6C VA: 0x15FBA6C
	internal DoubleLinkAxis get_RootNode() { }

	// RVA: 0x15FBA74 Offset: 0x15FBA74 VA: 0x15FBA74
	internal DoubleLinkAxis get_TopNode() { }

	// RVA: 0x15FBA7C Offset: 0x15FBA7C VA: 0x15FBA7C
	internal bool get_IsAttribute() { }

	// RVA: 0x15FBA84 Offset: 0x15FBA84 VA: 0x15FBA84
	internal bool get_IsDss() { }

	// RVA: 0x15FBA8C Offset: 0x15FBA8C VA: 0x15FBA8C
	internal bool get_IsSelfAxis() { }

	// RVA: 0x15FBA94 Offset: 0x15FBA94 VA: 0x15FBA94
	public void .ctor(DoubleLinkAxis axis, bool isdesorself) { }
}

// Namespace: System.Xml.Schema
