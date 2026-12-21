// namespace: System.Runtime.Serialization
// kind: struct
// source: dump.cs lines 88176-88200

public struct SerializationEntry // TypeDefIndex: 1100
{
	// Fields
	private Type m_type; // 0x0
	private object m_value; // 0x8
	private string m_name; // 0x10

	// Properties
	public object Value { get; }
	public string Name { get; }

	// Methods

	// RVA: 0xF49320 Offset: 0xF49320 VA: 0xF49320
	public object get_Value() { }

	// RVA: 0xF49328 Offset: 0xF49328 VA: 0xF49328
	public string get_Name() { }

	// RVA: 0xF49330 Offset: 0xF49330 VA: 0xF49330
	internal void .ctor(string entryName, object entryValue, Type entryType) { }
}

// Namespace: System.Runtime.Serialization
[ComVisibleAttribute] // RVA: 0xD91ABC Offset: 0xD91ABC VA: 0xD91ABC
