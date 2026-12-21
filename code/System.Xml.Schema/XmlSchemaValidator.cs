// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 204602-204946

public sealed class XmlSchemaValidator // TypeDefIndex: 2384
{
	// Fields
	private XmlSchemaSet schemaSet; // 0x10
	private XmlSchemaValidationFlags validationFlags; // 0x18
	private int startIDConstraint; // 0x1C
	private bool isRoot; // 0x20
	private bool rootHasSchema; // 0x21
	private bool attrValid; // 0x22
	private bool checkEntity; // 0x23
	private SchemaInfo compiledSchemaInfo; // 0x28
	private IDtdInfo dtdSchemaInfo; // 0x30
	private Hashtable validatedNamespaces; // 0x38
	private HWStack validationStack; // 0x40
	private ValidationState context; // 0x48
	private ValidatorState currentState; // 0x50
	private Hashtable attPresence; // 0x58
	private SchemaAttDef wildID; // 0x60
	private Hashtable IDs; // 0x68
	private IdRefNode idRefListHead; // 0x70
	private XmlQualifiedName contextQName; // 0x78
	private string NsXs; // 0x80
	private string NsXsi; // 0x88
	private string NsXmlNs; // 0x90
	private string NsXml; // 0x98
	private XmlSchemaObject partialValidationType; // 0xA0
	private StringBuilder textValue; // 0xA8
	private ValidationEventHandler eventHandler; // 0xB0
	private object validationEventSender; // 0xB8
	private XmlNameTable nameTable; // 0xC0
	private IXmlLineInfo positionInfo; // 0xC8
	private IXmlLineInfo dummyPositionInfo; // 0xD0
	private XmlResolver xmlResolver; // 0xD8
	private Uri sourceUri; // 0xE0
	private string sourceUriString; // 0xE8
	private IXmlNamespaceResolver nsResolver; // 0xF0
	private XmlSchemaContentProcessing processContents; // 0xF8
	private string xsiTypeString; // 0x100
	private string xsiNilString; // 0x108
	private string xsiSchemaLocationString; // 0x110
	private string xsiNoNamespaceSchemaLocationString; // 0x118
	private static readonly XmlSchemaDatatype dtQName; // 0x0
	private static readonly XmlSchemaDatatype dtCDATA; // 0x8
	private static readonly XmlSchemaDatatype dtStringArray; // 0x10
	private static XmlSchemaParticle[] EmptyParticleArray; // 0x18
	private static XmlSchemaAttribute[] EmptyAttributeArray; // 0x20
	private XmlCharType xmlCharType; // 0x120
	internal static bool[,] ValidStates; // 0x28
	private static string[] MethodNames; // 0x30

	// Properties
	public XmlResolver XmlResolver { set; }
	public IXmlLineInfo LineInfoProvider { set; }
	public Uri SourceUri { set; }
	public object ValidationEventSender { set; }
	internal XmlSchemaSet SchemaSet { get; }
	internal XmlSchemaValidationFlags ValidationFlags { get; }
	internal XmlSchemaContentType CurrentContentType { get; }
	private bool StrictlyAssessed { get; }
	private bool HasSchema { get; }
	private bool HasIdentityConstraints { get; }
	internal bool ProcessIdentityConstraints { get; }
	internal bool ReportValidationWarnings { get; }
	internal bool ProcessSchemaHints { get; }

	// Methods

	// RVA: 0x17BEB54 Offset: 0x17BEB54 VA: 0x17BEB54
	public void .ctor(XmlNameTable nameTable, XmlSchemaSet schemas, IXmlNamespaceResolver namespaceResolver, XmlSchemaValidationFlags validationFlags) { }

	// RVA: 0x17BED20 Offset: 0x17BED20 VA: 0x17BED20
	private void Init() { }

	// RVA: 0x17BF104 Offset: 0x17BF104 VA: 0x17BF104
	private void Reset() { }

	// RVA: 0x17BF2A0 Offset: 0x17BF2A0 VA: 0x17BF2A0
	public void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x17BF2A8 Offset: 0x17BF2A8 VA: 0x17BF2A8
	public void set_LineInfoProvider(IXmlLineInfo value) { }

	// RVA: 0x17BF2C0 Offset: 0x17BF2C0 VA: 0x17BF2C0
	public void set_SourceUri(Uri value) { }

	// RVA: 0x17BF300 Offset: 0x17BF300 VA: 0x17BF300
	public void set_ValidationEventSender(object value) { }

	// RVA: 0x17BF308 Offset: 0x17BF308 VA: 0x17BF308
	public void add_ValidationEventHandler(ValidationEventHandler value) { }

	// RVA: 0x17BF388 Offset: 0x17BF388 VA: 0x17BF388
	public void remove_ValidationEventHandler(ValidationEventHandler value) { }

