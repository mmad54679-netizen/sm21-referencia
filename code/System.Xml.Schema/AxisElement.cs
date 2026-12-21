// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193459-193488

internal class AxisElement // TypeDefIndex: 2121
{
	// Fields
	internal DoubleLinkAxis curNode; // 0x10
	internal int rootDepth; // 0x18
	internal int curDepth; // 0x1C
	internal bool isMatch; // 0x20

	// Properties
	internal DoubleLinkAxis CurNode { get; }

	// Methods

	// RVA: 0x194FB34 Offset: 0x194FB34 VA: 0x194FB34
	internal DoubleLinkAxis get_CurNode() { }

	// RVA: 0x194FB3C Offset: 0x194FB3C VA: 0x194FB3C
	internal void .ctor(DoubleLinkAxis node, int depth) { }

	// RVA: 0x194FB7C Offset: 0x194FB7C VA: 0x194FB7C
	internal void SetDepth(int depth) { }

	// RVA: 0x194FB84 Offset: 0x194FB84 VA: 0x194FB84
	internal void MoveToParent(int depth, ForwardAxis parent) { }

	// RVA: 0x194FC78 Offset: 0x194FC78 VA: 0x194FC78
	internal bool MoveToChild(string name, string URN, int depth, ForwardAxis parent) { }
}

// Namespace: System.Xml.Schema
