// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 200507-200608

internal sealed class XdrValidator : BaseValidator // TypeDefIndex: 2291
{
	// Fields
	private HWStack validationStack; // 0x80
	private Hashtable attPresence; // 0x88
	private XmlQualifiedName name; // 0x90
	private XmlNamespaceManager nsManager; // 0x98
	private bool isProcessContents; // 0xA0
	private Hashtable IDs; // 0xA8
	private IdRefNode idRefListHead; // 0xB0
	private Parser inlineSchemaParser; // 0xB8

	// Properties
	private bool IsInlineSchemaStarted { get; }
	private bool HasSchema { get; }
	public override bool PreserveWhitespace { get; }

	// Methods

	// RVA: 0x1F0B2D8 Offset: 0x1F0B2D8 VA: 0x1F0B2D8
	internal void .ctor(BaseValidator validator) { }

	// RVA: 0x1F0B4D0 Offset: 0x1F0B4D0 VA: 0x1F0B4D0
	internal void .ctor(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	// RVA: 0x1F0B368 Offset: 0x1F0B368 VA: 0x1F0B368
	private void Init() { }

	// RVA: 0x1F0B678 Offset: 0x1F0B678 VA: 0x1F0B678 Slot: 5
	public override void Validate() { }

	// RVA: 0x1F0B900 Offset: 0x1F0B900 VA: 0x1F0B900
	private void ValidateElement() { }

	// RVA: 0x1F0BC74 Offset: 0x1F0BC74 VA: 0x1F0BC74
	private void ValidateChildElement() { }

	// RVA: 0x1F0B74C Offset: 0x1F0B74C VA: 0x1F0B74C
	private bool get_IsInlineSchemaStarted() { }

	// RVA: 0x1F0B75C Offset: 0x1F0B75C VA: 0x1F0B75C
	private void ProcessInlineSchema() { }

	// RVA: 0x1F0BDD4 Offset: 0x1F0BDD4 VA: 0x1F0BDD4
	private void ProcessElement() { }

	// RVA: 0x1F0BAA8 Offset: 0x1F0BAA8 VA: 0x1F0BAA8
	private void ValidateEndElement() { }

	// RVA: 0x1F0BE88 Offset: 0x1F0BE88 VA: 0x1F0BE88
	private SchemaElementDecl ThoroughGetElementDecl() { }

	// RVA: 0x1F0C194 Offset: 0x1F0C194 VA: 0x1F0C194
	private void ValidateStartElement() { }

	// RVA: 0x1F0C5B8 Offset: 0x1F0C5B8 VA: 0x1F0C5B8
	private void ValidateEndStartElement() { }

	// RVA: 0x1F0D18C Offset: 0x1F0D18C VA: 0x1F0D18C
	private void LoadSchemaFromLocation(string uri) { }

	// RVA: 0x1F0CF54 Offset: 0x1F0CF54 VA: 0x1F0CF54
	private void LoadSchema(string uri) { }

	// RVA: 0x1F0D7BC Offset: 0x1F0D7BC VA: 0x1F0D7BC
	private bool get_HasSchema() { }

	// RVA: 0x1F0D7E0 Offset: 0x1F0D7E0 VA: 0x1F0D7E0 Slot: 4
	public override bool get_PreserveWhitespace() { }

	// RVA: 0x1F0D81C Offset: 0x1F0D81C VA: 0x1F0D81C
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name) { }

	// RVA: 0x1F0DAB4 Offset: 0x1F0DAB4 VA: 0x1F0DAB4 Slot: 6
	public override void CompleteValidation() { }

	// RVA: 0x1F0C920 Offset: 0x1F0C920 VA: 0x1F0C920
	private void CheckValue(string value, SchemaAttDef attdef) { }

	// RVA: 0x1F0DC7C Offset: 0x1F0DC7C VA: 0x1F0DC7C
	public static void CheckDefaultValue(string value, SchemaAttDef attdef, SchemaInfo sinfo, XmlNamespaceManager nsManager, XmlNameTable NameTable, object sender, ValidationEventHandler eventhandler, string baseUri, int lineNo, int linePos) { }

	// RVA: 0x1F0DA1C Offset: 0x1F0DA1C VA: 0x1F0DA1C
	internal void AddID(string name, object node) { }

	// RVA: 0x1F0E0C0 Offset: 0x1F0E0C0 VA: 0x1F0E0C0 Slot: 7
	public override object FindId(string name) { }

	// RVA: 0x1F0B578 Offset: 0x1F0B578 VA: 0x1F0B578
	private void Push(XmlQualifiedName elementName) { }

	// RVA: 0x1F0CEC0 Offset: 0x1F0CEC0 VA: 0x1F0CEC0
	private void Pop() { }

	// RVA: 0x1F0DB74 Offset: 0x1F0DB74 VA: 0x1F0DB74
	private void CheckForwardRefs() { }

	// RVA: 0x1F0D0E8 Offset: 0x1F0D0E8 VA: 0x1F0D0E8
	private XmlQualifiedName QualifiedName(string name, string ns) { }
}

// Namespace: System.Xml.Schema