	// RVA: 0x17BF408 Offset: 0x17BF408 VA: 0x17BF408
	public void AddSchema(XmlSchema schema) { }

	// RVA: 0x17BFB90 Offset: 0x17BFB90 VA: 0x17BFB90
	public void Initialize() { }

	// RVA: 0x17BFD1C Offset: 0x17BFD1C VA: 0x17BFD1C
	public void Initialize(XmlSchemaObject partialValidationType) { }

	// RVA: 0x17BFFBC Offset: 0x17BFFBC VA: 0x17BFFBC
	public void ValidateElement(string localName, string namespaceUri, XmlSchemaInfo schemaInfo, string xsiType, string xsiNil, string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation) { }

	// RVA: 0x17C190C Offset: 0x17C190C VA: 0x17C190C
	public object ValidateAttribute(string localName, string namespaceUri, XmlValueGetter attributeValue, XmlSchemaInfo schemaInfo) { }

	// RVA: 0x17C19C4 Offset: 0x17C19C4 VA: 0x17C19C4
	private object ValidateAttribute(string lName, string ns, XmlValueGetter attributeValueGetter, string attributeStringValue, XmlSchemaInfo schemaInfo) { }

	// RVA: 0x17C3008 Offset: 0x17C3008 VA: 0x17C3008
	public void ValidateEndOfAttributes(XmlSchemaInfo schemaInfo) { }

	// RVA: 0x17C3270 Offset: 0x17C3270 VA: 0x17C3270
	public void ValidateText(XmlValueGetter elementValue) { }

	// RVA: 0x17C3308 Offset: 0x17C3308 VA: 0x17C3308
	private void ValidateText(string elementStringValue, XmlValueGetter elementValueGetter) { }

	// RVA: 0x17C3C74 Offset: 0x17C3C74 VA: 0x17C3C74
	public void ValidateWhitespace(XmlValueGetter elementValue) { }

	// RVA: 0x17C3D0C Offset: 0x17C3D0C VA: 0x17C3D0C
	private void ValidateWhitespace(string elementStringValue, XmlValueGetter elementValueGetter) { }

	// RVA: 0x17C3EDC Offset: 0x17C3EDC VA: 0x17C3EDC
	public object ValidateEndElement(XmlSchemaInfo schemaInfo) { }

	// RVA: 0x17C440C Offset: 0x17C440C VA: 0x17C440C
	public void SkipToEndElement(XmlSchemaInfo schemaInfo) { }

	// RVA: 0x17C476C Offset: 0x17C476C VA: 0x17C476C
	public void EndValidation() { }

	// RVA: 0x17C495C Offset: 0x17C495C VA: 0x17C495C
	internal void GetUnspecifiedDefaultAttributes(ArrayList defaultAttributes, bool createNodeData) { }

	// RVA: 0x17C5270 Offset: 0x17C5270 VA: 0x17C5270
	internal XmlSchemaSet get_SchemaSet() { }

	// RVA: 0x17C5278 Offset: 0x17C5278 VA: 0x17C5278
	internal XmlSchemaValidationFlags get_ValidationFlags() { }

	// RVA: 0x17C5280 Offset: 0x17C5280 VA: 0x17C5280
	internal XmlSchemaContentType get_CurrentContentType() { }

	// RVA: 0x17C52B8 Offset: 0x17C52B8 VA: 0x17C52B8
	internal void SetDtdSchemaInfo(IDtdInfo dtdSchemaInfo) { }

	// RVA: 0x17C52C8 Offset: 0x17C52C8 VA: 0x17C52C8
	private bool get_StrictlyAssessed() { }

	// RVA: 0x17C530C Offset: 0x17C530C VA: 0x17C530C
	private bool get_HasSchema() { }

	// RVA: 0x17C5360 Offset: 0x17C5360 VA: 0x17C5360
	internal string GetConcatenatedValue() { }

	// RVA: 0x17C3EE4 Offset: 0x17C3EE4 VA: 0x17C3EE4
	private object InternalValidateEndElement(XmlSchemaInfo schemaInfo, object typedValue) { }

	// RVA: 0x17C0C2C Offset: 0x17C0C2C VA: 0x17C0C2C
	private void ProcessSchemaLocations(string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation) { }

	// RVA: 0x17C05E8 Offset: 0x17C05E8 VA: 0x17C05E8
	private object ValidateElementContext(XmlQualifiedName elementName, out bool invalidElementInContext) { }

	// RVA: 0x17C6FD4 Offset: 0x17C6FD4 VA: 0x17C6FD4
	private XmlSchemaElement GetSubstitutionGroupHead(XmlQualifiedName member) { }

