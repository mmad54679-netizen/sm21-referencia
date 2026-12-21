// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201178-201235

public class XmlSchemaAnyAttribute : XmlSchemaAnnotated // TypeDefIndex: 2300
{
	// Fields
	private string ns; // 0x50
	private XmlSchemaContentProcessing processContents; // 0x58
	private NamespaceList namespaceList; // 0x60

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9F27C Offset: 0xD9F27C VA: 0xD9F27C
	public string Namespace { set; }
	[XmlAttributeAttribute] // RVA: 0xD9F2B4 Offset: 0xD9F2B4 VA: 0xD9F2B4
	[DefaultValueAttribute] // RVA: 0xD9F2B4 Offset: 0xD9F2B4 VA: 0xD9F2B4
	public XmlSchemaContentProcessing ProcessContents { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F350 Offset: 0xD9F350 VA: 0xD9F350
	internal NamespaceList NamespaceList { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F360 Offset: 0xD9F360 VA: 0xD9F360
	internal XmlSchemaContentProcessing ProcessContentsCorrect { get; }

	// Methods

	// RVA: 0x1A74158 Offset: 0x1A74158 VA: 0x1A74158
	public void set_Namespace(string value) { }

	// RVA: 0x1A74160 Offset: 0x1A74160 VA: 0x1A74160
	public XmlSchemaContentProcessing get_ProcessContents() { }

	// RVA: 0x1A74168 Offset: 0x1A74168 VA: 0x1A74168
	public void set_ProcessContents(XmlSchemaContentProcessing value) { }

	// RVA: 0x1A74170 Offset: 0x1A74170 VA: 0x1A74170
	internal NamespaceList get_NamespaceList() { }

	// RVA: 0x1A74178 Offset: 0x1A74178 VA: 0x1A74178
	internal XmlSchemaContentProcessing get_ProcessContentsCorrect() { }

	// RVA: 0x1A7418C Offset: 0x1A7418C VA: 0x1A7418C
	internal void BuildNamespaceList(string targetNamespace) { }

	// RVA: 0x1A74214 Offset: 0x1A74214 VA: 0x1A74214
	internal void BuildNamespaceListV1Compat(string targetNamespace) { }

	// RVA: 0x1A742B0 Offset: 0x1A742B0 VA: 0x1A742B0
	internal bool Allows(XmlQualifiedName qname) { }

	// RVA: 0x1A742DC Offset: 0x1A742DC VA: 0x1A742DC
	internal static bool IsSubset(XmlSchemaAnyAttribute sub, XmlSchemaAnyAttribute super) { }

	// RVA: 0x1A74304 Offset: 0x1A74304 VA: 0x1A74304
	internal static XmlSchemaAnyAttribute Intersection(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat) { }

	// RVA: 0x1A743C4 Offset: 0x1A743C4 VA: 0x1A743C4
	internal static XmlSchemaAnyAttribute Union(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat) { }

	// RVA: 0x1A743BC Offset: 0x1A743BC VA: 0x1A743BC
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
