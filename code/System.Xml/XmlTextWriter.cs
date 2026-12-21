// namespace: System.Xml
// kind: class
// source: dump.cs lines 182042-182252

public class XmlTextWriter : XmlWriter // TypeDefIndex: 1880
{
	// Fields
	private TextWriter textWriter; // 0x18
	private XmlTextEncoder xmlEncoder; // 0x20
	private Encoding encoding; // 0x28
	private Formatting formatting; // 0x30
	private bool indented; // 0x34
	private int indentation; // 0x38
	private char indentChar; // 0x3C
	private XmlTextWriter.TagInfo[] stack; // 0x40
	private int top; // 0x48
	private XmlTextWriter.State[] stateTable; // 0x50
	private XmlTextWriter.State currentState; // 0x58
	private XmlTextWriter.Token lastToken; // 0x5C
	private XmlTextWriterBase64Encoder base64Encoder; // 0x60
	private char quoteChar; // 0x68
	private char curQuoteChar; // 0x6A
	private bool namespaces; // 0x6C
	private XmlTextWriter.SpecialAttr specialAttr; // 0x70
	private string prefixForXmlNs; // 0x78
	private bool flush; // 0x80
	private XmlTextWriter.Namespace[] nsStack; // 0x88
	private int nsTop; // 0x90
	private Dictionary<string, int> nsHashtable; // 0x98
	private bool useNsHashtable; // 0xA0
	private XmlCharType xmlCharType; // 0xA8
	private static string[] stateName; // 0x0
	private static string[] tokenName; // 0x8
	private static readonly XmlTextWriter.State[] stateTableDefault; // 0x10
	private static readonly XmlTextWriter.State[] stateTableDocument; // 0x18

	// Properties
	public Stream BaseStream { get; }
	public bool Namespaces { set; }
	public Formatting Formatting { set; }
	public char QuoteChar { set; }
	public override WriteState WriteState { get; }

	// Methods

	// RVA: 0x18BFDD8 Offset: 0x18BFDD8 VA: 0x18BFDD8
	internal void .ctor() { }

	// RVA: 0x18BFF70 Offset: 0x18BFF70 VA: 0x18BFF70
	public void .ctor(Stream w, Encoding encoding) { }

	// RVA: 0x18C0038 Offset: 0x18C0038 VA: 0x18C0038
	public void .ctor(string filename, Encoding encoding) { }

	// RVA: 0x18C00C0 Offset: 0x18C00C0 VA: 0x18C00C0
	public void .ctor(TextWriter w) { }

	// RVA: 0x18C0164 Offset: 0x18C0164 VA: 0x18C0164
	public Stream get_BaseStream() { }

	// RVA: 0x18C0208 Offset: 0x18C0208 VA: 0x18C0208
	public void set_Namespaces(bool value) { }

	// RVA: 0x18C02B4 Offset: 0x18C02B4 VA: 0x18C02B4
	public void set_Formatting(Formatting value) { }

	// RVA: 0x18C02C8 Offset: 0x18C02C8 VA: 0x18C02C8
	public void set_QuoteChar(char value) { }

	// RVA: 0x18C038C Offset: 0x18C038C VA: 0x18C038C Slot: 5
	public override void WriteStartDocument() { }

	// RVA: 0x18C06AC Offset: 0x18C06AC VA: 0x18C06AC Slot: 6
	public override void WriteStartDocument(bool standalone) { }

	// RVA: 0x18C06C4 Offset: 0x18C06C4 VA: 0x18C06C4 Slot: 7
	public override void WriteEndDocument() { }

	// RVA: 0x18C08F4 Offset: 0x18C08F4 VA: 0x18C08F4 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x18C13C8 Offset: 0x18C13C8 VA: 0x18C13C8 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x18C1F44 Offset: 0x18C1F44 VA: 0x18C1F44 Slot: 10
	public override void WriteEndElement() { }

	// RVA: 0x18C2278 Offset: 0x18C2278 VA: 0x18C2278 Slot: 11
	public override void WriteFullEndElement() { }