	// RVA: 0x17C5380 Offset: 0x17C5380 VA: 0x17C5380
	private object ValidateAtomicValue(string stringValue, out XmlSchemaSimpleType memberType) { }

	// RVA: 0x17C5618 Offset: 0x17C5618 VA: 0x17C5618
	private object ValidateAtomicValue(object parsedValue, out XmlSchemaSimpleType memberType) { }

	// RVA: 0x17C7EB4 Offset: 0x17C7EB4 VA: 0x17C7EB4
	private string GetTypeName(SchemaDeclBase decl) { }

	// RVA: 0x17C36F4 Offset: 0x17C36F4 VA: 0x17C36F4
	private void SaveTextValue(object value) { }

	// RVA: 0x17BEFA0 Offset: 0x17BEFA0 VA: 0x17BEFA0
	private void Push(XmlQualifiedName elementName) { }

	// RVA: 0x17C4648 Offset: 0x17C4648 VA: 0x17C4648
	private void Pop() { }

	// RVA: 0x17C0A08 Offset: 0x17C0A08 VA: 0x17C0A08
	private SchemaElementDecl FastGetElementDecl(XmlQualifiedName elementName, object particle) { }

	// RVA: 0x17C0FA0 Offset: 0x17C0FA0 VA: 0x17C0FA0
	private SchemaElementDecl CheckXsiTypeAndNil(SchemaElementDecl elementDecl, string xsiType, string xsiNil, ref bool declFound) { }

	// RVA: 0x17C1568 Offset: 0x17C1568 VA: 0x17C1568
	private void ThrowDeclNotFoundWarningOrError(bool declFound) { }

	// RVA: 0x17C16D0 Offset: 0x17C16D0 VA: 0x17C16D0
	private void CheckElementProperties() { }

	// RVA: 0x17C1788 Offset: 0x17C1788 VA: 0x17C1788
	private void ValidateStartElementIdentityConstraints() { }

	// RVA: 0x17C24B8 Offset: 0x17C24B8 VA: 0x17C24B8
	private SchemaAttDef CheckIsXmlAttribute(XmlQualifiedName attQName) { }

	// RVA: 0x17C8724 Offset: 0x17C8724 VA: 0x17C8724
	private void AddXmlNamespaceSchema() { }

	// RVA: 0x17C5938 Offset: 0x17C5938 VA: 0x17C5938
	internal object CheckMixedValueConstraint(string elementValue) { }

	// RVA: 0x17C6A60 Offset: 0x17C6A60 VA: 0x17C6A60
	private void LoadSchema(string uri, string url) { }

	// RVA: 0x17BF1A0 Offset: 0x17BF1A0 VA: 0x17BF1A0
	internal void RecompileSchemaSet() { }

