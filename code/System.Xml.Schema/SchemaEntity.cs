// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 199000-199157

internal sealed class SchemaEntity : IDtdEntityInfo // TypeDefIndex: 2267
{
	// Fields
	private XmlQualifiedName qname; // 0x10
	private string url; // 0x18
	private string pubid; // 0x20
	private string text; // 0x28
	private XmlQualifiedName ndata; // 0x30
	private int lineNumber; // 0x38
	private int linePosition; // 0x3C
	private bool isParameter; // 0x40
	private bool isExternal; // 0x41
	private bool parsingInProgress; // 0x42
	private bool isDeclaredInExternal; // 0x43
	private string baseURI; // 0x48
	private string declaredURI; // 0x50

	// Properties
	private string System.Xml.IDtdEntityInfo.Name { get; }
	private bool System.Xml.IDtdEntityInfo.IsExternal { get; }
	private bool System.Xml.IDtdEntityInfo.IsDeclaredInExternal { get; }
	private bool System.Xml.IDtdEntityInfo.IsUnparsedEntity { get; }
	private bool System.Xml.IDtdEntityInfo.IsParameterEntity { get; }
	private string System.Xml.IDtdEntityInfo.BaseUriString { get; }
	private string System.Xml.IDtdEntityInfo.DeclaredUriString { get; }
	private string System.Xml.IDtdEntityInfo.SystemId { get; }
	private string System.Xml.IDtdEntityInfo.PublicId { get; }
	private string System.Xml.IDtdEntityInfo.Text { get; }
	private int System.Xml.IDtdEntityInfo.LineNumber { get; }
	private int System.Xml.IDtdEntityInfo.LinePosition { get; }
	internal XmlQualifiedName Name { get; }
	internal string Url { get; set; }
	internal string Pubid { get; set; }
	internal bool IsExternal { get; set; }
	internal bool DeclaredInExternal { get; set; }
	internal XmlQualifiedName NData { get; set; }
	internal string Text { get; set; }
	internal int Line { get; set; }
	internal int Pos { get; set; }
	internal string BaseURI { get; set; }
	internal bool ParsingInProgress { get; set; }
	internal string DeclaredURI { get; set; }

	// Methods

	// RVA: 0x190B744 Offset: 0x190B744 VA: 0x190B744
	internal void .ctor(XmlQualifiedName qname, bool isParameter) { }

	// RVA: 0x190B7DC Offset: 0x190B7DC VA: 0x190B7DC Slot: 4
	private string System.Xml.IDtdEntityInfo.get_Name() { }

	// RVA: 0x190B7F8 Offset: 0x190B7F8 VA: 0x190B7F8 Slot: 5
	private bool System.Xml.IDtdEntityInfo.get_IsExternal() { }

	// RVA: 0x190B800 Offset: 0x190B800 VA: 0x190B800 Slot: 6
	private bool System.Xml.IDtdEntityInfo.get_IsDeclaredInExternal() { }

	// RVA: 0x190B808 Offset: 0x190B808 VA: 0x190B808 Slot: 7
	private bool System.Xml.IDtdEntityInfo.get_IsUnparsedEntity() { }

	// RVA: 0x190B834 Offset: 0x190B834 VA: 0x190B834 Slot: 8
	private bool System.Xml.IDtdEntityInfo.get_IsParameterEntity() { }

	// RVA: 0x190B83C Offset: 0x190B83C VA: 0x190B83C Slot: 9
	private string System.Xml.IDtdEntityInfo.get_BaseUriString() { }

	// RVA: 0x190B8F4 Offset: 0x190B8F4 VA: 0x190B8F4 Slot: 10
	private string System.Xml.IDtdEntityInfo.get_DeclaredUriString() { }

	// RVA: 0x190B9AC Offset: 0x190B9AC VA: 0x190B9AC Slot: 11
	private string System.Xml.IDtdEntityInfo.get_SystemId() { }

	// RVA: 0x190B9B4 Offset: 0x190B9B4 VA: 0x190B9B4 Slot: 12
	private string System.Xml.IDtdEntityInfo.get_PublicId() { }

