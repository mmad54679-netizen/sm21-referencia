// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191033-191073

public class XmlAttributeAttribute : Attribute // TypeDefIndex: 2060
{
	// Fields
	private string attributeName; // 0x10
	private string dataType; // 0x18
	private Type type; // 0x20
	private XmlSchemaForm form; // 0x28
	private string ns; // 0x30

	// Properties
	public string AttributeName { get; }
	public string DataType { get; set; }
	public XmlSchemaForm Form { get; }
	public string Namespace { get; }

	// Methods

	// RVA: 0x1B1EB2C Offset: 0x1B1EB2C VA: 0x1B1EB2C
	public void .ctor(string attributeName) { }

	// RVA: 0x1B1EB58 Offset: 0x1B1EB58 VA: 0x1B1EB58
	public string get_AttributeName() { }

	// RVA: 0x1B1EBB4 Offset: 0x1B1EBB4 VA: 0x1B1EBB4
	public string get_DataType() { }

	// RVA: 0x1B1EC10 Offset: 0x1B1EC10 VA: 0x1B1EC10
	public void set_DataType(string value) { }

	// RVA: 0x1B1EC18 Offset: 0x1B1EC18 VA: 0x1B1EC18
	public XmlSchemaForm get_Form() { }

	// RVA: 0x1B1EC20 Offset: 0x1B1EC20 VA: 0x1B1EC20
	public string get_Namespace() { }

	// RVA: 0x1B1EC28 Offset: 0x1B1EC28 VA: 0x1B1EC28
	internal void AddKeyHash(StringBuilder sb) { }
}

// Namespace: System.Xml.Serialization
[DefaultMemberAttribute] // RVA: 0xD9DC64 Offset: 0xD9DC64 VA: 0xD9DC64
