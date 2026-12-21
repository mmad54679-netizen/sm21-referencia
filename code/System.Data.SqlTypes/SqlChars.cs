// namespace: System.Data.SqlTypes
// kind: class
// source: dump.cs lines 329393-329465

public sealed class SqlChars : INullable, IXmlSerializable, ISerializable // TypeDefIndex: 5448
{
	// Fields
	internal char[] _rgchBuf; // 0x10
	private long _lCurLen; // 0x18
	internal SqlStreamChars _stream; // 0x20
	private SqlBytesCharsState _state; // 0x28
	private char[] _rgchWorkBuf; // 0x30

	// Properties
	public bool IsNull { get; }
	public char[] Buffer { get; }
	public long Length { get; }
	public char[] Value { get; }
	public static SqlChars Null { get; }

	// Methods

	// RVA: 0x1B782DC Offset: 0x1B782DC VA: 0x1B782DC
	public void .ctor() { }

	// RVA: 0x1B7831C Offset: 0x1B7831C VA: 0x1B7831C
	public void .ctor(char[] buffer) { }

	// RVA: 0x1B78370 Offset: 0x1B78370 VA: 0x1B78370
	public void .ctor(SqlString value) { }

	// RVA: 0x1B783CC Offset: 0x1B783CC VA: 0x1B783CC Slot: 4
	public bool get_IsNull() { }

	// RVA: 0x1B783DC Offset: 0x1B783DC VA: 0x1B783DC
	public char[] get_Buffer() { }

	// RVA: 0x1B78550 Offset: 0x1B78550 VA: 0x1B78550
	public long get_Length() { }

	// RVA: 0x1B785F4 Offset: 0x1B785F4 VA: 0x1B785F4
	public char[] get_Value() { }

	// RVA: 0x1B7830C Offset: 0x1B7830C VA: 0x1B7830C
	public void SetNull() { }

	// RVA: 0x1B78410 Offset: 0x1B78410 VA: 0x1B78410
	internal bool FStream() { }

	// RVA: 0x1B78420 Offset: 0x1B78420 VA: 0x1B78420
	private void CopyStreamToBuffer() { }

	// RVA: 0x1B787C0 Offset: 0x1B787C0 VA: 0x1B787C0
	private void SetBuffer(char[] buffer) { }

	// RVA: 0x1B787E8 Offset: 0x1B787E8 VA: 0x1B787E8 Slot: 5
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0x1B787F0 Offset: 0x1B787F0 VA: 0x1B787F0 Slot: 6
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	// RVA: 0x1B78910 Offset: 0x1B78910 VA: 0x1B78910 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1B78A00 Offset: 0x1B78A00 VA: 0x1B78A00
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1B78A74 Offset: 0x1B78A74 VA: 0x1B78A74 Slot: 8
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1B78AD4 Offset: 0x1B78AD4 VA: 0x1B78AD4
	public static SqlChars get_Null() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8E74 Offset: 0xDF8E74 VA: 0xDF8E74
[Serializable]
