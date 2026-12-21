// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87584-87606

internal class FixupHolderList // TypeDefIndex: 1081
{
	// Fields
	internal FixupHolder[] m_values; // 0x10
	internal int m_count; // 0x18

	// Methods

	// RVA: 0x1EEBC38 Offset: 0x1EEBC38 VA: 0x1EEBC38
	internal void .ctor() { }

	// RVA: 0x1EEBC40 Offset: 0x1EEBC40 VA: 0x1EEBC40
	internal void .ctor(int startingSize) { }

	// RVA: 0x1EEBCB4 Offset: 0x1EEBCB4 VA: 0x1EEBCB4 Slot: 4
	internal virtual void Add(FixupHolder fixup) { }

	// RVA: 0x1EEBD68 Offset: 0x1EEBD68 VA: 0x1EEBD68
	private void EnlargeArray() { }
}

// Namespace: System.Runtime.Serialization
[Serializable]