	// RVA: 0x18C2280 Offset: 0x18C2280 VA: 0x18C2280 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x18C2B18 Offset: 0x18C2B18 VA: 0x18C2B18 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x18C2BF4 Offset: 0x18C2BF4 VA: 0x18C2BF4 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x18C2DC8 Offset: 0x18C2DC8 VA: 0x18C2DC8 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x18C2FC4 Offset: 0x18C2FC4 VA: 0x18C2FC4 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x18C32EC Offset: 0x18C32EC VA: 0x18C32EC Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x18C33F8 Offset: 0x18C33F8 VA: 0x18C33F8 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x18C34F4 Offset: 0x18C34F4 VA: 0x18C34F4 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x18C3674 Offset: 0x18C3674 VA: 0x18C3674 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x18C377C Offset: 0x18C377C VA: 0x18C377C Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x18C3880 Offset: 0x18C3880 VA: 0x18C3880 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x18C3994 Offset: 0x18C3994 VA: 0x18C3994 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x18C3AA8 Offset: 0x18C3AA8 VA: 0x18C3AA8 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x18C3BA4 Offset: 0x18C3BA4 VA: 0x18C3BA4 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x18C3D28 Offset: 0x18C3D28 VA: 0x18C3D28 Slot: 26
	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	// RVA: 0x18C3E34 Offset: 0x18C3E34 VA: 0x18C3E34 Slot: 27
	public override WriteState get_WriteState() { }

	// RVA: 0x18C3E58 Offset: 0x18C3E58 VA: 0x18C3E58 Slot: 28
	public override void Close() { }

	// RVA: 0x18C3F7C Offset: 0x18C3F7C VA: 0x18C3F7C Slot: 29
	public override void Flush() { }

	// RVA: 0x18C3F9C Offset: 0x18C3F9C VA: 0x18C3F9C Slot: 30
	public override string LookupPrefix(string ns) { }

	// RVA: 0x18C0394 Offset: 0x18C0394 VA: 0x18C0394
	private void StartDocument(int standalone) { }

	// RVA: 0x18C0EA4 Offset: 0x18C0EA4 VA: 0x18C0EA4
	private void AutoComplete(XmlTextWriter.Token token) { }

	// RVA: 0x18C0894 Offset: 0x18C0894 VA: 0x18C0894
	private void AutoCompleteAll() { }

	// RVA: 0x18C1F4C Offset: 0x18C1F4C VA: 0x18C1F4C
	private void InternalWriteEndElement(bool longFormat) { }

	// RVA: 0x18C41E8 Offset: 0x18C41E8 VA: 0x18C41E8
	private void WriteEndStartTag(bool empty) { }

	// RVA: 0x18C4190 Offset: 0x18C4190 VA: 0x18C4190
	private void WriteEndAttributeQuote() { }

	// RVA: 0x18C40B4 Offset: 0x18C40B4 VA: 0x18C40B4
	private void Indent(bool beforeEndElement) { }

	// RVA: 0x18C1B74 Offset: 0x18C1B74 VA: 0x18C1B74
	private void PushNamespace(string prefix, string ns, bool declared) { }

	// RVA: 0x18C4858 Offset: 0x18C4858 VA: 0x18C4858
	private void AddNamespace(string prefix, string ns, bool declared) { }

	// RVA: 0x18C49F4 Offset: 0x18C49F4 VA: 0x18C49F4
	private void AddToNamespaceHashtable(int namespaceIndex) { }

	// RVA: 0x18C4570 Offset: 0x18C4570 VA: 0x18C4570
	private void PopNamespaces(int indexFrom, int indexTo) { }

	// RVA: 0x18C2A04 Offset: 0x18C2A04 VA: 0x18C2A04
	private string GeneratePrefix() { }

	// RVA: 0x18C31F4 Offset: 0x18C31F4 VA: 0x18C31F4
	private void InternalWriteProcessingInstruction(string name, string text) { }

	// RVA: 0x18C19A0 Offset: 0x18C19A0 VA: 0x18C19A0
	private int LookupNamespace(string prefix) { }

	// RVA: 0x18C28C8 Offset: 0x18C28C8 VA: 0x18C28C8
	private int LookupNamespaceInCurrentScope(string prefix) { }

	// RVA: 0x18C1AA0 Offset: 0x18C1AA0 VA: 0x18C1AA0
	private string FindPrefix(string ns) { }

	// RVA: 0x18C0CBC Offset: 0x18C0CBC VA: 0x18C0CBC
	private void ValidateName(string name, bool isNCName) { }

	// RVA: 0x18C4648 Offset: 0x18C4648 VA: 0x18C4648
	private void HandleSpecialAttribute() { }

	// RVA: 0x18C1DD4 Offset: 0x18C1DD4 VA: 0x18C1DD4
	private void VerifyPrefixXml(string prefix, string ns) { }

	// RVA: 0x18C18C4 Offset: 0x18C18C4 VA: 0x18C18C4
	private void PushStack() { }

	// RVA: 0x18C4540 Offset: 0x18C4540 VA: 0x18C4540
	private void FlushEncoders() { }

	// RVA: 0x18C4AE8 Offset: 0x18C4AE8 VA: 0x18C4AE8
	private static void .cctor() { }
}

// Namespace: 