	// RVA: 0x17C89A4 Offset: 0x17C89A4 VA: 0x17C89A4
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name, bool attrValue) { }

	// RVA: 0x17C293C Offset: 0x17C293C VA: 0x17C293C
	private object CheckAttributeValue(object value, SchemaAttDef attdef) { }

	// RVA: 0x17C7C58 Offset: 0x17C7C58 VA: 0x17C7C58
	private object CheckElementValue(string stringValue) { }

	// RVA: 0x17C2BB4 Offset: 0x17C2BB4 VA: 0x17C2BB4
	private void CheckTokenizedTypes(XmlSchemaDatatype dtype, object typedValue, bool attrValue) { }

	// RVA: 0x17C8C38 Offset: 0x17C8C38 VA: 0x17C8C38
	private object FindId(string name) { }

	// RVA: 0x17C4870 Offset: 0x17C4870 VA: 0x17C4870
	private void CheckForwardRefs() { }

	// RVA: 0x17C2D44 Offset: 0x17C2D44 VA: 0x17C2D44
	private bool get_HasIdentityConstraints() { }

	// RVA: 0x17C7F88 Offset: 0x17C7F88 VA: 0x17C7F88
	internal bool get_ProcessIdentityConstraints() { }

	// RVA: 0x17C8EE8 Offset: 0x17C8EE8 VA: 0x17C8EE8
	internal bool get_ReportValidationWarnings() { }

	// RVA: 0x17BF290 Offset: 0x17BF290 VA: 0x17BF290
	internal bool get_ProcessSchemaHints() { }

	// RVA: 0x17C0324 Offset: 0x17C0324 VA: 0x17C0324
	private void CheckStateTransition(ValidatorState toState, string methodName) { }

	// RVA: 0x17C0598 Offset: 0x17C0598 VA: 0x17C0598
	private void ClearPSVI() { }

	// RVA: 0x17C30E8 Offset: 0x17C30E8 VA: 0x17C30E8
	private void CheckRequiredAttributes(SchemaElementDecl currentElementDecl) { }

	// RVA: 0x17C17F4 Offset: 0x17C17F4 VA: 0x17C17F4
	private XmlSchemaElement GetSchemaElement() { }

	// RVA: 0x17C4EF0 Offset: 0x17C4EF0 VA: 0x17C4EF0
	internal string GetDefaultAttributePrefix(string attributeNS) { }

	// RVA: 0x17C7F94 Offset: 0x17C7F94 VA: 0x17C7F94
	private void AddIdentityConstraints() { }

	// RVA: 0x17C8370 Offset: 0x17C8370 VA: 0x17C8370
	private void ElementIdentityConstraints() { }

	// RVA: 0x17C2D64 Offset: 0x17C2D64 VA: 0x17C2D64
	private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, XmlSchemaDatatype datatype) { }

	// RVA: 0x17C5ED0 Offset: 0x17C5ED0 VA: 0x17C5ED0
	private void EndElementIdentityConstraints(object typedValue, string stringValue, XmlSchemaDatatype datatype) { }

	// RVA: 0x17C749C Offset: 0x17C749C VA: 0x17C749C
	internal static void ElementValidationError(XmlQualifiedName name, ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet) { }

	// RVA: 0x17C5A24 Offset: 0x17C5A24 VA: 0x17C5A24
	internal static void CompleteValidationError(ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet) { }

	// RVA: 0x17C386C Offset: 0x17C386C VA: 0x17C386C
	internal static string PrintExpectedElements(ArrayList expected, bool getParticles) { }

	// RVA: 0x17C93FC Offset: 0x17C93FC VA: 0x17C93FC
	private static string PrintNames(ArrayList expected) { }

	// RVA: 0x17C8FBC Offset: 0x17C8FBC VA: 0x17C8FBC
	private static void PrintNamesWithNS(ArrayList expected, StringBuilder builder) { }

	// RVA: 0x17C9570 Offset: 0x17C9570 VA: 0x17C9570
	private static void EnumerateAny(StringBuilder builder, string namespaces) { }

	// RVA: 0x17C366C Offset: 0x17C366C VA: 0x17C366C
	internal static string QNameString(string localName, string ns) { }

	// RVA: 0x17C7204 Offset: 0x17C7204 VA: 0x17C7204
	internal static string BuildElementName(XmlQualifiedName qname) { }

	// RVA: 0x17C3740 Offset: 0x17C3740 VA: 0x17C3740
	internal static string BuildElementName(string localName, string ns) { }

	// RVA: 0x17C8C54 Offset: 0x17C8C54 VA: 0x17C8C54
	private void ProcessEntity(string name) { }

	// RVA: 0x17C7F20 Offset: 0x17C7F20 VA: 0x17C7F20
	private void SendValidationEvent(string code) { }

	// RVA: 0x17C2588 Offset: 0x17C2588 VA: 0x17C2588
	private void SendValidationEvent(string code, string[] args) { }

	// RVA: 0x17C232C Offset: 0x17C232C VA: 0x17C232C
	private void SendValidationEvent(string code, string arg) { }

	// RVA: 0x17C7278 Offset: 0x17C7278 VA: 0x17C7278
	private void SendValidationEvent(string code, string arg1, string arg2) { }

	// RVA: 0x17C87C4 Offset: 0x17C87C4 VA: 0x17C87C4
	private void SendValidationEvent(string code, string[] args, Exception innerException, XmlSeverityType severity) { }

	// RVA: 0x17BF9EC Offset: 0x17BF9EC VA: 0x17BF9EC
	private void SendValidationEvent(string code, string[] args, Exception innerException) { }

	// RVA: 0x17C8EF4 Offset: 0x17C8EF4 VA: 0x17C8EF4
	private void SendValidationEvent(XmlSchemaValidationException e) { }

	// RVA: 0x17C6F18 Offset: 0x17C6F18 VA: 0x17C6F18
	private void SendValidationEvent(XmlSchemaException e) { }

	// RVA: 0x17BF834 Offset: 0x17BF834 VA: 0x17BF834
	private void SendValidationEvent(string code, string msg, XmlSeverityType severity) { }

	// RVA: 0x17C8DC8 Offset: 0x17C8DC8 VA: 0x17C8DC8
	private void SendValidationEvent(XmlSchemaValidationException e, XmlSeverityType severity) { }

	// RVA: 0x17C8EFC Offset: 0x17C8EFC VA: 0x17C8EFC
	internal static void SendValidationEvent(ValidationEventHandler eventHandler, object sender, XmlSchemaValidationException e, XmlSeverityType severity) { }

	// RVA: 0x17C9774 Offset: 0x17C9774 VA: 0x17C9774
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
