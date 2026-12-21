// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 200733-200998

public class XmlSchema : XmlSchemaObject // TypeDefIndex: 2295
{
	// Fields
	private XmlSchemaForm attributeFormDefault; // 0x34
	private XmlSchemaForm elementFormDefault; // 0x38
	private XmlSchemaDerivationMethod blockDefault; // 0x3C
	private XmlSchemaDerivationMethod finalDefault; // 0x40
	private string targetNs; // 0x48
	private string version; // 0x50
	private XmlSchemaObjectCollection includes; // 0x58
	private XmlSchemaObjectCollection items; // 0x60
	private string id; // 0x68
	private XmlAttribute[] moreAttributes; // 0x70
	private bool isCompiled; // 0x78
	private bool isCompiledBySet; // 0x79
	private bool isPreprocessed; // 0x7A
	private bool isRedefined; // 0x7B
	private int errorCount; // 0x7C
	private XmlSchemaObjectTable attributes; // 0x80
	private XmlSchemaObjectTable attributeGroups; // 0x88
	private XmlSchemaObjectTable elements; // 0x90
	private XmlSchemaObjectTable types; // 0x98
	private XmlSchemaObjectTable groups; // 0xA0
	private XmlSchemaObjectTable notations; // 0xA8
	private XmlSchemaObjectTable identityConstraints; // 0xB0
	private static int globalIdCounter; // 0x0
	private ArrayList importedSchemas; // 0xB8
	private ArrayList importedNamespaces; // 0xC0
	private int schemaId; // 0xC8
	private Uri baseUri; // 0xD0
	private bool isChameleon; // 0xD8
	private Hashtable ids; // 0xE0
	private XmlDocument document; // 0xE8

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9E740 Offset: 0xD9E740 VA: 0xD9E740
	[DefaultValueAttribute] // RVA: 0xD9E740 Offset: 0xD9E740 VA: 0xD9E740
	public XmlSchemaForm AttributeFormDefault { get; set; }
	[DefaultValueAttribute] // RVA: 0xD9E7DC Offset: 0xD9E7DC VA: 0xD9E7DC
	[XmlAttributeAttribute] // RVA: 0xD9E7DC Offset: 0xD9E7DC VA: 0xD9E7DC
	public XmlSchemaDerivationMethod BlockDefault { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9E87C Offset: 0xD9E87C VA: 0xD9E87C
	[DefaultValueAttribute] // RVA: 0xD9E87C Offset: 0xD9E87C VA: 0xD9E87C
	public XmlSchemaDerivationMethod FinalDefault { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9E91C Offset: 0xD9E91C VA: 0xD9E91C
	[DefaultValueAttribute] // RVA: 0xD9E91C Offset: 0xD9E91C VA: 0xD9E91C
	public XmlSchemaForm ElementFormDefault { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9E9B8 Offset: 0xD9E9B8 VA: 0xD9E9B8
	public string TargetNamespace { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9EA04 Offset: 0xD9EA04 VA: 0xD9EA04
	public string Version { get; set; }
	[XmlElementAttribute] // RVA: 0xD9EA50 Offset: 0xD9EA50 VA: 0xD9EA50
	[XmlElementAttribute] // RVA: 0xD9EA50 Offset: 0xD9EA50 VA: 0xD9EA50
	[XmlElementAttribute] // RVA: 0xD9EA50 Offset: 0xD9EA50 VA: 0xD9EA50
	public XmlSchemaObjectCollection Includes { get; }
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	[XmlElementAttribute] // RVA: 0xD9EB54 Offset: 0xD9EB54 VA: 0xD9EB54
	public XmlSchemaObjectCollection Items { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9ED98 Offset: 0xD9ED98 VA: 0xD9ED98
	internal bool IsCompiledBySet { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9EDA8 Offset: 0xD9EDA8 VA: 0xD9EDA8
	internal bool IsPreprocessed { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9EDB8 Offset: 0xD9EDB8 VA: 0xD9EDB8
	internal bool IsRedefined { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9EDC8 Offset: 0xD9EDC8 VA: 0xD9EDC8
	public XmlSchemaObjectTable Attributes { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EDD8 Offset: 0xD9EDD8 VA: 0xD9EDD8
	public XmlSchemaObjectTable AttributeGroups { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EDE8 Offset: 0xD9EDE8 VA: 0xD9EDE8
	public XmlSchemaObjectTable SchemaTypes { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EDF8 Offset: 0xD9EDF8 VA: 0xD9EDF8
	public XmlSchemaObjectTable Elements { get; }
	[XmlAttributeAttribute] // RVA: 0xD9EE08 Offset: 0xD9EE08 VA: 0xD9EE08
	public string Id { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9EE54 Offset: 0xD9EE54 VA: 0xD9EE54
	public XmlSchemaObjectTable Groups { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EE64 Offset: 0xD9EE64 VA: 0xD9EE64
	public XmlSchemaObjectTable Notations { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EE74 Offset: 0xD9EE74 VA: 0xD9EE74
	internal XmlSchemaObjectTable IdentityConstraints { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EE84 Offset: 0xD9EE84 VA: 0xD9EE84
	internal Uri BaseUri { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9EE94 Offset: 0xD9EE94 VA: 0xD9EE94
	internal int SchemaId { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EEA4 Offset: 0xD9EEA4 VA: 0xD9EEA4
	internal bool IsChameleon { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9EEB4 Offset: 0xD9EEB4 VA: 0xD9EEB4
	internal Hashtable Ids { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EEC4 Offset: 0xD9EEC4 VA: 0xD9EEC4
	internal XmlDocument Document { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9EED4 Offset: 0xD9EED4 VA: 0xD9EED4
	internal int ErrorCount { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9EEE4 Offset: 0xD9EEE4 VA: 0xD9EEE4
	internal override string IdAttribute { get; set; }
	internal ArrayList ImportedSchemas { get; }
	internal ArrayList ImportedNamespaces { get; }

	// Methods

	// RVA: 0x1F25ECC Offset: 0x1F25ECC VA: 0x1F25ECC
	public void .ctor() { }

	// RVA: 0x1F2601C Offset: 0x1F2601C VA: 0x1F2601C
	public static XmlSchema Read(XmlReader reader, ValidationEventHandler validationEventHandler) { }

	// RVA: 0x1F261C0 Offset: 0x1F261C0 VA: 0x1F261C0
	internal bool CompileSchema(XmlSchemaCollection xsc, XmlResolver resolver, SchemaInfo schemaInfo, string ns, ValidationEventHandler validationEventHandler, XmlNameTable nameTable, bool CompileContentModel) { }

	// RVA: 0x1F26360 Offset: 0x1F26360 VA: 0x1F26360
	internal void CompileSchemaInSet(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings) { }

	// RVA: 0x1F26418 Offset: 0x1F26418 VA: 0x1F26418
	public XmlSchemaForm get_AttributeFormDefault() { }

	// RVA: 0x1F26420 Offset: 0x1F26420 VA: 0x1F26420
	public void set_AttributeFormDefault(XmlSchemaForm value) { }

	// RVA: 0x1F26428 Offset: 0x1F26428 VA: 0x1F26428
	public XmlSchemaDerivationMethod get_BlockDefault() { }

	// RVA: 0x1F26430 Offset: 0x1F26430 VA: 0x1F26430
	public void set_BlockDefault(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1F26438 Offset: 0x1F26438 VA: 0x1F26438
	public XmlSchemaDerivationMethod get_FinalDefault() { }

	// RVA: 0x1F26440 Offset: 0x1F26440 VA: 0x1F26440
	public void set_FinalDefault(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1F26448 Offset: 0x1F26448 VA: 0x1F26448
	public XmlSchemaForm get_ElementFormDefault() { }

	// RVA: 0x1F26450 Offset: 0x1F26450 VA: 0x1F26450
	public void set_ElementFormDefault(XmlSchemaForm value) { }

	// RVA: 0x1F26458 Offset: 0x1F26458 VA: 0x1F26458
	public string get_TargetNamespace() { }

	// RVA: 0x1F26460 Offset: 0x1F26460 VA: 0x1F26460
	public void set_TargetNamespace(string value) { }

	// RVA: 0x1F26468 Offset: 0x1F26468 VA: 0x1F26468
	public string get_Version() { }

	// RVA: 0x1F26470 Offset: 0x1F26470 VA: 0x1F26470
	public void set_Version(string value) { }

	// RVA: 0x1F26478 Offset: 0x1F26478 VA: 0x1F26478
	public XmlSchemaObjectCollection get_Includes() { }

	// RVA: 0x1F26480 Offset: 0x1F26480 VA: 0x1F26480
	public XmlSchemaObjectCollection get_Items() { }

	// RVA: 0x1F26488 Offset: 0x1F26488 VA: 0x1F26488
	internal bool get_IsCompiledBySet() { }

	// RVA: 0x1F26490 Offset: 0x1F26490 VA: 0x1F26490
	internal void set_IsCompiledBySet(bool value) { }

	// RVA: 0x1F2649C Offset: 0x1F2649C VA: 0x1F2649C
	internal bool get_IsPreprocessed() { }

	// RVA: 0x1F264A4 Offset: 0x1F264A4 VA: 0x1F264A4
	internal void set_IsPreprocessed(bool value) { }

	// RVA: 0x1F264B0 Offset: 0x1F264B0 VA: 0x1F264B0
	internal bool get_IsRedefined() { }

	// RVA: 0x1F264B8 Offset: 0x1F264B8 VA: 0x1F264B8
	internal void set_IsRedefined(bool value) { }

	// RVA: 0x1F264C4 Offset: 0x1F264C4 VA: 0x1F264C4
	public XmlSchemaObjectTable get_Attributes() { }

	// RVA: 0x1F26530 Offset: 0x1F26530 VA: 0x1F26530
	public XmlSchemaObjectTable get_AttributeGroups() { }

	// RVA: 0x1F2659C Offset: 0x1F2659C VA: 0x1F2659C
	public XmlSchemaObjectTable get_SchemaTypes() { }

	// RVA: 0x1F26608 Offset: 0x1F26608 VA: 0x1F26608
	public XmlSchemaObjectTable get_Elements() { }

	// RVA: 0x1F26674 Offset: 0x1F26674 VA: 0x1F26674
	public string get_Id() { }

	// RVA: 0x1F2667C Offset: 0x1F2667C VA: 0x1F2667C
	public void set_Id(string value) { }

	// RVA: 0x1F26684 Offset: 0x1F26684 VA: 0x1F26684
	public XmlSchemaObjectTable get_Groups() { }

	// RVA: 0x1F2668C Offset: 0x1F2668C VA: 0x1F2668C
	public XmlSchemaObjectTable get_Notations() { }

	// RVA: 0x1F26694 Offset: 0x1F26694 VA: 0x1F26694
	internal XmlSchemaObjectTable get_IdentityConstraints() { }

	// RVA: 0x1F2669C Offset: 0x1F2669C VA: 0x1F2669C
	internal Uri get_BaseUri() { }

	// RVA: 0x1F266A4 Offset: 0x1F266A4 VA: 0x1F266A4
	internal void set_BaseUri(Uri value) { }

	// RVA: 0x1F266AC Offset: 0x1F266AC VA: 0x1F266AC
	internal int get_SchemaId() { }

	// RVA: 0x1F2672C Offset: 0x1F2672C VA: 0x1F2672C
	internal bool get_IsChameleon() { }

	// RVA: 0x1F26734 Offset: 0x1F26734 VA: 0x1F26734
	internal void set_IsChameleon(bool value) { }

	// RVA: 0x1F26740 Offset: 0x1F26740 VA: 0x1F26740
	internal Hashtable get_Ids() { }

	// RVA: 0x1F26748 Offset: 0x1F26748 VA: 0x1F26748
	internal XmlDocument get_Document() { }

	// RVA: 0x1F267B4 Offset: 0x1F267B4 VA: 0x1F267B4
	internal int get_ErrorCount() { }

	// RVA: 0x1F267BC Offset: 0x1F267BC VA: 0x1F267BC
	internal void set_ErrorCount(int value) { }

	// RVA: 0x1F267C4 Offset: 0x1F267C4 VA: 0x1F267C4
	internal XmlSchema Clone() { }

	// RVA: 0x1F2688C Offset: 0x1F2688C VA: 0x1F2688C
	internal XmlSchema DeepClone() { }

	// RVA: 0x1F26B9C Offset: 0x1F26B9C VA: 0x1F26B9C Slot: 7
	internal override string get_IdAttribute() { }

	// RVA: 0x1F26BA4 Offset: 0x1F26BA4 VA: 0x1F26BA4 Slot: 8
	internal override void set_IdAttribute(string value) { }

	// RVA: 0x1F26BAC Offset: 0x1F26BAC VA: 0x1F26BAC
	internal void SetIsCompiled(bool isCompiled) { }

	// RVA: 0x1F26BB8 Offset: 0x1F26BB8 VA: 0x1F26BB8 Slot: 9
	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

	// RVA: 0x1F26BC0 Offset: 0x1F26BC0 VA: 0x1F26BC0 Slot: 10
	internal override void AddAnnotation(XmlSchemaAnnotation annotation) { }

	// RVA: 0x1F26BDC Offset: 0x1F26BDC VA: 0x1F26BDC
	internal ArrayList get_ImportedSchemas() { }

	// RVA: 0x1F26C48 Offset: 0x1F26C48 VA: 0x1F26C48
	internal ArrayList get_ImportedNamespaces() { }

	// RVA: 0x1F26CB4 Offset: 0x1F26CB4 VA: 0x1F26CB4
	internal void GetExternalSchemasList(IList extList, XmlSchema schema) { }

	// RVA: 0x1F26E88 Offset: 0x1F26E88 VA: 0x1F26E88
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
