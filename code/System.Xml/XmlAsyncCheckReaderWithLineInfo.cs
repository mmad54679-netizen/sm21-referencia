// namespace: System.Xml
// kind: class
// source: dump.cs lines 178828-178852

internal class XmlAsyncCheckReaderWithLineInfo : XmlAsyncCheckReader, IXmlLineInfo // TypeDefIndex: 1847
{
	// Fields
	private readonly IXmlLineInfo readerAsIXmlLineInfo; // 0x20

	// Properties
	public virtual int LineNumber { get; }
	public virtual int LinePosition { get; }

	// Methods

	// RVA: 0x1AB6230 Offset: 0x1AB6230 VA: 0x1AB6230
	public void .ctor(XmlReader reader) { }

	// RVA: 0x1AB6FE0 Offset: 0x1AB6FE0 VA: 0x1AB6FE0 Slot: 56
	public virtual bool HasLineInfo() { }

	// RVA: 0x1AB7090 Offset: 0x1AB7090 VA: 0x1AB7090 Slot: 57
	public virtual int get_LineNumber() { }

	// RVA: 0x1AB7144 Offset: 0x1AB7144 VA: 0x1AB7144 Slot: 58
	public virtual int get_LinePosition() { }
}

// Namespace: System.Xml
