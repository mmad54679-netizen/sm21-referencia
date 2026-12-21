// namespace: System.Xml
// kind: class
// source: dump.cs lines 178479-178587

internal class ValidatingReaderNodeData // TypeDefIndex: 1842
{
	// Fields
	private string localName; // 0x10
	private string namespaceUri; // 0x18
	private string prefix; // 0x20
	private string nameWPrefix; // 0x28
	private string rawValue; // 0x30
	private string originalStringValue; // 0x38
	private int depth; // 0x40
	private AttributePSVIInfo attributePSVIInfo; // 0x48
	private XmlNodeType nodeType; // 0x50
	private int lineNo; // 0x54
	private int linePos; // 0x58

	// Properties
	public string LocalName { get; set; }
	public string Namespace { get; set; }
	public string Prefix { get; set; }
	public int Depth { get; set; }
	public string RawValue { get; set; }
	public string OriginalStringValue { get; }
	public XmlNodeType NodeType { get; set; }
	public AttributePSVIInfo AttInfo { get; set; }
	public int LineNumber { get; }
	public int LinePosition { get; }

	// Methods

	// RVA: 0x1AB1008 Offset: 0x1AB1008 VA: 0x1AB1008
	public void .ctor() { }

	// RVA: 0x1AB10D8 Offset: 0x1AB10D8 VA: 0x1AB10D8
	public void .ctor(XmlNodeType nodeType) { }

	// RVA: 0x1AB1108 Offset: 0x1AB1108 VA: 0x1AB1108
	public string get_LocalName() { }

	// RVA: 0x1AB1110 Offset: 0x1AB1110 VA: 0x1AB1110
	public void set_LocalName(string value) { }

	// RVA: 0x1AB1118 Offset: 0x1AB1118 VA: 0x1AB1118
	public string get_Namespace() { }

	// RVA: 0x1AB1120 Offset: 0x1AB1120 VA: 0x1AB1120
	public void set_Namespace(string value) { }

	// RVA: 0x1AB1128 Offset: 0x1AB1128 VA: 0x1AB1128
	public string get_Prefix() { }

	// RVA: 0x1AB1130 Offset: 0x1AB1130 VA: 0x1AB1130
	public void set_Prefix(string value) { }

	// RVA: 0x1AB1138 Offset: 0x1AB1138 VA: 0x1AB1138
	public string GetAtomizedNameWPrefix(XmlNameTable nameTable) { }

	// RVA: 0x1AB11DC Offset: 0x1AB11DC VA: 0x1AB11DC
	public int get_Depth() { }

	// RVA: 0x1AB11E4 Offset: 0x1AB11E4 VA: 0x1AB11E4
	public void set_Depth(int value) { }

	// RVA: 0x1AB11EC Offset: 0x1AB11EC VA: 0x1AB11EC
	public string get_RawValue() { }

	// RVA: 0x1AB11F4 Offset: 0x1AB11F4 VA: 0x1AB11F4
	public void set_RawValue(string value) { }

	// RVA: 0x1AB11FC Offset: 0x1AB11FC VA: 0x1AB11FC
	public string get_OriginalStringValue() { }

	// RVA: 0x1AB1204 Offset: 0x1AB1204 VA: 0x1AB1204
	public XmlNodeType get_NodeType() { }

	// RVA: 0x1AB120C Offset: 0x1AB120C VA: 0x1AB120C
	public void set_NodeType(XmlNodeType value) { }

	// RVA: 0x1AB1214 Offset: 0x1AB1214 VA: 0x1AB1214
	public AttributePSVIInfo get_AttInfo() { }

	// RVA: 0x1AB121C Offset: 0x1AB121C VA: 0x1AB121C
	public void set_AttInfo(AttributePSVIInfo value) { }

	// RVA: 0x1AB1224 Offset: 0x1AB1224 VA: 0x1AB1224
	public int get_LineNumber() { }

	// RVA: 0x1AB122C Offset: 0x1AB122C VA: 0x1AB122C
	public int get_LinePosition() { }

	// RVA: 0x1AB1034 Offset: 0x1AB1034 VA: 0x1AB1034
	internal void Clear(XmlNodeType nodeType) { }

	// RVA: 0x1AB1234 Offset: 0x1AB1234 VA: 0x1AB1234
	internal void SetLineInfo(int lineNo, int linePos) { }

	// RVA: 0x1AB123C Offset: 0x1AB123C VA: 0x1AB123C
	internal void SetLineInfo(IXmlLineInfo lineInfo) { }

	// RVA: 0x1AB1364 Offset: 0x1AB1364 VA: 0x1AB1364
	internal void SetItemData(string localName, string prefix, string ns, int depth) { }

	// RVA: 0x1AB13E8 Offset: 0x1AB13E8 VA: 0x1AB13E8
	internal void SetItemData(string value) { }

	// RVA: 0x1AB13F0 Offset: 0x1AB13F0 VA: 0x1AB13F0
	internal void SetItemData(string value, string originalStringValue) { }
}

// Namespace: System.Xml
