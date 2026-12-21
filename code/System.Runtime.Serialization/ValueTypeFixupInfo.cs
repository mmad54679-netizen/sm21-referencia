// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 88322-88351

internal class ValueTypeFixupInfo // TypeDefIndex: 1105
{
	// Fields
	private long m_containerID; // 0x10
	private FieldInfo m_parentField; // 0x18
	private int[] m_parentIndex; // 0x20

	// Properties
	public long ContainerID { get; }
	public FieldInfo ParentField { get; }
	public int[] ParentIndex { get; }

	// Methods

	// RVA: 0x1EC19D0 Offset: 0x1EC19D0 VA: 0x1EC19D0
	public void .ctor(long containerID, FieldInfo member, int[] parentIndex) { }

	// RVA: 0x1EC1B28 Offset: 0x1EC1B28 VA: 0x1EC1B28
	public long get_ContainerID() { }

	// RVA: 0x1EC1B30 Offset: 0x1EC1B30 VA: 0x1EC1B30
	public FieldInfo get_ParentField() { }

	// RVA: 0x1EC1B38 Offset: 0x1EC1B38 VA: 0x1EC1B38
	public int[] get_ParentIndex() { }
}

// Namespace: System.Runtime.Serialization.Formatters
[ComVisibleAttribute] // RVA: 0xD91B20 Offset: 0xD91B20 VA: 0xD91B20
[Serializable]
