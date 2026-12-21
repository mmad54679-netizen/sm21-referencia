// namespace: (global)
// kind: class
// source: dump.cs lines 195286-195318

private class DatatypeImplementation.SchemaDatatypeMap : IComparable // TypeDefIndex: 2169
{
	// Fields
	private string name; // 0x10
	private DatatypeImplementation type; // 0x18
	private int parentIndex; // 0x20

	// Properties
	public string Name { get; }
	public int ParentIndex { get; }

	// Methods

	// RVA: 0x205EDAC Offset: 0x205EDAC VA: 0x205EDAC
	internal void .ctor(string name, DatatypeImplementation type) { }

	// RVA: 0x205EDE4 Offset: 0x205EDE4 VA: 0x205EDE4
	internal void .ctor(string name, DatatypeImplementation type, int parentIndex) { }

	// RVA: 0x2061434 Offset: 0x2061434 VA: 0x2061434
	public static DatatypeImplementation op_Explicit(DatatypeImplementation.SchemaDatatypeMap sdm) { }

	// RVA: 0x206144C Offset: 0x206144C VA: 0x206144C
	public string get_Name() { }

	// RVA: 0x2061454 Offset: 0x2061454 VA: 0x2061454
	public int get_ParentIndex() { }

	// RVA: 0x206145C Offset: 0x206145C VA: 0x206145C Slot: 4
	public int CompareTo(object obj) { }
}

// Namespace: System.Xml.Schema
