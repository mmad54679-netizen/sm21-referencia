// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87685-87708

internal class ObjectHolderListEnumerator // TypeDefIndex: 1084
{
	// Fields
	private bool m_isFixupEnumerator; // 0x10
	private ObjectHolderList m_list; // 0x18
	private int m_startingVersion; // 0x20
	private int m_currPos; // 0x24

	// Properties
	internal ObjectHolder Current { get; }

	// Methods

	// RVA: 0x1D82B78 Offset: 0x1D82B78 VA: 0x1D82B78
	internal void .ctor(ObjectHolderList list, bool isFixupEnumerator) { }

	// RVA: 0x1D82BDC Offset: 0x1D82BDC VA: 0x1D82BDC
	internal bool MoveNext() { }

	// RVA: 0x1D82C90 Offset: 0x1D82C90 VA: 0x1D82C90
	internal ObjectHolder get_Current() { }
}

// Namespace: System.Runtime.Serialization
