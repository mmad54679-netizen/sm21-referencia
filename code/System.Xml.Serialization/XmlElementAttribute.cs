// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191242-191296

public class XmlElementAttribute : Attribute // TypeDefIndex: 2065
{
	// Fields
	private string dataType; // 0x10
	private string elementName; // 0x18
	private XmlSchemaForm form; // 0x20
	private string ns; // 0x28
	private bool isNullable; // 0x30
	private Type type; // 0x38
	private int order; // 0x40

	// Properties
	public string DataType { get; }
	public string ElementName { get; }
	public XmlSchemaForm Form { get; }
	public string Namespace { get; }
	public bool IsNullable { get; }
	public int Order { get; }
	public Type Type { get; }

	// Methods

	// RVA: 0x1B22404 Offset: 0x1B22404 VA: 0x1B22404
	public void .ctor(string elementName) { }

	// RVA: 0x1B22438 Offset: 0x1B22438 VA: 0x1B22438
	public void .ctor(string elementName, Type type) { }

	// RVA: 0x1B2247C Offset: 0x1B2247C VA: 0x1B2247C
	public string get_DataType() { }

	// RVA: 0x1B224D8 Offset: 0x1B224D8 VA: 0x1B224D8
	public string get_ElementName() { }

	// RVA: 0x1B22534 Offset: 0x1B22534 VA: 0x1B22534
	public XmlSchemaForm get_Form() { }

	// RVA: 0x1B2253C Offset: 0x1B2253C VA: 0x1B2253C
	public string get_Namespace() { }

	// RVA: 0x1B22544 Offset: 0x1B22544 VA: 0x1B22544
	public bool get_IsNullable() { }

	// RVA: 0x1B2254C Offset: 0x1B2254C VA: 0x1B2254C
	public int get_Order() { }

	// RVA: 0x1B22554 Offset: 0x1B22554 VA: 0x1B22554
	public Type get_Type() { }

	// RVA: 0x1B2255C Offset: 0x1B2255C VA: 0x1B2255C
	internal void AddKeyHash(StringBuilder sb) { }
}

// Namespace: System.Xml.Serialization
[DefaultMemberAttribute] // RVA: 0xD9DCE8 Offset: 0xD9DCE8 VA: 0xD9DCE8
