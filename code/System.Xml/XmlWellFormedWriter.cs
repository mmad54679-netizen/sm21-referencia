// namespace: System.Xml
// kind: class
// source: dump.cs lines 183003-183209

internal class XmlWellFormedWriter : XmlWriter // TypeDefIndex: 1893
{
	// Fields
	private XmlWriter writer; // 0x18
	private XmlRawWriter rawWriter; // 0x20
	private IXmlNamespaceResolver predefinedNamespaces; // 0x28
	private XmlWellFormedWriter.Namespace[] nsStack; // 0x30
	private int nsTop; // 0x38
	private Dictionary<string, int> nsHashtable; // 0x40
	private bool useNsHashtable; // 0x48
	private XmlWellFormedWriter.ElementScope[] elemScopeStack; // 0x50
	private int elemTop; // 0x58
	private XmlWellFormedWriter.AttrName[] attrStack; // 0x60
	private int attrCount; // 0x68
	private Dictionary<string, int> attrHashTable; // 0x70
	private XmlWellFormedWriter.SpecialAttribute specAttr; // 0x78
	private XmlWellFormedWriter.AttributeValueCache attrValueCache; // 0x80
	private string curDeclPrefix; // 0x88
	private XmlWellFormedWriter.State[] stateTable; // 0x90
	private XmlWellFormedWriter.State currentState; // 0x98
	private bool checkCharacters; // 0x9C
	private bool omitDuplNamespaces; // 0x9D
	private bool writeEndDocumentOnClose; // 0x9E
	private ConformanceLevel conformanceLevel; // 0xA0
	private bool dtdWritten; // 0xA4
	private bool xmlDeclFollows; // 0xA5
	private XmlCharType xmlCharType; // 0xA8
	private SecureStringHasher hasher; // 0xB0
	internal static readonly string[] stateName; // 0x0
	internal static readonly string[] tokenName; // 0x8
	private static WriteState[] state2WriteState; // 0x10
	private static readonly XmlWellFormedWriter.State[] StateTableDocument; // 0x18
	private static readonly XmlWellFormedWriter.State[] StateTableAuto; // 0x20

	// Properties
	public override WriteState WriteState { get; }
	internal XmlRawWriter RawWriter { get; }
	private bool SaveAttrValue { get; }
	private bool InBase64 { get; }
	private bool IsClosedOrErrorState { get; }

	// Methods

	// RVA: 0x18CB054 Offset: 0x18CB054 VA: 0x18CB054
	internal void .ctor(XmlWriter writer, XmlWriterSettings settings) { }

	// RVA: 0x18CB480 Offset: 0x18CB480 VA: 0x18CB480 Slot: 27
	public override WriteState get_WriteState() { }

	// RVA: 0x18CB52C Offset: 0x18CB52C VA: 0x18CB52C Slot: 5
	public override void WriteStartDocument() { }

	// RVA: 0x18CB6F8 Offset: 0x18CB6F8 VA: 0x18CB6F8 Slot: 6
	public override void WriteStartDocument(bool standalone) { }

	// RVA: 0x18CB718 Offset: 0x18CB718 VA: 0x18CB718 Slot: 7
	public override void WriteEndDocument() { }

	// RVA: 0x18CBBD8 Offset: 0x18CBBD8 VA: 0x18CBBD8 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x18CC05C Offset: 0x18CC05C VA: 0x18CC05C Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x18CCAC0 Offset: 0x18CCAC0 VA: 0x18CCAC0 Slot: 10
	public override void WriteEndElement() { }

	// RVA: 0x18CCDF0 Offset: 0x18CCDF0 VA: 0x18CCDF0 Slot: 11
	public override void WriteFullEndElement() { }

	// RVA: 0x18CD048 Offset: 0x18CD048 VA: 0x18CD048 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string namespaceName) { }

	// RVA: 0x18CDC04 Offset: 0x18CDC04 VA: 0x18CDC04 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x18CF098 Offset: 0x18CF098 VA: 0x18CF098 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x18CF1B4 Offset: 0x18CF1B4 VA: 0x18CF1B4 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x18CF2D0 Offset: 0x18CF2D0 VA: 0x18CF2D0 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x18CF568 Offset: 0x18CF568 VA: 0x18CF568 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x18CF888 Offset: 0x18CF888 VA: 0x18CF888 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x18CFAD8 Offset: 0x18CFAD8 VA: 0x18CFAD8 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x18CFD64 Offset: 0x18CFD64 VA: 0x18CFD64 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x18CFF78 Offset: 0x18CFF78 VA: 0x18CFF78 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x18D0118 Offset: 0x18D0118 VA: 0x18D0118 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x18D0438 Offset: 0x18D0438 VA: 0x18D0438 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x18D0758 Offset: 0x18D0758 VA: 0x18D0758 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x18D08D8 Offset: 0x18D08D8 VA: 0x18D08D8 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x18D0B10 Offset: 0x18D0B10 VA: 0x18D0B10 Slot: 28
	public override void Close() { }

