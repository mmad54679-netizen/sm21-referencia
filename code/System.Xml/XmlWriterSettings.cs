// namespace: System.Xml
// kind: class
// source: dump.cs lines 183659-183825

public sealed class XmlWriterSettings // TypeDefIndex: 1911
{
	// Fields
	private bool useAsync; // 0x10
	private Encoding encoding; // 0x18
	private bool omitXmlDecl; // 0x20
	private NewLineHandling newLineHandling; // 0x24
	private string newLineChars; // 0x28
	private TriState indent; // 0x30
	private string indentChars; // 0x38
	private bool newLineOnAttributes; // 0x40
	private bool closeOutput; // 0x41
	private NamespaceHandling namespaceHandling; // 0x44
	private ConformanceLevel conformanceLevel; // 0x48
	private bool checkCharacters; // 0x4C
	private bool writeEndDocumentOnClose; // 0x4D
	private XmlOutputMethod outputMethod; // 0x50
	private List<XmlQualifiedName> cdataSections; // 0x58
	private bool doNotEscapeUriAttributes; // 0x60
	private bool mergeCDataSections; // 0x61
	private string mediaType; // 0x68
	private string docTypeSystem; // 0x70
	private string docTypePublic; // 0x78
	private XmlStandalone standalone; // 0x80
	private bool autoXmlDecl; // 0x84
	private bool isReadOnly; // 0x85

	// Properties
	public bool Async { get; }
	public Encoding Encoding { get; }
	public bool OmitXmlDeclaration { get; set; }
	public NewLineHandling NewLineHandling { get; }
	public string NewLineChars { get; }
	public bool Indent { get; set; }
	public string IndentChars { get; }
	public bool NewLineOnAttributes { get; }
	public bool CloseOutput { get; }
	public ConformanceLevel ConformanceLevel { get; set; }
	public bool CheckCharacters { get; }
	public NamespaceHandling NamespaceHandling { get; set; }
	public bool WriteEndDocumentOnClose { get; }
	public XmlOutputMethod OutputMethod { get; set; }
	internal List<XmlQualifiedName> CDataSectionElements { get; }
	public bool DoNotEscapeUriAttributes { get; }
	internal bool MergeCDataSections { get; }
	internal string MediaType { get; }
	internal string DocTypeSystem { get; }
	internal string DocTypePublic { get; }
	internal XmlStandalone Standalone { get; }
	internal bool AutoXmlDeclaration { get; }
	internal TriState IndentInternal { get; }
	internal bool IsQuerySpecific { get; }
	internal bool ReadOnly { set; }

	// Methods

	// RVA: 0x18D38C0 Offset: 0x18D38C0 VA: 0x18D38C0
	public void .ctor() { }

	// RVA: 0x18D40C4 Offset: 0x18D40C4 VA: 0x18D40C4
	public bool get_Async() { }

	// RVA: 0x18D40CC Offset: 0x18D40CC VA: 0x18D40CC
	public Encoding get_Encoding() { }

	// RVA: 0x18D40D4 Offset: 0x18D40D4 VA: 0x18D40D4
	public bool get_OmitXmlDeclaration() { }

	// RVA: 0x18D40DC Offset: 0x18D40DC VA: 0x18D40DC
	public void set_OmitXmlDeclaration(bool value) { }

	// RVA: 0x18D421C Offset: 0x18D421C VA: 0x18D421C
	public NewLineHandling get_NewLineHandling() { }

	// RVA: 0x18D4224 Offset: 0x18D4224 VA: 0x18D4224
	public string get_NewLineChars() { }

	// RVA: 0x18D422C Offset: 0x18D422C VA: 0x18D422C
	public bool get_Indent() { }

	// RVA: 0x18D423C Offset: 0x18D423C VA: 0x18D423C
	public void set_Indent(bool value) { }

	// RVA: 0x18D42AC Offset: 0x18D42AC VA: 0x18D42AC
	public string get_IndentChars() { }