	// RVA: 0x190B9BC Offset: 0x190B9BC VA: 0x190B9BC Slot: 13
	private string System.Xml.IDtdEntityInfo.get_Text() { }

	// RVA: 0x190B9C4 Offset: 0x190B9C4 VA: 0x190B9C4 Slot: 14
	private int System.Xml.IDtdEntityInfo.get_LineNumber() { }

	// RVA: 0x190B9CC Offset: 0x190B9CC VA: 0x190B9CC Slot: 15
	private int System.Xml.IDtdEntityInfo.get_LinePosition() { }

	// RVA: 0x190B9D4 Offset: 0x190B9D4 VA: 0x190B9D4
	internal static bool IsPredefinedEntity(string n) { }

	// RVA: 0x190BAA8 Offset: 0x190BAA8 VA: 0x190BAA8
	internal XmlQualifiedName get_Name() { }

	// RVA: 0x190BAB0 Offset: 0x190BAB0 VA: 0x190BAB0
	internal string get_Url() { }

	// RVA: 0x190BAB8 Offset: 0x190BAB8 VA: 0x190BAB8
	internal void set_Url(string value) { }

	// RVA: 0x190BAC8 Offset: 0x190BAC8 VA: 0x190BAC8
	internal string get_Pubid() { }

	// RVA: 0x190BAD0 Offset: 0x190BAD0 VA: 0x190BAD0
	internal void set_Pubid(string value) { }

	// RVA: 0x190BAD8 Offset: 0x190BAD8 VA: 0x190BAD8
	internal bool get_IsExternal() { }

	// RVA: 0x190BAE0 Offset: 0x190BAE0 VA: 0x190BAE0
	internal void set_IsExternal(bool value) { }

	// RVA: 0x190BAEC Offset: 0x190BAEC VA: 0x190BAEC
	internal bool get_DeclaredInExternal() { }

	// RVA: 0x190BAF4 Offset: 0x190BAF4 VA: 0x190BAF4
	internal void set_DeclaredInExternal(bool value) { }

	// RVA: 0x190BB00 Offset: 0x190BB00 VA: 0x190BB00
	internal XmlQualifiedName get_NData() { }

	// RVA: 0x190BB08 Offset: 0x190BB08 VA: 0x190BB08
	internal void set_NData(XmlQualifiedName value) { }

	// RVA: 0x190BB10 Offset: 0x190BB10 VA: 0x190BB10
	internal string get_Text() { }

	// RVA: 0x190BB18 Offset: 0x190BB18 VA: 0x190BB18
	internal void set_Text(string value) { }

	// RVA: 0x190BB24 Offset: 0x190BB24 VA: 0x190BB24
	internal int get_Line() { }

	// RVA: 0x190BB2C Offset: 0x190BB2C VA: 0x190BB2C
	internal void set_Line(int value) { }

	// RVA: 0x190BB34 Offset: 0x190BB34 VA: 0x190BB34
	internal int get_Pos() { }

	// RVA: 0x190BB3C Offset: 0x190BB3C VA: 0x190BB3C
	internal void set_Pos(int value) { }

	// RVA: 0x190B898 Offset: 0x190B898 VA: 0x190B898
	internal string get_BaseURI() { }

	// RVA: 0x190BB44 Offset: 0x190BB44 VA: 0x190BB44
	internal void set_BaseURI(string value) { }

	// RVA: 0x190BB4C Offset: 0x190BB4C VA: 0x190BB4C
	internal bool get_ParsingInProgress() { }

	// RVA: 0x190BB54 Offset: 0x190BB54 VA: 0x190BB54
	internal void set_ParsingInProgress(bool value) { }

	// RVA: 0x190B950 Offset: 0x190B950 VA: 0x190B950
	internal string get_DeclaredURI() { }

	// RVA: 0x190BB60 Offset: 0x190BB60 VA: 0x190BB60
	internal void set_DeclaredURI(string value) { }
}

// Namespace: System.Xml.Schema
