// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197148-197240

internal sealed class DtdValidator : BaseValidator // TypeDefIndex: 2232
{
	// Fields
	private static DtdValidator.NamespaceManager namespaceManager; // 0x0
	private HWStack validationStack; // 0x80
	private Hashtable attPresence; // 0x88
	private XmlQualifiedName name; // 0x90
	private Hashtable IDs; // 0x98
	private IdRefNode idRefListHead; // 0xA0
	private bool processIdentityConstraints; // 0xA8

	// Properties
	public override bool PreserveWhitespace { get; }

	// Methods

	// RVA: 0x206B6F0 Offset: 0x206B6F0 VA: 0x206B6F0
	internal void .ctor(XmlValidatingReaderImpl reader, IValidationEventHandling eventHandling, bool processIdentityConstraints) { }

	// RVA: 0x206B7A0 Offset: 0x206B7A0 VA: 0x206B7A0
	private void Init() { }

	// RVA: 0x206B9A0 Offset: 0x206B9A0 VA: 0x206B9A0 Slot: 5
	public override void Validate() { }

	// RVA: 0x206BCA8 Offset: 0x206BCA8 VA: 0x206BCA8
	private bool MeetsStandAloneConstraint() { }

	// RVA: 0x206BD50 Offset: 0x206BD50 VA: 0x206BD50
	private void ValidatePIComment() { }

	// RVA: 0x206BB90 Offset: 0x206BB90 VA: 0x206BB90
	private void ValidateElement() { }

	// RVA: 0x206C114 Offset: 0x206C114 VA: 0x206C114
	private void ValidateChildElement() { }

	// RVA: 0x206C394 Offset: 0x206C394 VA: 0x206C394
	private void ValidateStartElement() { }

	// RVA: 0x206CD28 Offset: 0x206CD28 VA: 0x206CD28
	private void ValidateEndStartElement() { }

	// RVA: 0x206C274 Offset: 0x206C274 VA: 0x206C274
	private void ProcessElement() { }

	// RVA: 0x206CF00 Offset: 0x206CF00 VA: 0x206CF00 Slot: 6
	public override void CompleteValidation() { }

	// RVA: 0x206BF64 Offset: 0x206BF64 VA: 0x206BF64
	private void ValidateEndElement() { }

	// RVA: 0x206D100 Offset: 0x206D100 VA: 0x206D100 Slot: 4
	public override bool get_PreserveWhitespace() { }

	// RVA: 0x206D14C Offset: 0x206D14C VA: 0x206D14C
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name) { }

	// RVA: 0x206C7E4 Offset: 0x206C7E4 VA: 0x206C7E4
	private void CheckValue(string value, SchemaAttDef attdef) { }

	// RVA: 0x206D35C Offset: 0x206D35C VA: 0x206D35C
	internal void AddID(string name, object node) { }

	// RVA: 0x206D3F4 Offset: 0x206D3F4 VA: 0x206D3F4 Slot: 7
	public override object FindId(string name) { }

	// RVA: 0x206BE10 Offset: 0x206BE10 VA: 0x206BE10
	private bool GenEntity(XmlQualifiedName qname) { }

	// RVA: 0x206D410 Offset: 0x206D410 VA: 0x206D410
	private SchemaEntity GetEntity(XmlQualifiedName qname, bool fParameterEntity) { }

	// RVA: 0x206CFF8 Offset: 0x206CFF8 VA: 0x206CFF8
	private void CheckForwardRefs() { }

	// RVA: 0x206B8A0 Offset: 0x206B8A0 VA: 0x206B8A0
	private void Push(XmlQualifiedName elementName) { }

	// RVA: 0x206CF58 Offset: 0x206CF58 VA: 0x206CF58
	private bool Pop() { }

	// RVA: 0x206D4B4 Offset: 0x206D4B4 VA: 0x206D4B4
	public static void SetDefaultTypedValue(SchemaAttDef attdef, IDtdParserAdapter readerAdapter) { }

	// RVA: 0x206D868 Offset: 0x206D868 VA: 0x206D868
	public static void CheckDefaultValue(SchemaAttDef attdef, SchemaInfo sinfo, IValidationEventHandling eventHandling, string baseUriStr) { }

	// RVA: 0x206DC70 Offset: 0x206DC70 VA: 0x206DC70
	private static void .cctor() { }
}

// Namespace: 
