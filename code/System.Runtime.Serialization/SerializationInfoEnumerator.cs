// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 88201-88245

public sealed class SerializationInfoEnumerator : IEnumerator // TypeDefIndex: 1101
{
	// Fields
	private string[] m_members; // 0x10
	private object[] m_data; // 0x18
	private Type[] m_types; // 0x20
	private int m_numItems; // 0x28
	private int m_currItem; // 0x2C
	private bool m_current; // 0x30

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public SerializationEntry Current { get; }
	public string Name { get; }
	public object Value { get; }
	public Type ObjectType { get; }

	// Methods

	// RVA: 0x1EBFCF8 Offset: 0x1EBFCF8 VA: 0x1EBFCF8
	internal void .ctor(string[] members, object[] info, Type[] types, int numItems) { }

	// RVA: 0x1EC1158 Offset: 0x1EC1158 VA: 0x1EC1158 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x1EC1184 Offset: 0x1EC1184 VA: 0x1EC1184 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x1EC12A8 Offset: 0x1EC12A8 VA: 0x1EC12A8
	public SerializationEntry get_Current() { }

	// RVA: 0x1EC13BC Offset: 0x1EC13BC VA: 0x1EC13BC Slot: 6
	public void Reset() { }

	// RVA: 0x1EC13CC Offset: 0x1EC13CC VA: 0x1EC13CC
	public string get_Name() { }

	// RVA: 0x1EC1494 Offset: 0x1EC1494 VA: 0x1EC1494
	public object get_Value() { }

	// RVA: 0x1EC155C Offset: 0x1EC155C VA: 0x1EC155C
	public Type get_ObjectType() { }
}

// Namespace: System.Runtime.Serialization
