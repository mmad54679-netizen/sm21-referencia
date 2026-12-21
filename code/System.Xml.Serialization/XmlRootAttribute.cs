// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191637-191688

public class XmlRootAttribute : Attribute // TypeDefIndex: 2079
{
	// Fields
	private string dataType; // 0x10
	private string elementName; // 0x18
	private bool isNullable; // 0x20
	private string ns; // 0x28

	// Properties
	public string DataType { get; set; }
	public string ElementName { get; set; }
	public bool IsNullable { get; set; }
	public string Namespace { get; set; }

	// Methods

	// RVA: 0x21A8664 Offset: 0x21A8664 VA: 0x21A8664
	public void .ctor() { }

	// RVA: 0x21A8674 Offset: 0x21A8674 VA: 0x21A8674
	public void .ctor(string elementName) { }

	// RVA: 0x21A86A8 Offset: 0x21A86A8 VA: 0x21A86A8
	public string get_DataType() { }

	// RVA: 0x21A8704 Offset: 0x21A8704 VA: 0x21A8704
	public void set_DataType(string value) { }

	// RVA: 0x21A43DC Offset: 0x21A43DC VA: 0x21A43DC
	public string get_ElementName() { }

	// RVA: 0x21A870C Offset: 0x21A870C VA: 0x21A870C
	public void set_ElementName(string value) { }

	// RVA: 0x21A8714 Offset: 0x21A8714 VA: 0x21A8714
	public bool get_IsNullable() { }

	// RVA: 0x21A871C Offset: 0x21A871C VA: 0x21A871C
	public void set_IsNullable(bool value) { }

	// RVA: 0x21A8728 Offset: 0x21A8728 VA: 0x21A8728
	public string get_Namespace() { }

	// RVA: 0x21A8730 Offset: 0x21A8730 VA: 0x21A8730
	public void set_Namespace(string value) { }

	// RVA: 0x21A8738 Offset: 0x21A8738 VA: 0x21A8738
	internal void AddKeyHash(StringBuilder sb) { }
}

// Namespace: System.Xml.Serialization
[AttributeUsageAttribute] // RVA: 0xD9DDF0 Offset: 0xD9DDF0 VA: 0xD9DDF0
