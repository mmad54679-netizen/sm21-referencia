// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193489-193530

internal class AxisStack // TypeDefIndex: 2122
{
	// Fields
	private ArrayList stack; // 0x10
	private ForwardAxis subtree; // 0x18
	private ActiveAxis parent; // 0x20

	// Properties
	internal ForwardAxis Subtree { get; }
	internal int Length { get; }

	// Methods

	// RVA: 0x194FE64 Offset: 0x194FE64 VA: 0x194FE64
	internal ForwardAxis get_Subtree() { }

	// RVA: 0x194FE6C Offset: 0x194FE6C VA: 0x194FE6C
	internal int get_Length() { }

	// RVA: 0x194D550 Offset: 0x194D550 VA: 0x194D550
	public void .ctor(ForwardAxis faxis, ActiveAxis parent) { }

	// RVA: 0x194FE90 Offset: 0x194FE90 VA: 0x194FE90
	internal void Push(int depth) { }

	// RVA: 0x194FF2C Offset: 0x194FF2C VA: 0x194FF2C
	internal void Pop() { }

	// RVA: 0x194FDE4 Offset: 0x194FDE4 VA: 0x194FDE4
	internal static bool Equal(string thisname, string thisURN, string name, string URN) { }

	// RVA: 0x194D9B4 Offset: 0x194D9B4 VA: 0x194D9B4
	internal void MoveToParent(string name, string URN, int depth) { }

	// RVA: 0x194D744 Offset: 0x194D744 VA: 0x194D744
	internal bool MoveToChild(string name, string URN, int depth) { }

	// RVA: 0x194DC18 Offset: 0x194DC18 VA: 0x194DC18
	internal bool MoveToAttribute(string name, string URN, int depth) { }
}

// Namespace: System.Xml.Schema
