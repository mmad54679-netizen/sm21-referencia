// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201025-201078

public class XmlSchemaAnnotated : XmlSchemaObject // TypeDefIndex: 2297
{
	// Fields
	private string id; // 0x38
	private XmlSchemaAnnotation annotation; // 0x40
	private XmlAttribute[] moreAttributes; // 0x48

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9EF70 Offset: 0xD9EF70 VA: 0xD9EF70
	public string Id { get; set; }
	[XmlElementAttribute] // RVA: 0xD9EFBC Offset: 0xD9EFBC VA: 0xD9EFBC
	public XmlSchemaAnnotation Annotation { get; set; }
	[XmlAnyAttributeAttribute] // RVA: 0xD9F038 Offset: 0xD9F038 VA: 0xD9F038
	public XmlAttribute[] UnhandledAttributes { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F048 Offset: 0xD9F048 VA: 0xD9F048
	internal override string IdAttribute { get; set; }

	// Methods

	// RVA: 0x1A7396C Offset: 0x1A7396C VA: 0x1A7396C
	public string get_Id() { }

	// RVA: 0x1A73974 Offset: 0x1A73974 VA: 0x1A73974
	public void set_Id(string value) { }

	// RVA: 0x1A7397C Offset: 0x1A7397C VA: 0x1A7397C
	public XmlSchemaAnnotation get_Annotation() { }

	// RVA: 0x1A73984 Offset: 0x1A73984 VA: 0x1A73984
	public void set_Annotation(XmlSchemaAnnotation value) { }

	// RVA: 0x1A7398C Offset: 0x1A7398C VA: 0x1A7398C
	public XmlAttribute[] get_UnhandledAttributes() { }

	// RVA: 0x1A73994 Offset: 0x1A73994 VA: 0x1A73994
	public void set_UnhandledAttributes(XmlAttribute[] value) { }

	// RVA: 0x1A7399C Offset: 0x1A7399C VA: 0x1A7399C Slot: 7
	internal override string get_IdAttribute() { }

	// RVA: 0x1A739A4 Offset: 0x1A739A4 VA: 0x1A739A4 Slot: 8
	internal override void set_IdAttribute(string value) { }

	// RVA: 0x1A739AC Offset: 0x1A739AC VA: 0x1A739AC Slot: 9
	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

	// RVA: 0x1A739B4 Offset: 0x1A739B4 VA: 0x1A739B4 Slot: 10
	internal override void AddAnnotation(XmlSchemaAnnotation annotation) { }

	// RVA: 0x1A739BC Offset: 0x1A739BC VA: 0x1A739BC
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
