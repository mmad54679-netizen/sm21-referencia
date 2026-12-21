// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 378377-378412

internal class Base64Encoder // TypeDefIndex: 6782
{
	// Fields
	private readonly char[] _charsLine; // 0x10
	private readonly TextWriter _writer; // 0x18
	[NullableAttribute] // RVA: 0xE15FBC Offset: 0xE15FBC VA: 0xE15FBC
	private byte[] _leftOverBytes; // 0x20
	private int _leftOverBytesCount; // 0x28

	// Methods

	// RVA: 0x2009F48 Offset: 0x2009F48 VA: 0x2009F48
	public void .ctor(TextWriter writer) { }

	// RVA: 0x2009FD4 Offset: 0x2009FD4 VA: 0x2009FD4
	private void ValidateEncode(byte[] buffer, int index, int count) { }

	// RVA: 0x200A0C4 Offset: 0x200A0C4 VA: 0x200A0C4
	public void Encode(byte[] buffer, int index, int count) { }

	// RVA: 0x200A34C Offset: 0x200A34C VA: 0x200A34C
	private void StoreLeftOverBytes(byte[] buffer, int index, ref int count) { }

	// RVA: 0x200A27C Offset: 0x200A27C VA: 0x200A27C
	private bool FulfillFromLeftover(byte[] buffer, int index, ref int count) { }

	// RVA: 0x200A484 Offset: 0x200A484 VA: 0x200A484
	public void Flush() { }

	// RVA: 0x200A328 Offset: 0x200A328 VA: 0x200A328
	private void WriteChars(char[] chars, int index, int count) { }
}

// Namespace: Newtonsoft.Json.Utilities
[NullableContextAttribute] // RVA: 0xE13228 Offset: 0xE13228 VA: 0xE13228
[NullableAttribute] // RVA: 0xE13228 Offset: 0xE13228 VA: 0xE13228
