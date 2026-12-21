// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87650-87684

internal class ObjectHolderList // TypeDefIndex: 1083
{
	// Fields
	internal ObjectHolder[] m_values; // 0x10
	internal int m_count; // 0x18

	// Properties
	internal int Version { get; }
	internal int Count { get; }

	// Methods

	// RVA: 0x1D82954 Offset: 0x1D82954 VA: 0x1D82954
	internal void .ctor() { }

	// RVA: 0x1D8295C Offset: 0x1D8295C VA: 0x1D8295C
	internal void .ctor(int startingSize) { }

	// RVA: 0x1D829D0 Offset: 0x1D829D0 VA: 0x1D829D0 Slot: 4
	internal virtual void Add(ObjectHolder value) { }

	// RVA: 0x1D82B14 Offset: 0x1D82B14 VA: 0x1D82B14
	internal ObjectHolderListEnumerator GetFixupEnumerator() { }

	// RVA: 0x1D82A84 Offset: 0x1D82A84 VA: 0x1D82A84
	private void EnlargeArray() { }

	// RVA: 0x1D82BCC Offset: 0x1D82BCC VA: 0x1D82BCC
	internal int get_Version() { }

	// RVA: 0x1D82BD4 Offset: 0x1D82BD4 VA: 0x1D82BD4
	internal int get_Count() { }
}

// Namespace: System.Runtime.Serialization
