// namespace: System.Xml
// kind: class
// source: dump.cs lines 178078-178191

internal class QueryOutputWriter : XmlRawWriter // TypeDefIndex: 1831
{
	// Fields
	private XmlRawWriter wrapped; // 0x28
	private bool inCDataSection; // 0x30
	private Dictionary<XmlQualifiedName, int> lookupCDataElems; // 0x38
	private BitStack bitsCData; // 0x40
	private XmlQualifiedName qnameCData; // 0x48
	private bool outputDocType; // 0x50
	private bool checkWellFormedDoc; // 0x51
	private bool hasDocElem; // 0x52
	private bool inAttr; // 0x53
	private string systemId; // 0x58
	private string publicId; // 0x60
	private int depth; // 0x68

	// Properties
	internal override IXmlNamespaceResolver NamespaceResolver { set; }
	internal override bool SupportsNamespaceDeclarationInChunks { get; }

	// Methods

	// RVA: 0x194C278 Offset: 0x194C278 VA: 0x194C278
	public void .ctor(XmlRawWriter writer, XmlWriterSettings settings) { }

	// RVA: 0x194C48C Offset: 0x194C48C VA: 0x194C48C Slot: 35
	internal override void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	// RVA: 0x194C4B8 Offset: 0x194C4B8 VA: 0x194C4B8 Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x194C4DC Offset: 0x194C4DC VA: 0x194C4DC Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x194C500 Offset: 0x194C500 VA: 0x194C500 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x194C534 Offset: 0x194C534 VA: 0x194C534 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x194C6F8 Offset: 0x194C6F8 VA: 0x194C6F8 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x194C768 Offset: 0x194C768 VA: 0x194C768 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x194C7D8 Offset: 0x194C7D8 VA: 0x194C7D8 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x194C7FC Offset: 0x194C7FC VA: 0x194C7FC Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x194C828 Offset: 0x194C828 VA: 0x194C828 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x194C854 Offset: 0x194C854 VA: 0x194C854 Slot: 42
	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	// RVA: 0x194C878 Offset: 0x194C878 VA: 0x194C878 Slot: 43
	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	// RVA: 0x194C89C Offset: 0x194C89C VA: 0x194C89C Slot: 44
	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	// RVA: 0x194C8C0 Offset: 0x194C8C0 VA: 0x194C8C0 Slot: 45
	internal override void WriteEndNamespaceDeclaration() { }

	// RVA: 0x194C8E4 Offset: 0x194C8E4 VA: 0x194C8E4 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x194C908 Offset: 0x194C908 VA: 0x194C908 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x194C934 Offset: 0x194C934 VA: 0x194C934 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x194C960 Offset: 0x194C960 VA: 0x194C960 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x194CA1C Offset: 0x194CA1C VA: 0x194CA1C Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x194CA8C Offset: 0x194CA8C VA: 0x194CA8C Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x194CB40 Offset: 0x194CB40 VA: 0x194CB40 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x194CB6C Offset: 0x194CB6C VA: 0x194CB6C Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x194CB98 Offset: 0x194CB98 VA: 0x194CB98 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x194CBC4 Offset: 0x194CBC4 VA: 0x194CBC4 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x194CC78 Offset: 0x194CC78 VA: 0x194CC78 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x194CCE8 Offset: 0x194CCE8 VA: 0x194CCE8 Slot: 28
	public override void Close() { }

	// RVA: 0x194CDA8 Offset: 0x194CDA8 VA: 0x194CDA8 Slot: 29
	public override void Flush() { }

	// RVA: 0x194C9D0 Offset: 0x194C9D0 VA: 0x194C9D0
	private bool StartCDataSection() { }

	// RVA: 0x194C6F0 Offset: 0x194C6F0 VA: 0x194C6F0
	private void EndCDataSection() { }
}

// Namespace: System.Xml
