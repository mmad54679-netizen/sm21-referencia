// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193692-193775

internal class BaseProcessor // TypeDefIndex: 2128
{
	// Fields
	private XmlNameTable nameTable; // 0x10
	private SchemaNames schemaNames; // 0x18
	private ValidationEventHandler eventHandler; // 0x20
	private XmlSchemaCompilationSettings compilationSettings; // 0x28
	private int errorCount; // 0x30
	private string NsXml; // 0x38

	// Properties
	protected XmlNameTable NameTable { get; }
	protected SchemaNames SchemaNames { get; }
	protected ValidationEventHandler EventHandler { get; }
	protected XmlSchemaCompilationSettings CompilationSettings { get; }
	protected bool HasErrors { get; }

	// Methods

	// RVA: 0x194FF78 Offset: 0x194FF78 VA: 0x194FF78
	public void .ctor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) { }

	// RVA: 0x1950004 Offset: 0x1950004 VA: 0x1950004
	public void .ctor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings) { }

	// RVA: 0x19500A0 Offset: 0x19500A0 VA: 0x19500A0
	protected XmlNameTable get_NameTable() { }

	// RVA: 0x19500A8 Offset: 0x19500A8 VA: 0x19500A8
	protected SchemaNames get_SchemaNames() { }

	// RVA: 0x1950124 Offset: 0x1950124 VA: 0x1950124
	protected ValidationEventHandler get_EventHandler() { }

	// RVA: 0x195012C Offset: 0x195012C VA: 0x195012C
	protected XmlSchemaCompilationSettings get_CompilationSettings() { }

	// RVA: 0x1950134 Offset: 0x1950134 VA: 0x1950134
	protected bool get_HasErrors() { }

	// RVA: 0x1950144 Offset: 0x1950144 VA: 0x1950144
	protected void AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item) { }

	// RVA: 0x19504FC Offset: 0x19504FC VA: 0x19504FC
	private bool IsValidAttributeGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table) { }

	// RVA: 0x195075C Offset: 0x195075C VA: 0x195075C
	private bool IsValidGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table) { }

	// RVA: 0x195062C Offset: 0x195062C VA: 0x195062C
	private bool IsValidTypeRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table) { }

	// RVA: 0x1950908 Offset: 0x1950908 VA: 0x1950908
	protected void SendValidationEvent(string code, XmlSchemaObject source) { }

	// RVA: 0x1950878 Offset: 0x1950878 VA: 0x1950878
	protected void SendValidationEvent(string code, string msg, XmlSchemaObject source) { }

	// RVA: 0x1950A4C Offset: 0x1950A4C VA: 0x1950A4C
	protected void SendValidationEvent(string code, string msg1, string msg2, XmlSchemaObject source) { }

	// RVA: 0x1950B64 Offset: 0x1950B64 VA: 0x1950B64
	protected void SendValidationEvent(string code, string[] args, Exception innerException, XmlSchemaObject source) { }

	// RVA: 0x1950C30 Offset: 0x1950C30 VA: 0x1950C30
	protected void SendValidationEvent(string code, string msg1, string msg2, string sourceUri, int lineNumber, int linePosition) { }

	// RVA: 0x1950D60 Offset: 0x1950D60 VA: 0x1950D60
	protected void SendValidationEvent(string code, XmlSchemaObject source, XmlSeverityType severity) { }

	// RVA: 0x1950DEC Offset: 0x1950DEC VA: 0x1950DEC
	protected void SendValidationEvent(XmlSchemaException e) { }

	// RVA: 0x1950DF4 Offset: 0x1950DF4 VA: 0x1950DF4
	protected void SendValidationEvent(string code, string msg, XmlSchemaObject source, XmlSeverityType severity) { }

	// RVA: 0x1950988 Offset: 0x1950988 VA: 0x1950988
	protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	// RVA: 0x1950E88 Offset: 0x1950E88 VA: 0x1950E88
	protected void SendValidationEventNoThrow(XmlSchemaException e, XmlSeverityType severity) { }
}

// Namespace: System.Xml.Schema
