// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194086-194114

internal class SelectorActiveAxis : ActiveAxis // TypeDefIndex: 2136
{
	// Fields
	private ConstraintStruct cs; // 0x28
	private ArrayList KSs; // 0x30
	private int KSpointer; // 0x38

	// Properties
	public int lastDepth { get; }

	// Methods

	// RVA: 0x1911690 Offset: 0x1911690 VA: 0x1911690
	public int get_lastDepth() { }

	// RVA: 0x1911740 Offset: 0x1911740 VA: 0x1911740
	public void .ctor(Asttree axisTree, ConstraintStruct cs) { }

	// RVA: 0x19117C0 Offset: 0x19117C0 VA: 0x19117C0 Slot: 4
	public override bool EndElement(string localname, string URN) { }

	// RVA: 0x1911810 Offset: 0x1911810 VA: 0x1911810
	public int PushKS(int errline, int errcol) { }

	// RVA: 0x1911AE8 Offset: 0x1911AE8 VA: 0x1911AE8
	public KeySequence PopKS() { }
}

// Namespace: System.Xml.Schema
