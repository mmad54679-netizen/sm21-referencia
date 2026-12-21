// namespace: System.Security
// kind: class
// source: dump.cs lines 81673-81711

public sealed class SecureString : IDisposable // TypeDefIndex: 916
{
	// Fields
	private int length; // 0x10
	private bool disposed; // 0x14
	private byte[] data; // 0x18

	// Properties
	public int Length { get; }

	// Methods

	// RVA: 0x2076F00 Offset: 0x2076F00 VA: 0x2076F00
	public void .ctor() { }

	[CLSCompliantAttribute] // RVA: 0xD9A664 Offset: 0xD9A664 VA: 0xD9A664
	// RVA: 0x20770A0 Offset: 0x20770A0 VA: 0x20770A0
	public void .ctor(char* value, int length) { }

	// RVA: 0x2077208 Offset: 0x2077208 VA: 0x2077208
	public int get_Length() { }

	// RVA: 0x2077290 Offset: 0x2077290 VA: 0x2077290 Slot: 4
	public void Dispose() { }

	// RVA: 0x2077204 Offset: 0x2077204 VA: 0x2077204
	private void Encrypt() { }

	// RVA: 0x20772D4 Offset: 0x20772D4 VA: 0x20772D4
	private void Decrypt() { }

	// RVA: 0x2076F30 Offset: 0x2076F30 VA: 0x2076F30
	private void Alloc(int length, bool realloc) { }

	// RVA: 0x20772D8 Offset: 0x20772D8 VA: 0x20772D8
	internal byte[] GetBuffer() { }
}

// Namespace: System.Security
