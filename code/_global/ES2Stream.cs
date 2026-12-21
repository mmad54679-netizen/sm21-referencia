// namespace: (global)
// kind: class
// source: dump.cs lines 418264-418317

public abstract class ES2Stream // TypeDefIndex: 7722
{
	// Fields
	public ES2Settings settings; // 0x10
	public Stream stream; // 0x18

	// Properties
	public long Length { get; set; }
	public long Position { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Store();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool MayRequireOverwrite();

	// RVA: 0x222D5C4 Offset: 0x222D5C4 VA: 0x222D5C4
	public long get_Length() { }

	// RVA: 0x2230598 Offset: 0x2230598 VA: 0x2230598
	public void set_Length(long value) { }

	// RVA: 0x2226698 Offset: 0x2226698 VA: 0x2226698
	public long get_Position() { }

	// RVA: 0x2226BE4 Offset: 0x2226BE4 VA: 0x2226BE4
	public void set_Position(long value) { }

	// RVA: 0x222D788 Offset: 0x222D788 VA: 0x222D788
	public byte[] ReadBytes(int count) { }

	// RVA: 0x222BE58 Offset: 0x222BE58 VA: 0x222BE58 Slot: 6
	public virtual byte[] ReadAllBytes() { }

	// RVA: 0x2229C20 Offset: 0x2229C20 VA: 0x2229C20
	protected void WriteToStreamFast(Stream writableStream) { }

	[EditorBrowsableAttribute] // RVA: 0xE34800 Offset: 0xE34800 VA: 0xE34800
	// RVA: 0x2229C90 Offset: 0x2229C90 VA: 0x2229C90
	protected void WriteToStreamLowMemory(Stream writableStream) { }

	// RVA: 0x222EFB8 Offset: 0x222EFB8 VA: 0x222EFB8
	public static ES2Stream Create(byte[] bytes, ES2Settings settings) { }

	// RVA: 0x222EE64 Offset: 0x222EE64 VA: 0x222EE64
	public static ES2Stream Create(ES2Settings settings, ES2Stream.Operation operation) { }

	// RVA: 0x22298CC Offset: 0x22298CC VA: 0x22298CC
	protected void .ctor() { }
}

// Namespace: 
