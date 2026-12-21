// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 203305-203406

public abstract class XmlSchemaObject // TypeDefIndex: 2352
{
	// Fields
	private int lineNum; // 0x10
	private int linePos; // 0x14
	private string sourceUri; // 0x18
	private XmlSerializerNamespaces namespaces; // 0x20
	private XmlSchemaObject parent; // 0x28
	private bool isProcessing; // 0x30

	// Properties
	[XmlIgnoreAttribute] // RVA: 0xDA1294 Offset: 0xDA1294 VA: 0xDA1294
	public int LineNumber { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA12A4 Offset: 0xDA12A4 VA: 0xDA12A4
	public int LinePosition { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA12B4 Offset: 0xDA12B4 VA: 0xDA12B4
	public string SourceUri { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA12C4 Offset: 0xDA12C4 VA: 0xDA12C4
	public XmlSchemaObject Parent { get; set; }
	[XmlNamespaceDeclarationsAttribute] // RVA: 0xDA12D4 Offset: 0xDA12D4 VA: 0xDA12D4
	public XmlSerializerNamespaces Namespaces { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA12E4 Offset: 0xDA12E4 VA: 0xDA12E4
	internal virtual string IdAttribute { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA12F4 Offset: 0xDA12F4 VA: 0xDA12F4
	internal virtual string NameAttribute { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA1304 Offset: 0xDA1304 VA: 0xDA1304
	internal bool IsProcessing { get; set; }

	// Methods

	// RVA: 0x1A854E8 Offset: 0x1A854E8 VA: 0x1A854E8
	public int get_LineNumber() { }

	// RVA: 0x1A854F0 Offset: 0x1A854F0 VA: 0x1A854F0
	public void set_LineNumber(int value) { }

	// RVA: 0x1A854F8 Offset: 0x1A854F8 VA: 0x1A854F8
	public int get_LinePosition() { }

	// RVA: 0x1A85500 Offset: 0x1A85500 VA: 0x1A85500
	public void set_LinePosition(int value) { }

	// RVA: 0x1A85508 Offset: 0x1A85508 VA: 0x1A85508
	public string get_SourceUri() { }

	// RVA: 0x1A85510 Offset: 0x1A85510 VA: 0x1A85510
	public void set_SourceUri(string value) { }

	// RVA: 0x1A85518 Offset: 0x1A85518 VA: 0x1A85518
	public XmlSchemaObject get_Parent() { }

	// RVA: 0x1A85520 Offset: 0x1A85520 VA: 0x1A85520
	public void set_Parent(XmlSchemaObject value) { }

	// RVA: 0x1A7D370 Offset: 0x1A7D370 VA: 0x1A7D370
	public XmlSerializerNamespaces get_Namespaces() { }

	// RVA: 0x1A85528 Offset: 0x1A85528 VA: 0x1A85528
	public void set_Namespaces(XmlSerializerNamespaces value) { }

	// RVA: 0x1A85530 Offset: 0x1A85530 VA: 0x1A85530 Slot: 4
	internal virtual void OnAdd(XmlSchemaObjectCollection container, object item) { }

	// RVA: 0x1A85534 Offset: 0x1A85534 VA: 0x1A85534 Slot: 5
	internal virtual void OnRemove(XmlSchemaObjectCollection container, object item) { }

	// RVA: 0x1A85538 Offset: 0x1A85538 VA: 0x1A85538 Slot: 6
	internal virtual void OnClear(XmlSchemaObjectCollection container) { }

	// RVA: 0x1A8553C Offset: 0x1A8553C VA: 0x1A8553C Slot: 7
	internal virtual string get_IdAttribute() { }

	// RVA: 0x1A85544 Offset: 0x1A85544 VA: 0x1A85544 Slot: 8
	internal virtual void set_IdAttribute(string value) { }

	// RVA: 0x1A85548 Offset: 0x1A85548 VA: 0x1A85548 Slot: 9
	internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

	// RVA: 0x1A8554C Offset: 0x1A8554C VA: 0x1A8554C Slot: 10
	internal virtual void AddAnnotation(XmlSchemaAnnotation annotation) { }

	// RVA: 0x1A85550 Offset: 0x1A85550 VA: 0x1A85550 Slot: 11
	internal virtual string get_NameAttribute() { }

	// RVA: 0x1A85558 Offset: 0x1A85558 VA: 0x1A85558 Slot: 12
	internal virtual void set_NameAttribute(string value) { }

	// RVA: 0x1A8555C Offset: 0x1A8555C VA: 0x1A8555C
	internal bool get_IsProcessing() { }

	// RVA: 0x1A85564 Offset: 0x1A85564 VA: 0x1A85564
	internal void set_IsProcessing(bool value) { }

	// RVA: 0x1A85570 Offset: 0x1A85570 VA: 0x1A85570 Slot: 13
	internal virtual XmlSchemaObject Clone() { }

	// RVA: 0x1A739C4 Offset: 0x1A739C4 VA: 0x1A739C4
	protected void .ctor() { }
}

// Namespace: System.Xml.Schema
[DefaultMemberAttribute] // RVA: 0xD9DFE8 Offset: 0xD9DFE8 VA: 0xD9DFE8
