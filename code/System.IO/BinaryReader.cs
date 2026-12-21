// namespace: System.IO
// kind: class
// source: dump.cs lines 65882-65995

public class BinaryReader : IDisposable // TypeDefIndex: 613
{
	// Fields
	private Stream m_stream; // 0x10
	private byte[] m_buffer; // 0x18
	private Decoder m_decoder; // 0x20
	private byte[] m_charBytes; // 0x28
	private char[] m_singleChar; // 0x30
	private char[] m_charBuffer; // 0x38
	private int m_maxCharsSize; // 0x40
	private bool m_2BytesPerChar; // 0x44
	private bool m_isMemoryStream; // 0x45
	private bool m_leaveOpen; // 0x46

	// Properties
	public virtual Stream BaseStream { get; }

	// Methods

	// RVA: 0x1E1C6EC Offset: 0x1E1C6EC VA: 0x1E1C6EC
	public void .ctor(Stream input) { }

	// RVA: 0x1E1C9B8 Offset: 0x1E1C9B8 VA: 0x1E1C9B8
	public void .ctor(Stream input, Encoding encoding) { }

	// RVA: 0x1E1C764 Offset: 0x1E1C764 VA: 0x1E1C764
	public void .ctor(Stream input, Encoding encoding, bool leaveOpen) { }

	// RVA: 0x1E1C9C0 Offset: 0x1E1C9C0 VA: 0x1E1C9C0 Slot: 5
	public virtual Stream get_BaseStream() { }

	// RVA: 0x1E1C9C8 Offset: 0x1E1C9C8 VA: 0x1E1C9C8 Slot: 6
	public virtual void Close() { }

	// RVA: 0x1E1C9D8 Offset: 0x1E1C9D8 VA: 0x1E1C9D8 Slot: 7
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1E1CA28 Offset: 0x1E1CA28 VA: 0x1E1CA28 Slot: 4
	public void Dispose() { }

	// RVA: 0x1E1CA38 Offset: 0x1E1CA38 VA: 0x1E1CA38 Slot: 8
	public virtual int Read() { }

	// RVA: 0x1E1CCE4 Offset: 0x1E1CCE4 VA: 0x1E1CCE4 Slot: 9
	public virtual bool ReadBoolean() { }

	// RVA: 0x1E1CD40 Offset: 0x1E1CD40 VA: 0x1E1CD40 Slot: 10
	public virtual byte ReadByte() { }

	[CLSCompliantAttribute] // RVA: 0xD997B0 Offset: 0xD997B0 VA: 0xD997B0
	// RVA: 0x1E1CD9C Offset: 0x1E1CD9C VA: 0x1E1CD9C Slot: 11
	public virtual sbyte ReadSByte() { }

	// RVA: 0x1E1CDF0 Offset: 0x1E1CDF0 VA: 0x1E1CDF0 Slot: 12
	public virtual char ReadChar() { }

	// RVA: 0x1E1CE2C Offset: 0x1E1CE2C VA: 0x1E1CE2C Slot: 13
	public virtual short ReadInt16() { }

	[CLSCompliantAttribute] // RVA: 0xD997C4 Offset: 0xD997C4 VA: 0xD997C4
	// RVA: 0x1E1CE88 Offset: 0x1E1CE88 VA: 0x1E1CE88 Slot: 14
	public virtual ushort ReadUInt16() { }

	// RVA: 0x1E1CEE4 Offset: 0x1E1CEE4 VA: 0x1E1CEE4 Slot: 15
	public virtual int ReadInt32() { }

	[CLSCompliantAttribute] // RVA: 0xD997D8 Offset: 0xD997D8 VA: 0xD997D8
	// RVA: 0x1E1CFF0 Offset: 0x1E1CFF0 VA: 0x1E1CFF0 Slot: 16
	public virtual uint ReadUInt32() { }

	// RVA: 0x1E1D074 Offset: 0x1E1D074 VA: 0x1E1D074 Slot: 17
	public virtual long ReadInt64() { }

	[CLSCompliantAttribute] // RVA: 0xD997EC Offset: 0xD997EC VA: 0xD997EC
	// RVA: 0x1E1D138 Offset: 0x1E1D138 VA: 0x1E1D138 Slot: 18
	public virtual ulong ReadUInt64() { }

	// RVA: 0x1E1D1FC Offset: 0x1E1D1FC VA: 0x1E1D1FC Slot: 19
	public virtual float ReadSingle() { }

	// RVA: 0x1E1D238 Offset: 0x1E1D238 VA: 0x1E1D238 Slot: 20
	public virtual double ReadDouble() { }

	// RVA: 0x1E1D274 Offset: 0x1E1D274 VA: 0x1E1D274 Slot: 21
	public virtual Decimal ReadDecimal() { }

	// RVA: 0x1E1D3C8 Offset: 0x1E1D3C8 VA: 0x1E1D3C8 Slot: 22
	public virtual string ReadString() { }

	// RVA: 0x1E1D720 Offset: 0x1E1D720 VA: 0x1E1D720
	private int InternalReadChars(char[] buffer, int index, int count) { }

	// RVA: 0x1E1CA68 Offset: 0x1E1CA68 VA: 0x1E1CA68
	private int InternalReadOneChar() { }

	// RVA: 0x1E1DA00 Offset: 0x1E1DA00 VA: 0x1E1DA00 Slot: 23
	public virtual char[] ReadChars(int count) { }

	// RVA: 0x1E1DB60 Offset: 0x1E1DB60 VA: 0x1E1DB60 Slot: 24
	public virtual int Read(byte[] buffer, int index, int count) { }

	// RVA: 0x1E1DD28 Offset: 0x1E1DD28 VA: 0x1E1DD28 Slot: 25
	public virtual byte[] ReadBytes(int count) { }

	// RVA: 0x1E1DEC0 Offset: 0x1E1DEC0 VA: 0x1E1DEC0 Slot: 26
	protected virtual void FillBuffer(int numBytes) { }

	// RVA: 0x1E1D650 Offset: 0x1E1D650 VA: 0x1E1D650
	protected internal int Read7BitEncodedInt() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FD6C Offset: 0xD8FD6C VA: 0xD8FD6C
[Serializable]
