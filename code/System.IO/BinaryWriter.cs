// namespace: System.IO
// kind: class
// source: dump.cs lines 65996-66104

public class BinaryWriter : IDisposable // TypeDefIndex: 614
{
	// Fields
	public static readonly BinaryWriter Null; // 0x0
	protected Stream OutStream; // 0x10
	private byte[] _buffer; // 0x18
	private Encoding _encoding; // 0x20
	private Encoder _encoder; // 0x28
	[OptionalFieldAttribute] // RVA: 0xD960F4 Offset: 0xD960F4 VA: 0xD960F4
	private bool _leaveOpen; // 0x30
	private byte[] _largeByteBuffer; // 0x38
	private int _maxChars; // 0x40

	// Properties
	public virtual Stream BaseStream { get; }

	// Methods

	// RVA: 0x1E1E030 Offset: 0x1E1E030 VA: 0x1E1E030
	protected void .ctor() { }

	// RVA: 0x1E1E10C Offset: 0x1E1E10C VA: 0x1E1E10C
	public void .ctor(Stream output) { }

	// RVA: 0x1E1E2F4 Offset: 0x1E1E2F4 VA: 0x1E1E2F4
	public void .ctor(Stream output, Encoding encoding) { }

	// RVA: 0x1E1E18C Offset: 0x1E1E18C VA: 0x1E1E18C
	public void .ctor(Stream output, Encoding encoding, bool leaveOpen) { }

	// RVA: 0x1E1E2FC Offset: 0x1E1E2FC VA: 0x1E1E2FC Slot: 5
	public virtual void Close() { }

	// RVA: 0x1E1E30C Offset: 0x1E1E30C VA: 0x1E1E30C Slot: 6
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1E1E350 Offset: 0x1E1E350 VA: 0x1E1E350 Slot: 4
	public void Dispose() { }

	// RVA: 0x1E1E360 Offset: 0x1E1E360 VA: 0x1E1E360 Slot: 7
	public virtual Stream get_BaseStream() { }

	// RVA: 0x1E1E38C Offset: 0x1E1E38C VA: 0x1E1E38C Slot: 8
	public virtual void Flush() { }

	// RVA: 0x1E1E3B0 Offset: 0x1E1E3B0 VA: 0x1E1E3B0 Slot: 9
	public virtual void Write(bool value) { }

	// RVA: 0x1E1E40C Offset: 0x1E1E40C VA: 0x1E1E40C Slot: 10
	public virtual void Write(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD99800 Offset: 0xD99800 VA: 0xD99800
	// RVA: 0x1E1E430 Offset: 0x1E1E430 VA: 0x1E1E430 Slot: 11
	public virtual void Write(sbyte value) { }

	// RVA: 0x1E1E454 Offset: 0x1E1E454 VA: 0x1E1E454 Slot: 12
	public virtual void Write(byte[] buffer) { }

	// RVA: 0x1E1E504 Offset: 0x1E1E504 VA: 0x1E1E504 Slot: 13
	public virtual void Write(byte[] buffer, int index, int count) { }

	// RVA: 0x1E1E528 Offset: 0x1E1E528 VA: 0x1E1E528 Slot: 14
	public virtual void Write(char ch) { }

	// RVA: 0x1E1E65C Offset: 0x1E1E65C VA: 0x1E1E65C Slot: 15
	public virtual void Write(char[] chars) { }

	// RVA: 0x1E1E734 Offset: 0x1E1E734 VA: 0x1E1E734 Slot: 16
	public virtual void Write(double value) { }

	// RVA: 0x1E1E77C Offset: 0x1E1E77C VA: 0x1E1E77C Slot: 17
	public virtual void Write(Decimal value) { }

	// RVA: 0x1E1E828 Offset: 0x1E1E828 VA: 0x1E1E828 Slot: 18
	public virtual void Write(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD99814 Offset: 0xD99814 VA: 0xD99814
	// RVA: 0x1E1E89C Offset: 0x1E1E89C VA: 0x1E1E89C Slot: 19
	public virtual void Write(ushort value) { }

	// RVA: 0x1E1E910 Offset: 0x1E1E910 VA: 0x1E1E910 Slot: 20
	public virtual void Write(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD99828 Offset: 0xD99828 VA: 0xD99828
	// RVA: 0x1E1E9BC Offset: 0x1E1E9BC VA: 0x1E1E9BC Slot: 21
	public virtual void Write(uint value) { }

	// RVA: 0x1E1EA68 Offset: 0x1E1EA68 VA: 0x1E1EA68 Slot: 22
	public virtual void Write(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD9983C Offset: 0xD9983C VA: 0xD9983C
	// RVA: 0x1E1EB84 Offset: 0x1E1EB84 VA: 0x1E1EB84 Slot: 23
	public virtual void Write(ulong value) { }

	// RVA: 0x1E1ECA0 Offset: 0x1E1ECA0 VA: 0x1E1ECA0 Slot: 24
	public virtual void Write(float value) { }

	// RVA: 0x1E1ECE8 Offset: 0x1E1ECE8 VA: 0x1E1ECE8 Slot: 25
	public virtual void Write(string value) { }

	// RVA: 0x1E1EF7C Offset: 0x1E1EF7C VA: 0x1E1EF7C
	protected void Write7BitEncodedInt(int value) { }

	// RVA: 0x1E1EFE0 Offset: 0x1E1EFE0 VA: 0x1E1EFE0
	private static void .cctor() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FD80 Offset: 0xD8FD80 VA: 0xD8FD80
