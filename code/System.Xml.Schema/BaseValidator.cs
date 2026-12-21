// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193776-193905

internal class BaseValidator // TypeDefIndex: 2129
{
	// Fields
	private XmlSchemaCollection schemaCollection; // 0x10
	private IValidationEventHandling eventHandling; // 0x18
	private XmlNameTable nameTable; // 0x20
	private SchemaNames schemaNames; // 0x28
	private PositionInfo positionInfo; // 0x30
	private XmlResolver xmlResolver; // 0x38
	private Uri baseUri; // 0x40
	protected SchemaInfo schemaInfo; // 0x48
	protected XmlValidatingReaderImpl reader; // 0x50
	protected XmlQualifiedName elementName; // 0x58
	protected ValidationState context; // 0x60
	protected StringBuilder textValue; // 0x68
	protected string textString; // 0x70
	protected bool hasSibling; // 0x78
	protected bool checkDatatype; // 0x79

	// Properties
	public XmlValidatingReaderImpl Reader { get; }
	public XmlSchemaCollection SchemaCollection { get; }
	public XmlNameTable NameTable { get; }
	public SchemaNames SchemaNames { get; }
	public PositionInfo PositionInfo { get; }
	public XmlResolver XmlResolver { get; set; }
	public Uri BaseUri { get; set; }
	public ValidationEventHandler EventHandler { get; }
	public SchemaInfo SchemaInfo { get; }
	public IDtdInfo DtdInfo { set; }
	public virtual bool PreserveWhitespace { get; }

	// Methods

	// RVA: 0x1950F34 Offset: 0x1950F34 VA: 0x1950F34
	public void .ctor(BaseValidator other) { }

	// RVA: 0x194F5B0 Offset: 0x194F5B0 VA: 0x194F5B0
	public void .ctor(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	// RVA: 0x1950FAC Offset: 0x1950FAC VA: 0x1950FAC
	public XmlValidatingReaderImpl get_Reader() { }

	// RVA: 0x1950FB4 Offset: 0x1950FB4 VA: 0x1950FB4
	public XmlSchemaCollection get_SchemaCollection() { }

	// RVA: 0x1950FBC Offset: 0x1950FBC VA: 0x1950FBC
	public XmlNameTable get_NameTable() { }

	// RVA: 0x194FA98 Offset: 0x194FA98 VA: 0x194FA98
	public SchemaNames get_SchemaNames() { }

	// RVA: 0x1950FC4 Offset: 0x1950FC4 VA: 0x1950FC4
	public PositionInfo get_PositionInfo() { }

	// RVA: 0x1950FCC Offset: 0x1950FCC VA: 0x1950FCC
	public XmlResolver get_XmlResolver() { }

	// RVA: 0x1950FD4 Offset: 0x1950FD4 VA: 0x1950FD4
	public void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1950FDC Offset: 0x1950FDC VA: 0x1950FDC
	public Uri get_BaseUri() { }

	// RVA: 0x1950FE4 Offset: 0x1950FE4 VA: 0x1950FE4
	public void set_BaseUri(Uri value) { }

	// RVA: 0x1950FEC Offset: 0x1950FEC VA: 0x1950FEC
	public ValidationEventHandler get_EventHandler() { }

	// RVA: 0x19510C0 Offset: 0x19510C0 VA: 0x19510C0
	public SchemaInfo get_SchemaInfo() { }

	// RVA: 0x19510C8 Offset: 0x19510C8 VA: 0x19510C8
	public void set_DtdInfo(IDtdInfo value) { }

	// RVA: 0x19511A4 Offset: 0x19511A4 VA: 0x19511A4 Slot: 4
	public virtual bool get_PreserveWhitespace() { }

	// RVA: 0x19511AC Offset: 0x19511AC VA: 0x19511AC Slot: 5
	public virtual void Validate() { }

	// RVA: 0x19511B0 Offset: 0x19511B0 VA: 0x19511B0 Slot: 6
	public virtual void CompleteValidation() { }

	// RVA: 0x19511B4 Offset: 0x19511B4 VA: 0x19511B4 Slot: 7
	public virtual object FindId(string name) { }

	// RVA: 0x19511BC Offset: 0x19511BC VA: 0x19511BC
	public void ValidateText() { }

	// RVA: 0x19516C8 Offset: 0x19516C8 VA: 0x19516C8
	public void ValidateWhitespace() { }

	// RVA: 0x1951650 Offset: 0x1951650 VA: 0x1951650
	private void SaveTextValue(string value) { }

	// RVA: 0x19517F0 Offset: 0x19517F0 VA: 0x19517F0
	protected void SendValidationEvent(string code) { }

	// RVA: 0x1951558 Offset: 0x1951558 VA: 0x1951558
	protected void SendValidationEvent(string code, string[] args) { }

	// RVA: 0x1951460 Offset: 0x1951460 VA: 0x1951460
	protected void SendValidationEvent(string code, string arg) { }

	// RVA: 0x1951858 Offset: 0x1951858 VA: 0x1951858
	protected void SendValidationEvent(XmlSchemaException e) { }

	// RVA: 0x1951950 Offset: 0x1951950 VA: 0x1951950
	protected void SendValidationEvent(string code, string msg, XmlSeverityType severity) { }

	// RVA: 0x1951A4C Offset: 0x1951A4C VA: 0x1951A4C
	protected void SendValidationEvent(string code, string[] args, XmlSeverityType severity) { }

	// RVA: 0x1951860 Offset: 0x1951860 VA: 0x1951860
	protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	// RVA: 0x1951B48 Offset: 0x1951B48 VA: 0x1951B48
	protected static void ProcessEntity(SchemaInfo sinfo, string name, object sender, ValidationEventHandler eventhandler, string baseUri, int lineNumber, int linePosition) { }

	// RVA: 0x1951CE4 Offset: 0x1951CE4 VA: 0x1951CE4
	protected static void ProcessEntity(SchemaInfo sinfo, string name, IValidationEventHandling eventHandling, string baseUriStr, int lineNumber, int linePosition) { }

	// RVA: 0x1951EA8 Offset: 0x1951EA8 VA: 0x1951EA8
	public static BaseValidator CreateInstance(ValidationType valType, XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling, bool processIdentityConstraints) { }
}

// Namespace: System.Xml.Schema
[DefaultMemberAttribute] // RVA: 0xD9DE3C Offset: 0xD9DE3C VA: 0xD9DE3C
