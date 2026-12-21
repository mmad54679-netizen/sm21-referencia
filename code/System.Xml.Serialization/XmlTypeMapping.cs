// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 193141-193230

public class XmlTypeMapping : XmlMapping // TypeDefIndex: 2115
{
	// Fields
	private string xmlType; // 0x48
	private string xmlTypeNamespace; // 0x50
	private TypeData type; // 0x58
	private XmlTypeMapping baseMap; // 0x60
	private bool multiReferenceType; // 0x68
	private bool includeInSchema; // 0x69
	private bool isNullable; // 0x6A
	private bool isAny; // 0x6B
	private ArrayList _derivedTypes; // 0x70

	// Properties
	public string TypeFullName { get; }
	internal TypeData TypeData { get; }
	internal string XmlType { get; set; }
	internal string XmlTypeNamespace { get; set; }
	internal bool HasXmlTypeNamespace { get; }
	internal ArrayList DerivedTypes { get; }
	internal bool MultiReferenceType { get; }
	internal XmlTypeMapping BaseMap { get; set; }
	internal bool IncludeInSchema { set; }
	internal bool IsNullable { get; set; }
	internal bool IsAny { get; set; }

	// Methods

	// RVA: 0x1AADB2C Offset: 0x1AADB2C VA: 0x1AADB2C
	internal void .ctor(string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace) { }

	// RVA: 0x1AADBDC Offset: 0x1AADBDC VA: 0x1AADBDC
	public string get_TypeFullName() { }

	// RVA: 0x1AADBF8 Offset: 0x1AADBF8 VA: 0x1AADBF8
	internal TypeData get_TypeData() { }

	// RVA: 0x1AADC00 Offset: 0x1AADC00 VA: 0x1AADC00
	internal string get_XmlType() { }

	// RVA: 0x1AADC08 Offset: 0x1AADC08 VA: 0x1AADC08
	internal void set_XmlType(string value) { }

	// RVA: 0x1AABA00 Offset: 0x1AABA00 VA: 0x1AABA00
	internal string get_XmlTypeNamespace() { }

	// RVA: 0x1AADC10 Offset: 0x1AADC10 VA: 0x1AADC10
	internal void set_XmlTypeNamespace(string value) { }

	// RVA: 0x1AADC18 Offset: 0x1AADC18 VA: 0x1AADC18
	internal bool get_HasXmlTypeNamespace() { }

	// RVA: 0x1AADC28 Offset: 0x1AADC28 VA: 0x1AADC28
	internal ArrayList get_DerivedTypes() { }

	// RVA: 0x1AADC30 Offset: 0x1AADC30 VA: 0x1AADC30
	internal bool get_MultiReferenceType() { }

	// RVA: 0x1AADC38 Offset: 0x1AADC38 VA: 0x1AADC38
	internal XmlTypeMapping get_BaseMap() { }

	// RVA: 0x1AADC40 Offset: 0x1AADC40 VA: 0x1AADC40
	internal void set_BaseMap(XmlTypeMapping value) { }

	// RVA: 0x1AADC48 Offset: 0x1AADC48 VA: 0x1AADC48
	internal void set_IncludeInSchema(bool value) { }

	// RVA: 0x1AADC54 Offset: 0x1AADC54 VA: 0x1AADC54
	internal bool get_IsNullable() { }

	// RVA: 0x1AADC5C Offset: 0x1AADC5C VA: 0x1AADC5C
	internal void set_IsNullable(bool value) { }

	// RVA: 0x1AADC68 Offset: 0x1AADC68 VA: 0x1AADC68
	internal bool get_IsAny() { }

	// RVA: 0x1AADC70 Offset: 0x1AADC70 VA: 0x1AADC70
	internal void set_IsAny(bool value) { }

	// RVA: 0x1AADC7C Offset: 0x1AADC7C VA: 0x1AADC7C
	internal XmlTypeMapping GetRealTypeMap(Type objectType) { }

	// RVA: 0x1AADE00 Offset: 0x1AADE00 VA: 0x1AADE00
	internal XmlTypeMapping GetRealElementMap(string name, string ens) { }

	// RVA: 0x1AAE1A0 Offset: 0x1AAE1A0 VA: 0x1AAE1A0
	internal void UpdateRoot(XmlQualifiedName qname) { }
}

// Namespace: System.Xml.Serialization
