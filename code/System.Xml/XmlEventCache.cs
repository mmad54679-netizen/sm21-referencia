// namespace: System.Xml
// kind: class
// source: dump.cs lines 179448-179578

internal sealed class XmlEventCache : XmlRawWriter // TypeDefIndex: 1854
{
	// Fields
	private List<XmlEventCache.XmlEvent[]> pages; // 0x28
	private XmlEventCache.XmlEvent[] pageCurr; // 0x30
	private int pageSize; // 0x38
	private bool hasRootNode; // 0x3C
	private StringConcat singleText; // 0x40
	private string baseUri; // 0x78

	// Methods

	// RVA: 0x1C42BFC Offset: 0x1C42BFC VA: 0x1C42BFC
	public void .ctor(string baseUri, bool hasRootNode) { }

	// RVA: 0x1C42C3C Offset: 0x1C42C3C VA: 0x1C42C3C
	public void EndEvents() { }

	// RVA: 0x1C42CA4 Offset: 0x1C42CA4 VA: 0x1C42CA4
	public void EventsToWriter(XmlWriter writer) { }

	// RVA: 0x1C43338 Offset: 0x1C43338 VA: 0x1C43338 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1C433CC Offset: 0x1C433CC VA: 0x1C433CC Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C43458 Offset: 0x1C43458 VA: 0x1C43458 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1C4346C Offset: 0x1C4346C VA: 0x1C4346C Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1C43474 Offset: 0x1C43474 VA: 0x1C43474 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1C434E4 Offset: 0x1C434E4 VA: 0x1C434E4 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1C434F0 Offset: 0x1C434F0 VA: 0x1C434F0 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x1C43568 Offset: 0x1C43568 VA: 0x1C43568 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1C43574 Offset: 0x1C43574 VA: 0x1C43574 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1C43598 Offset: 0x1C43598 VA: 0x1C43598 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1C435D4 Offset: 0x1C435D4 VA: 0x1C435D4 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1C43610 Offset: 0x1C43610 VA: 0x1C43610 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x1C4361C Offset: 0x1C4361C VA: 0x1C4361C Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1C43628 Offset: 0x1C43628 VA: 0x1C43628 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1C43700 Offset: 0x1C43700 VA: 0x1C43700 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1C4379C Offset: 0x1C4379C VA: 0x1C4379C Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x1C43890 Offset: 0x1C43890 VA: 0x1C43890 Slot: 26
	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	// RVA: 0x1C438C8 Offset: 0x1C438C8 VA: 0x1C438C8 Slot: 28
	public override void Close() { }

	// RVA: 0x1C438D0 Offset: 0x1C438D0 VA: 0x1C438D0 Slot: 29
	public override void Flush() { }

	// RVA: 0x1C438D8 Offset: 0x1C438D8 VA: 0x1C438D8 Slot: 31
	public override void WriteValue(string value) { }

	// RVA: 0x1C438E8 Offset: 0x1C438E8 VA: 0x1C438E8 Slot: 34
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1C43968 Offset: 0x1C43968 VA: 0x1C43968 Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1C439DC Offset: 0x1C439DC VA: 0x1C439DC Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x1C439E8 Offset: 0x1C439E8 VA: 0x1C439E8 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1C439F0 Offset: 0x1C439F0 VA: 0x1C439F0 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C43A04 Offset: 0x1C43A04 VA: 0x1C43A04 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C43A18 Offset: 0x1C43A18 VA: 0x1C43A18 Slot: 42
	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	// RVA: 0x1C43A28 Offset: 0x1C43A28 VA: 0x1C43A28 Slot: 46
	internal override void WriteEndBase64() { }

	// RVA: 0x1C42C50 Offset: 0x1C42C50 VA: 0x1C42C50
	private void AddEvent(XmlEventCache.XmlEventType eventType) { }

	// RVA: 0x1C43480 Offset: 0x1C43480 VA: 0x1C43480
	private void AddEvent(XmlEventCache.XmlEventType eventType, string s1) { }

	// RVA: 0x1C43500 Offset: 0x1C43500 VA: 0x1C43500
	private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2) { }

	// RVA: 0x1C433E0 Offset: 0x1C433E0 VA: 0x1C433E0
	private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3) { }

	// RVA: 0x1C43350 Offset: 0x1C43350 VA: 0x1C43350
	private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3, object o) { }

	// RVA: 0x1C4369C Offset: 0x1C4369C VA: 0x1C4369C
	private void AddEvent(XmlEventCache.XmlEventType eventType, object o) { }

	// RVA: 0x1C43A30 Offset: 0x1C43A30 VA: 0x1C43A30
	private int NewEvent() { }

	// RVA: 0x1C437D4 Offset: 0x1C437D4 VA: 0x1C437D4
	private static byte[] ToBytes(byte[] buffer, int index, int count) { }
}

// Namespace: 
