// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190957-191010

public class XmlArrayItemAttribute : Attribute // TypeDefIndex: 2058
{
	// Fields
	private string dataType; // 0x10
	private string elementName; // 0x18
	private XmlSchemaForm form; // 0x20
	private string ns; // 0x28
	private bool isNullable; // 0x30
	private bool isNullableSpecified; // 0x31
	private int nestingLevel; // 0x34
	private Type type; // 0x38

	// Properties
	public string DataType { get; }
	public string ElementName { get; }
	public XmlSchemaForm Form { get; }
	public string Namespace { get; }
	public bool IsNullable { get; }
	internal bool IsNullableSpecified { get; }
	public Type Type { get; }
	public int NestingLevel { get; }

	// Methods

	// RVA: 0x1B1E5F0 Offset: 0x1B1E5F0 VA: 0x1B1E5F0
	public string get_DataType() { }

	// RVA: 0x1B1E64C Offset: 0x1B1E64C VA: 0x1B1E64C
	public string get_ElementName() { }

	// RVA: 0x1B1E6A8 Offset: 0x1B1E6A8 VA: 0x1B1E6A8
	public XmlSchemaForm get_Form() { }

	// RVA: 0x1B1E6B0 Offset: 0x1B1E6B0 VA: 0x1B1E6B0
	public string get_Namespace() { }

	// RVA: 0x1B1E6B8 Offset: 0x1B1E6B8 VA: 0x1B1E6B8
	public bool get_IsNullable() { }

	// RVA: 0x1B1E6C0 Offset: 0x1B1E6C0 VA: 0x1B1E6C0
	internal bool get_IsNullableSpecified() { }

	// RVA: 0x1B1E6C8 Offset: 0x1B1E6C8 VA: 0x1B1E6C8
	public Type get_Type() { }

	// RVA: 0x1B1E6D0 Offset: 0x1B1E6D0 VA: 0x1B1E6D0
	public int get_NestingLevel() { }

	// RVA: 0x1B1E6D8 Offset: 0x1B1E6D8 VA: 0x1B1E6D8
	internal void AddKeyHash(StringBuilder sb) { }
}

// Namespace: System.Xml.Serialization
[DefaultMemberAttribute] // RVA: 0xD9DC18 Offset: 0xD9DC18 VA: 0xD9DC18
