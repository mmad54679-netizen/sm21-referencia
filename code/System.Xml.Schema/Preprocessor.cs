// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 198023-198200

internal sealed class Preprocessor : BaseProcessor // TypeDefIndex: 2257
{
	// Fields
	private string Xmlns; // 0x40
	private string NsXsi; // 0x48
	private string targetNamespace; // 0x50
	private XmlSchema rootSchema; // 0x58
	private XmlSchema currentSchema; // 0x60
	private XmlSchemaForm elementFormDefault; // 0x68
	private XmlSchemaForm attributeFormDefault; // 0x6C
	private XmlSchemaDerivationMethod blockDefault; // 0x70
	private XmlSchemaDerivationMethod finalDefault; // 0x74
	private Hashtable schemaLocations; // 0x78
	private Hashtable chameleonSchemas; // 0x80
	private Hashtable referenceNamespaces; // 0x88
	private Hashtable processedExternals; // 0x90
	private SortedList lockList; // 0x98
	private XmlReaderSettings readerSettings; // 0xA0
	private XmlSchema rootSchemaForRedefine; // 0xA8
	private ArrayList redefinedList; // 0xB0
	private static XmlSchema builtInSchemaForXmlNS; // 0x0
	private XmlResolver xmlResolver; // 0xB8

	// Properties
	internal XmlResolver XmlResolver { set; }
	internal XmlReaderSettings ReaderSettings { set; }
	internal Hashtable SchemaLocations { set; }
	internal Hashtable ChameleonSchemas { set; }
	internal XmlSchema RootSchema { get; }

	// Methods

