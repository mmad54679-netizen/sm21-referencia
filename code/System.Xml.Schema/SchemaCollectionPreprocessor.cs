// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 198589-198712

internal sealed class SchemaCollectionPreprocessor : BaseProcessor // TypeDefIndex: 2262
{
	// Fields
	private XmlSchema schema; // 0x40
	private string targetNamespace; // 0x48
	private bool buildinIncluded; // 0x50
	private XmlSchemaForm elementFormDefault; // 0x54
	private XmlSchemaForm attributeFormDefault; // 0x58
	private XmlSchemaDerivationMethod blockDefault; // 0x5C
	private XmlSchemaDerivationMethod finalDefault; // 0x60
	private Hashtable schemaLocations; // 0x68
	private Hashtable referenceNamespaces; // 0x70
	private string Xmlns; // 0x78
	private XmlResolver xmlResolver; // 0x80

	// Properties
	internal XmlResolver XmlResolver { set; }

	// Methods

	// RVA: 0x1902A58 Offset: 0x1902A58 VA: 0x1902A58
	public void .ctor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) { }

	// RVA: 0x1902A60 Offset: 0x1902A60 VA: 0x1902A60
	public bool Execute(XmlSchema schema, string targetNamespace, bool loadExternals, XmlSchemaCollection xsc) { }

	// RVA: 0x1902C6C Offset: 0x1902C6C VA: 0x1902C6C
	private void Cleanup(XmlSchema schema) { }

	// RVA: 0x1905BFC Offset: 0x1905BFC VA: 0x1905BFC
	internal void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1902E84 Offset: 0x1902E84 VA: 0x1902E84
	private void LoadExternals(XmlSchema schema, XmlSchemaCollection xsc) { }

	// RVA: 0x1905E1C Offset: 0x1905E1C VA: 0x1905E1C
	private void BuildRefNamespaces(XmlSchema schema) { }

	// RVA: 0x1903AE4 Offset: 0x1903AE4 VA: 0x1903AE4
	private void Preprocess(XmlSchema schema, string targetNamespace, SchemaCollectionPreprocessor.Compositor compositor) { }

	// RVA: 0x1906118 Offset: 0x1906118 VA: 0x1906118
	private void PreprocessRedefine(XmlSchemaRedefine redefine) { }

	// RVA: 0x1908B7C Offset: 0x1908B7C VA: 0x1908B7C
	private int CountGroupSelfReference(XmlSchemaObjectCollection items, XmlQualifiedName name) { }

	// RVA: 0x1908590 Offset: 0x1908590 VA: 0x1908590
	private void CheckRefinedGroup(XmlSchemaGroup group) { }

	// RVA: 0x190863C Offset: 0x190863C VA: 0x190863C
	private void CheckRefinedAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x1908A78 Offset: 0x1908A78 VA: 0x1908A78
	private void CheckRefinedSimpleType(XmlSchemaSimpleType stype) { }

	// RVA: 0x190879C Offset: 0x190879C VA: 0x190879C
	private void CheckRefinedComplexType(XmlSchemaComplexType ctype) { }

	// RVA: 0x1907078 Offset: 0x1907078 VA: 0x1907078
	private void PreprocessAttribute(XmlSchemaAttribute attribute) { }

	// RVA: 0x19092FC Offset: 0x19092FC VA: 0x19092FC
	private void PreprocessLocalAttribute(XmlSchemaAttribute attribute) { }

	// RVA: 0x1909104 Offset: 0x1909104 VA: 0x1909104
	private void PreprocessAttributeContent(XmlSchemaAttribute attribute) { }

	// RVA: 0x19071B8 Offset: 0x19071B8 VA: 0x19071B8
	private void PreprocessAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x1907F80 Offset: 0x1907F80 VA: 0x1907F80
	private void PreprocessElement(XmlSchemaElement element) { }

	// RVA: 0x1909C00 Offset: 0x1909C00 VA: 0x1909C00
	private void PreprocessLocalElement(XmlSchemaElement element) { }

	// RVA: 0x1909904 Offset: 0x1909904 VA: 0x1909904
	private void PreprocessElementContent(XmlSchemaElement element) { }

	// RVA: 0x1909F1C Offset: 0x1909F1C VA: 0x1909F1C
	private void PreprocessIdentityConstraint(XmlSchemaIdentityConstraint constraint) { }

	// RVA: 0x1907A98 Offset: 0x1907A98 VA: 0x1907A98
	private void PreprocessSimpleType(XmlSchemaSimpleType simpleType, bool local) { }

	// RVA: 0x19072A4 Offset: 0x19072A4 VA: 0x19072A4
	private void PreprocessComplexType(XmlSchemaComplexType complexType, bool local) { }

	// RVA: 0x1908188 Offset: 0x1908188 VA: 0x1908188
	private void PreprocessGroup(XmlSchemaGroup group) { }

	// RVA: 0x1908314 Offset: 0x1908314 VA: 0x1908314
	private void PreprocessNotation(XmlSchemaNotation notation) { }

	// RVA: 0x190A204 Offset: 0x190A204 VA: 0x190A204
	private void PreprocessParticle(XmlSchemaParticle particle) { }

	// RVA: 0x1909614 Offset: 0x1909614 VA: 0x1909614
	private void PreprocessAttributes(XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaObject parent) { }

	// RVA: 0x1903890 Offset: 0x1903890 VA: 0x1903890
	private void ValidateIdAttribute(XmlSchemaObject xso) { }

	// RVA: 0x1908E78 Offset: 0x1908E78 VA: 0x1908E78
	private void ValidateNameAttribute(XmlSchemaObject xso) { }

	// RVA: 0x1909484 Offset: 0x1909484 VA: 0x1909484
	private void ValidateQNameAttribute(XmlSchemaObject xso, string attributeName, XmlQualifiedName value) { }

	// RVA: 0x1906010 Offset: 0x1906010 VA: 0x1906010
	private void SetParent(XmlSchemaObject child, XmlSchemaObject parent) { }

	// RVA: 0x1906028 Offset: 0x1906028 VA: 0x1906028
	private void PreprocessAnnotation(XmlSchemaObject schemaObject) { }

	// RVA: 0x1905C04 Offset: 0x1905C04 VA: 0x1905C04
	private Uri ResolveSchemaLocationUri(XmlSchema enclosingSchema, string location) { }

	// RVA: 0x1905CF8 Offset: 0x1905CF8 VA: 0x1905CF8
	private Stream GetSchemaEntity(Uri ruri) { }
}

// Namespace: 
