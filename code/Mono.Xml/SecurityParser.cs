// namespace: Mono.Xml
// kind: class
// source: dump.cs lines 475-515

internal class SecurityParser : SmallXmlParser, SmallXmlParser.IContentHandler // TypeDefIndex: 22
{
	// Fields
	private SecurityElement root; // 0x68
	private SecurityElement current; // 0x70
	private Stack stack; // 0x78

	// Methods

	// RVA: 0x1FEBEFC Offset: 0x1FEBEFC VA: 0x1FEBEFC
	public void .ctor() { }

	// RVA: 0x1FEC04C Offset: 0x1FEC04C VA: 0x1FEC04C
	public void LoadXml(string xml) { }

	// RVA: 0x1FEC2B4 Offset: 0x1FEC2B4 VA: 0x1FEC2B4
	public SecurityElement ToXml() { }

	// RVA: 0x1FEC2BC Offset: 0x1FEC2BC VA: 0x1FEC2BC Slot: 4
	public void OnStartParsing(SmallXmlParser parser) { }

	// RVA: 0x1FEC2C0 Offset: 0x1FEC2C0 VA: 0x1FEC2C0 Slot: 8
	public void OnProcessingInstruction(string name, string text) { }

	// RVA: 0x1FEC2C4 Offset: 0x1FEC2C4 VA: 0x1FEC2C4 Slot: 10
	public void OnIgnorableWhitespace(string s) { }

	// RVA: 0x1FEC2C8 Offset: 0x1FEC2C8 VA: 0x1FEC2C8 Slot: 6
	public void OnStartElement(string name, SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1FEC56C Offset: 0x1FEC56C VA: 0x1FEC56C Slot: 7
	public void OnEndElement(string name) { }

	// RVA: 0x1FEC5EC Offset: 0x1FEC5EC VA: 0x1FEC5EC Slot: 9
	public void OnChars(string ch) { }

	// RVA: 0x1FEC67C Offset: 0x1FEC67C VA: 0x1FEC67C Slot: 5
	public void OnEndParsing(SmallXmlParser parser) { }
}

// Namespace: Mono.Xml