	// RVA: 0x160395C Offset: 0x160395C VA: 0x160395C
	public void .ctor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings) { }

	// RVA: 0x1603A30 Offset: 0x1603A30 VA: 0x1603A30
	public bool Execute(XmlSchema schema, string targetNamespace, bool loadExternals) { }

	// RVA: 0x1606E10 Offset: 0x1606E10 VA: 0x1606E10
	private void Cleanup(XmlSchema schema) { }

	// RVA: 0x1606EF0 Offset: 0x1606EF0 VA: 0x1606EF0
	private void CleanupRedefine(XmlSchemaExternal include) { }

	// RVA: 0x1606F98 Offset: 0x1606F98 VA: 0x1606F98
	internal void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1606FA0 Offset: 0x1606FA0 VA: 0x1606FA0
	internal void set_ReaderSettings(XmlReaderSettings value) { }

	// RVA: 0x1606FA8 Offset: 0x1606FA8 VA: 0x1606FA8
	internal void set_SchemaLocations(Hashtable value) { }

	// RVA: 0x1606FB0 Offset: 0x1606FB0 VA: 0x1606FB0
	internal void set_ChameleonSchemas(Hashtable value) { }

	// RVA: 0x1606FB8 Offset: 0x1606FB8 VA: 0x1606FB8
	internal XmlSchema get_RootSchema() { }

	// RVA: 0x1604CDC Offset: 0x1604CDC VA: 0x1604CDC
	private void BuildSchemaList(XmlSchema schema) { }

	// RVA: 0x160408C Offset: 0x160408C VA: 0x160408C
	private void LoadExternals(XmlSchema schema) { }

	// RVA: 0x1606948 Offset: 0x1606948 VA: 0x1606948
	internal static XmlSchema GetBuildInSchema() { }

	// RVA: 0x160702C Offset: 0x160702C VA: 0x160702C
	private void BuildRefNamespaces(XmlSchema schema) { }

	// RVA: 0x160723C Offset: 0x160723C VA: 0x160723C
	private void ParseUri(string uri, string code, XmlSchemaObject sourceSchemaObject) { }

	// RVA: 0x1604E58 Offset: 0x1604E58 VA: 0x1604E58
	private void Preprocess(XmlSchema schema, string targetNamespace, ArrayList imports) { }

	// RVA: 0x16078BC Offset: 0x16078BC VA: 0x16078BC
	private void CopyIncludedComponents(XmlSchema includedSchema, XmlSchema schema) { }

	// RVA: 0x1605F00 Offset: 0x1605F00 VA: 0x1605F00
	private void PreprocessRedefine(RedefineEntry redefineEntry) { }

	// RVA: 0x160A030 Offset: 0x160A030 VA: 0x160A030
	private void GetIncludedSet(XmlSchema schema, ArrayList includesList) { }

	// RVA: 0x1609F94 Offset: 0x1609F94 VA: 0x1609F94
	internal static XmlSchema GetParentSchema(XmlSchemaObject currentSchemaObject) { }

	// RVA: 0x16077AC Offset: 0x16077AC VA: 0x16077AC
	private void SetSchemaDefaults(XmlSchema schema) { }

	// RVA: 0x160A74C Offset: 0x160A74C VA: 0x160A74C
	private int CountGroupSelfReference(XmlSchemaObjectCollection items, XmlQualifiedName name, XmlSchemaGroup redefined) { }

	// RVA: 0x160A16C Offset: 0x160A16C VA: 0x160A16C
	private void CheckRefinedGroup(XmlSchemaGroup group) { }

	// RVA: 0x160A21C Offset: 0x160A21C VA: 0x160A21C
	private void CheckRefinedAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x160A648 Offset: 0x160A648 VA: 0x160A648
	private void CheckRefinedSimpleType(XmlSchemaSimpleType stype) { }

	// RVA: 0x160A36C Offset: 0x160A36C VA: 0x160A36C
	private void CheckRefinedComplexType(XmlSchemaComplexType ctype) { }

	// RVA: 0x1608A3C Offset: 0x1608A3C VA: 0x1608A3C
	private void PreprocessAttribute(XmlSchemaAttribute attribute) { }

	// RVA: 0x160AEE4 Offset: 0x160AEE4 VA: 0x160AEE4
	private void PreprocessLocalAttribute(XmlSchemaAttribute attribute) { }

	// RVA: 0x160ACF0 Offset: 0x160ACF0 VA: 0x160ACF0
	private void PreprocessAttributeContent(XmlSchemaAttribute attribute) { }

	// RVA: 0x1608B7C Offset: 0x1608B7C VA: 0x1608B7C
	private void PreprocessAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x1609938 Offset: 0x1609938 VA: 0x1609938
	private void PreprocessElement(XmlSchemaElement element) { }

	// RVA: 0x160B920 Offset: 0x160B920 VA: 0x160B920
	private void PreprocessLocalElement(XmlSchemaElement element) { }

	// RVA: 0x160B648 Offset: 0x160B648 VA: 0x160B648
	private void PreprocessElementContent(XmlSchemaElement element) { }

	// RVA: 0x160BC40 Offset: 0x160BC40 VA: 0x160BC40
	private void PreprocessIdentityConstraint(XmlSchemaIdentityConstraint constraint) { }

	// RVA: 0x160946C Offset: 0x160946C VA: 0x160946C
	private void PreprocessSimpleType(XmlSchemaSimpleType simpleType, bool local) { }

	// RVA: 0x1608C6C Offset: 0x1608C6C VA: 0x1608C6C
	private void PreprocessComplexType(XmlSchemaComplexType complexType, bool local) { }

	// RVA: 0x1609B40 Offset: 0x1609B40 VA: 0x1609B40
	private void PreprocessGroup(XmlSchemaGroup group) { }

	// RVA: 0x1609CD0 Offset: 0x1609CD0 VA: 0x1609CD0
	private void PreprocessNotation(XmlSchemaNotation notation) { }

	// RVA: 0x160BF2C Offset: 0x160BF2C VA: 0x160BF2C
	private void PreprocessParticle(XmlSchemaParticle particle) { }

	// RVA: 0x160B2D8 Offset: 0x160B2D8 VA: 0x160B2D8
	private void PreprocessAttributes(XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaObject parent) { }

	// RVA: 0x160746C Offset: 0x160746C VA: 0x160746C
	private void ValidateIdAttribute(XmlSchemaObject xso) { }

	// RVA: 0x160AA64 Offset: 0x160AA64 VA: 0x160AA64
	private void ValidateNameAttribute(XmlSchemaObject xso) { }

	// RVA: 0x160B070 Offset: 0x160B070 VA: 0x160B070
	private void ValidateQNameAttribute(XmlSchemaObject xso, string attributeName, XmlQualifiedName value) { }

	// RVA: 0x1606FC0 Offset: 0x1606FC0 VA: 0x1606FC0
	private Uri ResolveSchemaLocationUri(XmlSchema enclosingSchema, string location) { }

	// RVA: 0x1607004 Offset: 0x1607004 VA: 0x1607004
	private object GetSchemaEntity(Uri ruri) { }

	// RVA: 0x1603F58 Offset: 0x1603F58 VA: 0x1603F58
	private XmlSchema GetChameleonSchema(string targetNamespace, XmlSchema schema) { }

	// RVA: 0x16073B8 Offset: 0x16073B8 VA: 0x16073B8
	private void SetParent(XmlSchemaObject child, XmlSchemaObject parent) { }

	// RVA: 0x16073D0 Offset: 0x16073D0 VA: 0x16073D0
	private void PreprocessAnnotation(XmlSchemaObject schemaObject) { }

	// RVA: 0x1609F20 Offset: 0x1609F20 VA: 0x1609F20
	private void PreprocessAnnotation(XmlSchemaAnnotation annotation) { }
}

// Namespace: System.Xml.Schema
