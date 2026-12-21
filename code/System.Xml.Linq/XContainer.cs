// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337376-337461

public abstract class XContainer : XNode // TypeDefIndex: 5621
{
	// Fields
	internal object content; // 0x28

	// Properties
	public XNode LastNode { get; }

	// Methods

	// RVA: 0x2B25A48 Offset: 0x2B25A48 VA: 0x2B25A48
	internal void .ctor() { }

	// RVA: 0x2B25A50 Offset: 0x2B25A50 VA: 0x2B25A50
	internal void .ctor(XContainer other) { }

	// RVA: 0x2B25C44 Offset: 0x2B25C44 VA: 0x2B25C44
	public XNode get_LastNode() { }

	// RVA: 0x2B25D78 Offset: 0x2B25D78 VA: 0x2B25D78
	public void Add(object content) { }

	[IteratorStateMachineAttribute] // RVA: 0xDFBAA0 Offset: 0xDFBAA0 VA: 0xDFBAA0
	// RVA: 0x2B26998 Offset: 0x2B26998 VA: 0x2B26998
	public IEnumerable<XNode> Nodes() { }

	// RVA: 0x2B26A50 Offset: 0x2B26A50 VA: 0x2B26A50 Slot: 11
	internal virtual void AddAttribute(XAttribute a) { }

	// RVA: 0x2B26A54 Offset: 0x2B26A54 VA: 0x2B26A54 Slot: 12
	internal virtual void AddAttributeSkipNotify(XAttribute a) { }

	// RVA: 0x2B26218 Offset: 0x2B26218 VA: 0x2B26218
	internal void AddContentSkipNotify(object content) { }

	// RVA: 0x2B2661C Offset: 0x2B2661C VA: 0x2B2661C
	internal void AddNode(XNode n) { }

	// RVA: 0x2B26A58 Offset: 0x2B26A58 VA: 0x2B26A58
	internal void AddNodeSkipNotify(XNode n) { }

	// RVA: 0x2B266A0 Offset: 0x2B266A0 VA: 0x2B266A0
	internal void AddString(string s) { }

	// RVA: 0x2B26ADC Offset: 0x2B26ADC VA: 0x2B26ADC
	internal void AddStringSkipNotify(string s) { }

	// RVA: 0x2B26CD4 Offset: 0x2B26CD4 VA: 0x2B26CD4
	internal void AppendNode(XNode n) { }

	// RVA: 0x2B25B80 Offset: 0x2B25B80 VA: 0x2B25B80
	internal void AppendNodeSkipNotify(XNode n) { }

	// RVA: 0x2B2707C Offset: 0x2B2707C VA: 0x2B2707C Slot: 9
	internal override void AppendText(StringBuilder sb) { }

	// RVA: 0x2B26C28 Offset: 0x2B26C28 VA: 0x2B26C28
	internal void ConvertTextToNode() { }

	// RVA: 0x2B27170 Offset: 0x2B27170 VA: 0x2B27170
	internal static string GetDateTimeString(DateTime value) { }

	// RVA: 0x2B248D8 Offset: 0x2B248D8 VA: 0x2B248D8
	internal static string GetStringValue(object value) { }

	// RVA: 0x2B271DC Offset: 0x2B271DC VA: 0x2B271DC
	internal void ReadContentFrom(XmlReader r) { }

	// RVA: 0x2B279CC Offset: 0x2B279CC VA: 0x2B279CC
	internal void ReadContentFrom(XmlReader r, LoadOptions o) { }

	// RVA: 0x2B288FC Offset: 0x2B288FC VA: 0x2B288FC
	internal void RemoveNode(XNode n) { }

	// RVA: 0x2B28AA8 Offset: 0x2B28AA8 VA: 0x2B28AA8 Slot: 13
	internal virtual void ValidateNode(XNode node, XNode previous) { }

	// RVA: 0x2B28AAC Offset: 0x2B28AAC VA: 0x2B28AAC Slot: 14
	internal virtual void ValidateString(string s) { }

	// RVA: 0x2B28AB0 Offset: 0x2B28AB0 VA: 0x2B28AB0
	internal void WriteContentTo(XmlWriter writer) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFB848 Offset: 0xDFB848 VA: 0xDFB848
