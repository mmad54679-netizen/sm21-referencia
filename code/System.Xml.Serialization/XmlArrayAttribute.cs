// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190918-190956

public class XmlArrayAttribute : Attribute // TypeDefIndex: 2057
{
	// Fields
	private string elementName; // 0x10
	private XmlSchemaForm form; // 0x18
	private bool isNullable; // 0x1C
	private string ns; // 0x20
	private int order; // 0x28

	// Properties
	public string ElementName { get; }
	public XmlSchemaForm Form { get; }
	public bool IsNullable { get; }
	public string Namespace { get; }
	public int Order { get; }

	// Methods

	// RVA: 0x1B1E41C Offset: 0x1B1E41C VA: 0x1B1E41C
	public string get_ElementName() { }

	// RVA: 0x1B1E478 Offset: 0x1B1E478 VA: 0x1B1E478
	public XmlSchemaForm get_Form() { }

	// RVA: 0x1B1E480 Offset: 0x1B1E480 VA: 0x1B1E480
	public bool get_IsNullable() { }

	// RVA: 0x1B1E488 Offset: 0x1B1E488 VA: 0x1B1E488
	public string get_Namespace() { }

	// RVA: 0x1B1E490 Offset: 0x1B1E490 VA: 0x1B1E490
	public int get_Order() { }

	// RVA: 0x1B1E498 Offset: 0x1B1E498 VA: 0x1B1E498
	internal void AddKeyHash(StringBuilder sb) { }
}

// Namespace: System.Xml.Serialization
[AttributeUsageAttribute] // RVA: 0xD9DBE0 Offset: 0xD9DBE0 VA: 0xD9DBE0
