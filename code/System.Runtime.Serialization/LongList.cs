// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87607-87649

internal class LongList // TypeDefIndex: 1082
{
	// Fields
	private long[] m_values; // 0x10
	private int m_count; // 0x18
	private int m_totalItems; // 0x1C
	private int m_currentItem; // 0x20

	// Properties
	internal int Count { get; }
	internal long Current { get; }

	// Methods

	// RVA: 0x1D81AD8 Offset: 0x1D81AD8 VA: 0x1D81AD8
	internal void .ctor() { }

	// RVA: 0x1D81AE0 Offset: 0x1D81AE0 VA: 0x1D81AE0
	internal void .ctor(int startingSize) { }

	// RVA: 0x1D81B54 Offset: 0x1D81B54 VA: 0x1D81B54
	internal void Add(long value) { }

	// RVA: 0x1D81C70 Offset: 0x1D81C70 VA: 0x1D81C70
	internal int get_Count() { }

	// RVA: 0x1D81C78 Offset: 0x1D81C78 VA: 0x1D81C78
	internal void StartEnumeration() { }

	// RVA: 0x1D81C84 Offset: 0x1D81C84 VA: 0x1D81C84
	internal bool MoveNext() { }

	// RVA: 0x1D81CEC Offset: 0x1D81CEC VA: 0x1D81CEC
	internal long get_Current() { }

	// RVA: 0x1D81D2C Offset: 0x1D81D2C VA: 0x1D81D2C
	internal bool RemoveElement(long value) { }

	// RVA: 0x1D81BE0 Offset: 0x1D81BE0 VA: 0x1D81BE0
	private void EnlargeArray() { }
}

// Namespace: System.Runtime.Serialization
