// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202677-202716

public abstract class XmlSchemaFacet : XmlSchemaAnnotated // TypeDefIndex: 2325
{
	// Fields
	private string value; // 0x50
	private bool isFixed; // 0x58
	private FacetType facetType; // 0x5C

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA0D0C Offset: 0xDA0D0C VA: 0xDA0D0C
	public string Value { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA0D44 Offset: 0xDA0D44 VA: 0xDA0D44
	[DefaultValueAttribute] // RVA: 0xDA0D44 Offset: 0xDA0D44 VA: 0xDA0D44
	public virtual bool IsFixed { get; set; }
	internal FacetType FacetType { get; set; }

	// Methods

	// RVA: 0x1A7A15C Offset: 0x1A7A15C VA: 0x1A7A15C
	public string get_Value() { }

	// RVA: 0x1A7A164 Offset: 0x1A7A164 VA: 0x1A7A164
	public void set_Value(string value) { }

	// RVA: 0x1A7A16C Offset: 0x1A7A16C VA: 0x1A7A16C Slot: 14
	public virtual bool get_IsFixed() { }

	// RVA: 0x1A7A174 Offset: 0x1A7A174 VA: 0x1A7A174 Slot: 15
	public virtual void set_IsFixed(bool value) { }

	// RVA: 0x1A7A22C Offset: 0x1A7A22C VA: 0x1A7A22C
	internal FacetType get_FacetType() { }

	// RVA: 0x1A7A234 Offset: 0x1A7A234 VA: 0x1A7A234
	internal void set_FacetType(FacetType value) { }

	// RVA: 0x1A794F0 Offset: 0x1A794F0 VA: 0x1A794F0
	protected void .ctor() { }
}

// Namespace: System.Xml.Schema
