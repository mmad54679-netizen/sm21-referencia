// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 207261-207403

internal sealed class XsdValidator : BaseValidator // TypeDefIndex: 2417
{
	// Fields
	private int startIDConstraint; // 0x7C
	private HWStack validationStack; // 0x80
	private Hashtable attPresence; // 0x88
	private XmlNamespaceManager nsManager; // 0x90
	private bool bManageNamespaces; // 0x98
	private Hashtable IDs; // 0xA0
	private IdRefNode idRefListHead; // 0xA8
	private Parser inlineSchemaParser; // 0xB0
	private XmlSchemaContentProcessing processContents; // 0xB8
	private static readonly XmlSchemaDatatype dtCDATA; // 0x0
	private static readonly XmlSchemaDatatype dtQName; // 0x8
	private static readonly XmlSchemaDatatype dtStringArray; // 0x10
	private string NsXmlNs; // 0xC0
	private string NsXs; // 0xC8
	private string NsXsi; // 0xD0
	private string XsiType; // 0xD8
	private string XsiNil; // 0xE0
	private string XsiSchemaLocation; // 0xE8
	private string XsiNoNamespaceSchemaLocation; // 0xF0
	private string XsdSchema; // 0xF8

	// Properties
	private bool IsInlineSchemaStarted { get; }
	private bool HasSchema { get; }
	public override bool PreserveWhitespace { get; }
	private bool HasIdentityConstraints { get; }

	// Methods

	// RVA: 0x1B0E13C Offset: 0x1B0E13C VA: 0x1B0E13C
	internal void .ctor(BaseValidator validator) { }

	// RVA: 0x1B0E408 Offset: 0x1B0E408 VA: 0x1B0E408
	internal void .ctor(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	// RVA: 0x1B0E16C Offset: 0x1B0E16C VA: 0x1B0E16C
	private void Init() { }

	// RVA: 0x1B0E55C Offset: 0x1B0E55C VA: 0x1B0E55C Slot: 5
	public override void Validate() { }

	// RVA: 0x1B0EC50 Offset: 0x1B0EC50 VA: 0x1B0EC50 Slot: 6
	public override void CompleteValidation() { }

	// RVA: 0x1B0E630 Offset: 0x1B0E630 VA: 0x1B0E630
	private bool get_IsInlineSchemaStarted() { }

	// RVA: 0x1B0E640 Offset: 0x1B0E640 VA: 0x1B0E640
	private void ProcessInlineSchema() { }

	// RVA: 0x1B0E8E4 Offset: 0x1B0E8E4 VA: 0x1B0E8E4
	private void ValidateElement() { }

	// RVA: 0x1B0ED5C Offset: 0x1B0ED5C VA: 0x1B0ED5C
	private object ValidateChildElement() { }

	// RVA: 0x1B0EF98 Offset: 0x1B0EF98 VA: 0x1B0EF98
	private void ProcessElement(object particle) { }

	// RVA: 0x1B0F2B8 Offset: 0x1B0F2B8 VA: 0x1B0F2B8
	private void ProcessXsiAttributes(out XmlQualifiedName xsiType, out string xsiNil) { }

	// RVA: 0x1B0EA54 Offset: 0x1B0EA54 VA: 0x1B0EA54
	private void ValidateEndElement() { }

	// RVA: 0x1B0F1D8 Offset: 0x1B0F1D8 VA: 0x1B0F1D8
	private SchemaElementDecl FastGetElementDecl(object particle) { }

	// RVA: 0x1B0FA08 Offset: 0x1B0FA08 VA: 0x1B0FA08
	private SchemaElementDecl ThoroughGetElementDecl(SchemaElementDecl elementDecl, XmlQualifiedName xsiType, string xsiNil) { }

	// RVA: 0x1B0FE3C Offset: 0x1B0FE3C VA: 0x1B0FE3C
	private void ValidateStartElement() { }

	// RVA: 0x1B104F0 Offset: 0x1B104F0 VA: 0x1B104F0
	private void ValidateEndStartElement() { }

	// RVA: 0x1B11F30 Offset: 0x1B11F30 VA: 0x1B11F30
	private void LoadSchemaFromLocation(string uri, string url) { }

	// RVA: 0x1B108D0 Offset: 0x1B108D0 VA: 0x1B108D0
	private void LoadSchema(string uri, string url) { }

	// RVA: 0x1B0FDBC Offset: 0x1B0FDBC VA: 0x1B0FDBC
	private bool get_HasSchema() { }

	// RVA: 0x1B124C4 Offset: 0x1B124C4 VA: 0x1B124C4 Slot: 4
	public override bool get_PreserveWhitespace() { }

	// RVA: 0x1B12500 Offset: 0x1B12500 VA: 0x1B12500
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name) { }

	// RVA: 0x1B10A90 Offset: 0x1B10A90 VA: 0x1B10A90
	private void CheckValue(string value, SchemaAttDef attdef) { }

	// RVA: 0x1B12700 Offset: 0x1B12700 VA: 0x1B12700
	internal void AddID(string name, object node) { }

	// RVA: 0x1B12798 Offset: 0x1B12798 VA: 0x1B12798 Slot: 7
	public override object FindId(string name) { }

	// RVA: 0x1B0EF44 Offset: 0x1B0EF44 VA: 0x1B0EF44
	public bool IsXSDRoot(string localName, string ns) { }

	// RVA: 0x1B0E438 Offset: 0x1B0E438 VA: 0x1B0E438
	private void Push(XmlQualifiedName elementName) { }

	// RVA: 0x1B11B2C Offset: 0x1B11B2C VA: 0x1B11B2C
	private void Pop() { }

	// RVA: 0x1B0EC54 Offset: 0x1B0EC54 VA: 0x1B0EC54
	private void CheckForwardRefs() { }

	// RVA: 0x1B0FDE0 Offset: 0x1B0FDE0 VA: 0x1B0FDE0
	private void ValidateStartElementIdentityConstraints() { }

	// RVA: 0x1B10EE4 Offset: 0x1B10EE4 VA: 0x1B10EE4
	private bool get_HasIdentityConstraints() { }

	// RVA: 0x1B127B4 Offset: 0x1B127B4 VA: 0x1B127B4
	private void AddIdentityConstraints() { }

	// RVA: 0x1B12B9C Offset: 0x1B12B9C VA: 0x1B12B9C
	private void ElementIdentityConstraints() { }

	// RVA: 0x1B11C74 Offset: 0x1B11C74 VA: 0x1B11C74
	private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, SchemaAttDef attdef) { }

	// RVA: 0x1B11BE8 Offset: 0x1B11BE8 VA: 0x1B11BE8
	private object UnWrapUnion(object typedValue) { }

	// RVA: 0x1B10EF4 Offset: 0x1B10EF4 VA: 0x1B10EF4
	private void EndElementIdentityConstraints() { }

	// RVA: 0x1B12EF0 Offset: 0x1B12EF0 VA: 0x1B12EF0
	private static void .cctor() { }
}

// Namespace: System.Xml.XmlConfiguration
[EditorBrowsableAttribute] // RVA: 0xD9E088 Offset: 0xD9E088 VA: 0xD9E088
