// namespace: System.Data.SqlTypes
// kind: class
// source: dump.cs lines 329319-329392

public sealed class SqlBytes : INullable, IXmlSerializable, ISerializable // TypeDefIndex: 5447
{
	// Fields
	internal byte[] _rgbBuf; // 0x10
	private long _lCurLen; // 0x18
	internal Stream _stream; // 0x20
	private SqlBytesCharsState _state; // 0x28
	private byte[] _rgbWorkBuf; // 0x30

	// Properties
	public bool IsNull { get; }
	public byte[] Buffer { get; }
	public long Length { get; }
	public byte[] Value { get; }
	public static SqlBytes Null { get; }

	// Methods

	// RVA: 0x1B7798C Offset: 0x1B7798C VA: 0x1B7798C
	public void .ctor() { }

	// RVA: 0x1B779CC Offset: 0x1B779CC VA: 0x1B779CC
	public void .ctor(byte[] buffer) { }

	// RVA: 0x1B77A20 Offset: 0x1B77A20 VA: 0x1B77A20
	public void .ctor(SqlBinary value) { }

	// RVA: 0x1B77A5C Offset: 0x1B77A5C VA: 0x1B77A5C Slot: 4
	public bool get_IsNull() { }

	// RVA: 0x1B77A6C Offset: 0x1B77A6C VA: 0x1B77A6C
	public byte[] get_Buffer() { }

	// RVA: 0x1B77BE8 Offset: 0x1B77BE8 VA: 0x1B77BE8
	public long get_Length() { }

	// RVA: 0x1B77C8C Offset: 0x1B77C8C VA: 0x1B77C8C
	public byte[] get_Value() { }

	// RVA: 0x1B779BC Offset: 0x1B779BC VA: 0x1B779BC
	public void SetNull() { }

	// RVA: 0x1B77AB0 Offset: 0x1B77AB0 VA: 0x1B77AB0
	private void CopyStreamToBuffer() { }

	// RVA: 0x1B77AA0 Offset: 0x1B77AA0 VA: 0x1B77AA0
	internal bool FStream() { }

	// RVA: 0x1B77E60 Offset: 0x1B77E60 VA: 0x1B77E60
	private void SetBuffer(byte[] buffer) { }

	// RVA: 0x1B77E88 Offset: 0x1B77E88 VA: 0x1B77E88 Slot: 5
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0x1B77E90 Offset: 0x1B77E90 VA: 0x1B77E90 Slot: 6
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	// RVA: 0x1B78084 Offset: 0x1B78084 VA: 0x1B78084 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1B78198 Offset: 0x1B78198 VA: 0x1B78198
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1B7820C Offset: 0x1B7820C VA: 0x1B7820C Slot: 8
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1B7826C Offset: 0x1B7826C VA: 0x1B7826C
	public static SqlBytes get_Null() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8E14 Offset: 0xDF8E14 VA: 0xDF8E14
[DefaultMemberAttribute] // RVA: 0xDF8E14 Offset: 0xDF8E14 VA: 0xDF8E14
[Serializable]