	// RVA: 0x18D0D98 Offset: 0x18D0D98 VA: 0x18D0D98 Slot: 29
	public override void Flush() { }

	// RVA: 0x18D0E84 Offset: 0x18D0E84 VA: 0x18D0E84 Slot: 30
	public override string LookupPrefix(string ns) { }

	// RVA: 0x18D1134 Offset: 0x18D1134 VA: 0x18D1134 Slot: 31
	public override void WriteValue(string value) { }

	// RVA: 0x18D12C0 Offset: 0x18D12C0 VA: 0x18D12C0 Slot: 26
	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	// RVA: 0x18D1444 Offset: 0x18D1444 VA: 0x18D1444
	internal XmlRawWriter get_RawWriter() { }

	// RVA: 0x18CF6FC Offset: 0x18CF6FC VA: 0x18CF6FC
	private bool get_SaveAttrValue() { }

	// RVA: 0x18D0D6C Offset: 0x18D0D6C VA: 0x18D0D6C
	private bool get_InBase64() { }

	// RVA: 0x18CD6EC Offset: 0x18CD6EC VA: 0x18CD6EC
	private void SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute special) { }

	// RVA: 0x18CB534 Offset: 0x18CB534 VA: 0x18CB534
	private void WriteStartDocumentImpl(XmlStandalone standalone) { }

	// RVA: 0x18D14BC Offset: 0x18D14BC VA: 0x18D14BC
	private void StartFragment() { }

	// RVA: 0x18CC6B8 Offset: 0x18CC6B8 VA: 0x18CC6B8
	private void PushNamespaceImplicit(string prefix, string ns) { }

	// RVA: 0x18CE424 Offset: 0x18CE424 VA: 0x18CE424
	private bool PushNamespaceExplicit(string prefix, string ns) { }

	// RVA: 0x18D15C8 Offset: 0x18D15C8 VA: 0x18D15C8
	private void AddNamespace(string prefix, string ns, XmlWellFormedWriter.NamespaceKind kind) { }

	// RVA: 0x18D1838 Offset: 0x18D1838 VA: 0x18D1838
	private void AddToNamespaceHashtable(int namespaceIndex) { }

	// RVA: 0x18D14C8 Offset: 0x18D14C8 VA: 0x18D14C8
	private int LookupNamespaceIndex(string prefix) { }

	// RVA: 0x18CCD18 Offset: 0x18CCD18 VA: 0x18CCD18
	private void PopNamespaces(int indexFrom, int indexTo) { }

	// RVA: 0x18D1738 Offset: 0x18D1738 VA: 0x18D1738
	private static XmlException DupAttrException(string prefix, string localName) { }

	// RVA: 0x18CB89C Offset: 0x18CB89C VA: 0x18CB89C
	private void AdvanceState(XmlWellFormedWriter.Token token) { }

	// RVA: 0x18D1BC8 Offset: 0x18D1BC8 VA: 0x18D1BC8
	private void StartElementContent() { }

	// RVA: 0x18D192C Offset: 0x18D192C VA: 0x18D192C
	private static string GetStateName(XmlWellFormedWriter.State state) { }

	// RVA: 0x18CC550 Offset: 0x18CC550 VA: 0x18CC550
	internal string LookupNamespace(string prefix) { }

	// RVA: 0x18CD8C4 Offset: 0x18CD8C4 VA: 0x18CD8C4
	private string LookupLocalNamespace(string prefix) { }

	// RVA: 0x18CD784 Offset: 0x18CD784 VA: 0x18CD784
	private string GeneratePrefix() { }

	// RVA: 0x18CC3FC Offset: 0x18CC3FC VA: 0x18CC3FC
	private void CheckNCName(string ncname) { }

	// RVA: 0x18D1DC8 Offset: 0x18D1DC8 VA: 0x18D1DC8
	private static Exception InvalidCharsException(string name, int badCharIndex) { }

	// RVA: 0x18D19D8 Offset: 0x18D19D8 VA: 0x18D19D8
	private void ThrowInvalidStateTransition(XmlWellFormedWriter.Token token, XmlWellFormedWriter.State currentState) { }

	// RVA: 0x18D1418 Offset: 0x18D1418 VA: 0x18D1418
	private bool get_IsClosedOrErrorState() { }

	// RVA: 0x18CD9A0 Offset: 0x18CD9A0 VA: 0x18CD9A0
	private void AddAttribute(string prefix, string localName, string namespaceName) { }

	// RVA: 0x18D1FC8 Offset: 0x18D1FC8 VA: 0x18D1FC8
	private void AddToAttrHashTable(int attributeIndex) { }

	// RVA: 0x18D2110 Offset: 0x18D2110 VA: 0x18D2110
	private static void .cctor() { }
}

// Namespace: 