	// RVA: 0x18D42B4 Offset: 0x18D42B4 VA: 0x18D42B4
	public bool get_NewLineOnAttributes() { }

	// RVA: 0x18D42BC Offset: 0x18D42BC VA: 0x18D42BC
	public bool get_CloseOutput() { }

	// RVA: 0x18D42C4 Offset: 0x18D42C4 VA: 0x18D42C4
	public ConformanceLevel get_ConformanceLevel() { }

	// RVA: 0x18D42CC Offset: 0x18D42CC VA: 0x18D42CC
	public void set_ConformanceLevel(ConformanceLevel value) { }

	// RVA: 0x18D4374 Offset: 0x18D4374 VA: 0x18D4374
	public bool get_CheckCharacters() { }

	// RVA: 0x18D437C Offset: 0x18D437C VA: 0x18D437C
	public NamespaceHandling get_NamespaceHandling() { }

	// RVA: 0x18D4384 Offset: 0x18D4384 VA: 0x18D4384
	public void set_NamespaceHandling(NamespaceHandling value) { }

	// RVA: 0x18D442C Offset: 0x18D442C VA: 0x18D442C
	public bool get_WriteEndDocumentOnClose() { }

	// RVA: 0x18D4434 Offset: 0x18D4434 VA: 0x18D4434
	public XmlOutputMethod get_OutputMethod() { }

	// RVA: 0x18D443C Offset: 0x18D443C VA: 0x18D443C
	internal void set_OutputMethod(XmlOutputMethod value) { }

	// RVA: 0x18D4444 Offset: 0x18D4444 VA: 0x18D4444
	public XmlWriterSettings Clone() { }

	// RVA: 0x18D44FC Offset: 0x18D44FC VA: 0x18D44FC
	internal List<XmlQualifiedName> get_CDataSectionElements() { }

	// RVA: 0x18D4504 Offset: 0x18D4504 VA: 0x18D4504
	public bool get_DoNotEscapeUriAttributes() { }

	// RVA: 0x18D450C Offset: 0x18D450C VA: 0x18D450C
	internal bool get_MergeCDataSections() { }

	// RVA: 0x18D4514 Offset: 0x18D4514 VA: 0x18D4514
	internal string get_MediaType() { }

	// RVA: 0x18D451C Offset: 0x18D451C VA: 0x18D451C
	internal string get_DocTypeSystem() { }

	// RVA: 0x18D4524 Offset: 0x18D4524 VA: 0x18D4524
	internal string get_DocTypePublic() { }

	// RVA: 0x18D452C Offset: 0x18D452C VA: 0x18D452C
	internal XmlStandalone get_Standalone() { }

	// RVA: 0x18D4534 Offset: 0x18D4534 VA: 0x18D4534
	internal bool get_AutoXmlDeclaration() { }

	// RVA: 0x18D453C Offset: 0x18D453C VA: 0x18D453C
	internal TriState get_IndentInternal() { }

	// RVA: 0x18D4544 Offset: 0x18D4544 VA: 0x18D4544
	internal bool get_IsQuerySpecific() { }

	// RVA: 0x18D3938 Offset: 0x18D3938 VA: 0x18D3938
	internal XmlWriter CreateWriter(Stream output) { }

	// RVA: 0x18D3D70 Offset: 0x18D3D70 VA: 0x18D3D70
	internal XmlWriter CreateWriter(TextWriter output) { }

	// RVA: 0x18D45BC Offset: 0x18D45BC VA: 0x18D45BC
	internal void set_ReadOnly(bool value) { }

	// RVA: 0x18D4144 Offset: 0x18D4144 VA: 0x18D4144
	private void CheckReadOnly(string propertyName) { }

	// RVA: 0x18D3FFC Offset: 0x18D3FFC VA: 0x18D3FFC
	private void Initialize() { }
}

// Namespace: System.Xml
[DefaultMemberAttribute] // RVA: 0xD9D8FC Offset: 0xD9D8FC VA: 0xD9D8FC
