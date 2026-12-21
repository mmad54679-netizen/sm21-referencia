// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191479-191575

public class XmlReflectionImporter // TypeDefIndex: 2076
{
	// Fields
	private string initialDefaultNamespace; // 0x10
	private XmlAttributeOverrides attributeOverrides; // 0x18
	private ArrayList includedTypes; // 0x20
	private ReflectionHelper helper; // 0x28
	private int arrayChoiceCount; // 0x30
	private ArrayList relatedMaps; // 0x38
	private bool allowPrivateTypes; // 0x40
	private static readonly string errSimple; // 0x0
	private static readonly string errSimple2; // 0x8

	// Methods

	// RVA: 0x21A14CC Offset: 0x21A14CC VA: 0x21A14CC
	public void .ctor(XmlAttributeOverrides attributeOverrides, string defaultNamespace) { }

	// RVA: 0x21A15BC Offset: 0x21A15BC VA: 0x21A15BC
	public XmlTypeMapping ImportTypeMapping(Type type) { }

	// RVA: 0x21A1794 Offset: 0x21A1794 VA: 0x21A1794
	public XmlTypeMapping ImportTypeMapping(Type type, string defaultNamespace) { }

	// RVA: 0x21A15C8 Offset: 0x21A15C8 VA: 0x21A15C8
	public XmlTypeMapping ImportTypeMapping(Type type, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x21A17A0 Offset: 0x21A17A0 VA: 0x21A17A0
	private XmlTypeMapping ImportTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x21A3F50 Offset: 0x21A3F50 VA: 0x21A3F50
	private XmlTypeMapping CreateTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultXmlType, string defaultNamespace) { }

	// RVA: 0x21A4B40 Offset: 0x21A4B40 VA: 0x21A4B40
	private XmlTypeMapping ImportClassMapping(Type type, XmlRootAttribute root, string defaultNamespace, bool isBaseType = False) { }

	// RVA: 0x21A1BCC Offset: 0x21A1BCC VA: 0x21A1BCC
	private XmlTypeMapping ImportClassMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, bool isBaseType = False) { }

	// RVA: 0x21A61FC Offset: 0x21A61FC VA: 0x21A61FC
	private void RegisterDerivedMap(XmlTypeMapping map, XmlTypeMapping derivedMap) { }

	// RVA: 0x21A4BE0 Offset: 0x21A4BE0 VA: 0x21A4BE0
	private string GetTypeNamespace(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x21A645C Offset: 0x21A645C VA: 0x21A645C
	private XmlTypeMapping ImportListMapping(Type type, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel) { }

	// RVA: 0x21A2A0C Offset: 0x21A2A0C VA: 0x21A2A0C
	private XmlTypeMapping ImportListMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel) { }

	// RVA: 0x21A35E0 Offset: 0x21A35E0 VA: 0x21A35E0
	private XmlTypeMapping ImportXmlNodeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x21A37C8 Offset: 0x21A37C8 VA: 0x21A37C8
	private XmlTypeMapping ImportPrimitiveMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x21A3880 Offset: 0x21A3880 VA: 0x21A3880
	private XmlTypeMapping ImportEnumMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x21A3E2C Offset: 0x21A3E2C VA: 0x21A3E2C
	private XmlTypeMapping ImportXmlSerializableMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x21A6328 Offset: 0x21A6328 VA: 0x21A6328
	private void ImportIncludedTypes(Type type, string defaultNamespace) { }

	// RVA: 0x21A4CF8 Offset: 0x21A4CF8 VA: 0x21A4CF8
	private List<XmlReflectionMember> GetReflectionMembers(Type type) { }

	// RVA: 0x21A5984 Offset: 0x21A5984 VA: 0x21A5984
	private XmlTypeMapMember CreateMapMember(Type declaringType, XmlReflectionMember rmember, string defaultNamespace) { }

	// RVA: 0x21A6B90 Offset: 0x21A6B90 VA: 0x21A6B90
	private XmlTypeMapElementInfoList ImportElementInfo(Type cls, string defaultName, string defaultNamespace, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts) { }

	// RVA: 0x21A654C Offset: 0x21A654C VA: 0x21A654C
	private XmlTypeMapElementInfoList ImportAnyElementInfo(string defaultNamespace, XmlReflectionMember rmember, XmlTypeMapMemberElement member, XmlAttributes atts) { }

	// RVA: 0x21A7D50 Offset: 0x21A7D50 VA: 0x21A7D50
	private void ImportTextElementInfo(XmlTypeMapElementInfoList list, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts, string defaultNamespace) { }

	// RVA: 0x21A438C Offset: 0x21A438C VA: 0x21A438C
	private bool CanBeNull(TypeData type) { }

	// RVA: 0x21A8098 Offset: 0x21A8098 VA: 0x21A8098
	public void IncludeType(Type type) { }

	// RVA: 0x21A7B88 Offset: 0x21A7B88 VA: 0x21A7B88
	private object GetDefaultValue(TypeData typeData, object defaultValue) { }

	// RVA: 0x21A8504 Offset: 0x21A8504 VA: 0x21A8504
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD9DDCC Offset: 0xD9DDCC VA: 0xD9DDCC
[Serializable]
