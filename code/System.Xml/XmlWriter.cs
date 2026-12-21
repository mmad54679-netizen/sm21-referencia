// namespace: System.Xml
// kind: class
// source: dump.cs lines 183499-183627

public abstract class XmlWriter : IDisposable // TypeDefIndex: 1907
{
	// Fields
	private char[] writeNodeBuffer; // 0x10

	// Properties
	public abstract WriteState WriteState { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void WriteStartDocument();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void WriteStartDocument(bool standalone);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void WriteEndDocument();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void WriteDocType(string name, string pubid, string sysid, string subset);

	// RVA: 0x18D2F54 Offset: 0x18D2F54 VA: 0x18D2F54
	public void WriteStartElement(string localName, string ns) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void WriteStartElement(string prefix, string localName, string ns);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void WriteEndElement();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract void WriteFullEndElement();

	// RVA: 0x18D2F6C Offset: 0x18D2F6C VA: 0x18D2F6C
	public void WriteAttributeString(string localName, string ns, string value) { }

	// RVA: 0x18D2FCC Offset: 0x18D2FCC VA: 0x18D2FCC
	public void WriteAttributeString(string localName, string value) { }

	// RVA: 0x18D302C Offset: 0x18D302C VA: 0x18D302C
	public void WriteAttributeString(string prefix, string localName, string ns, string value) { }

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void WriteStartAttribute(string prefix, string localName, string ns);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract void WriteEndAttribute();

	// RVA: -1 Offset: -1 Slot: 14
	public abstract void WriteCData(string text);

	// RVA: -1 Offset: -1 Slot: 15
	public abstract void WriteComment(string text);

	// RVA: -1 Offset: -1 Slot: 16
	public abstract void WriteProcessingInstruction(string name, string text);

	// RVA: -1 Offset: -1 Slot: 17
	public abstract void WriteEntityRef(string name);

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void WriteCharEntity(char ch);

	// RVA: -1 Offset: -1 Slot: 19
	public abstract void WriteWhitespace(string ws);

	// RVA: -1 Offset: -1 Slot: 20
	public abstract void WriteString(string text);

	// RVA: -1 Offset: -1 Slot: 21
	public abstract void WriteSurrogateCharEntity(char lowChar, char highChar);

	// RVA: -1 Offset: -1 Slot: 22
	public abstract void WriteChars(char[] buffer, int index, int count);

	// RVA: -1 Offset: -1 Slot: 23
	public abstract void WriteRaw(char[] buffer, int index, int count);

	// RVA: -1 Offset: -1 Slot: 24
	public abstract void WriteRaw(string data);

	// RVA: -1 Offset: -1 Slot: 25
	public abstract void WriteBase64(byte[] buffer, int index, int count);

	// RVA: 0x18D1428 Offset: 0x18D1428 VA: 0x18D1428 Slot: 26
	public virtual void WriteBinHex(byte[] buffer, int index, int count) { }

	// RVA: -1 Offset: -1 Slot: 27
	public abstract WriteState get_WriteState();

	// RVA: 0x18D3080 Offset: 0x18D3080 VA: 0x18D3080 Slot: 28
	public virtual void Close() { }

	// RVA: -1 Offset: -1 Slot: 29
	public abstract void Flush();

	// RVA: -1 Offset: -1 Slot: 30
	public abstract string LookupPrefix(string ns);

	// RVA: 0x18D3084 Offset: 0x18D3084 VA: 0x18D3084 Slot: 31
	public virtual void WriteValue(string value) { }

	// RVA: 0x18D309C Offset: 0x18D309C VA: 0x18D309C Slot: 32
	public virtual void WriteAttributes(XmlReader reader, bool defattr) { }

	// RVA: 0x18D3334 Offset: 0x18D3334 VA: 0x18D3334 Slot: 33
	public virtual void WriteNode(XmlReader reader, bool defattr) { }

	// RVA: 0x18D3778 Offset: 0x18D3778 VA: 0x18D3778
	public void WriteElementString(string localName, string ns, string value) { }

	// RVA: 0x18D37E0 Offset: 0x18D37E0 VA: 0x18D37E0 Slot: 4
	public void Dispose() { }

	// RVA: 0x18D37F4 Offset: 0x18D37F4 VA: 0x18D37F4 Slot: 34
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x18D3848 Offset: 0x18D3848 VA: 0x18D3848
	public static XmlWriter Create(Stream output, XmlWriterSettings settings) { }

	// RVA: 0x18D3CF8 Offset: 0x18D3CF8 VA: 0x18D3CF8
	public static XmlWriter Create(TextWriter output, XmlWriterSettings settings) { }

	// RVA: 0x18BFEF4 Offset: 0x18BFEF4 VA: 0x18BFEF4
	protected void .ctor() { }
}

// Namespace: System.Xml
