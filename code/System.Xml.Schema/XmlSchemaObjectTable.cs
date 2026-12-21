// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 203490-203540

public class XmlSchemaObjectTable // TypeDefIndex: 2355
{
	// Fields
	private Dictionary<XmlQualifiedName, XmlSchemaObject> table; // 0x10
	private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries; // 0x18

	// Properties
	public int Count { get; }
	public XmlSchemaObject Item { get; }
	public ICollection Values { get; }

	// Methods

	// RVA: 0x1A748C4 Offset: 0x1A748C4 VA: 0x1A748C4
	internal void .ctor() { }

	// RVA: 0x1A85E18 Offset: 0x1A85E18 VA: 0x1A85E18
	internal void Add(XmlQualifiedName name, XmlSchemaObject value) { }

	// RVA: 0x1A85EB0 Offset: 0x1A85EB0 VA: 0x1A85EB0
	internal void Insert(XmlQualifiedName name, XmlSchemaObject value) { }

	// RVA: 0x1A86048 Offset: 0x1A86048 VA: 0x1A86048
	internal void Replace(XmlQualifiedName name, XmlSchemaObject value) { }

	// RVA: 0x1A86120 Offset: 0x1A86120 VA: 0x1A86120
	internal void Clear() { }

	// RVA: 0x1A86190 Offset: 0x1A86190 VA: 0x1A86190
	internal void Remove(XmlQualifiedName name) { }

	// RVA: 0x1A85F9C Offset: 0x1A85F9C VA: 0x1A85F9C
	private int FindIndexByValue(XmlSchemaObject xso) { }

	// RVA: 0x1A7E1D8 Offset: 0x1A7E1D8 VA: 0x1A7E1D8
	public int get_Count() { }

	// RVA: 0x1A86250 Offset: 0x1A86250 VA: 0x1A86250
	public bool Contains(XmlQualifiedName name) { }

	// RVA: 0x1A82878 Offset: 0x1A82878 VA: 0x1A82878
	public XmlSchemaObject get_Item(XmlQualifiedName name) { }

	// RVA: 0x1A76F68 Offset: 0x1A76F68 VA: 0x1A76F68
	public ICollection get_Values() { }

	// RVA: 0x1A862F4 Offset: 0x1A862F4 VA: 0x1A862F4
	public IDictionaryEnumerator GetEnumerator() { }
}

// Namespace: 
