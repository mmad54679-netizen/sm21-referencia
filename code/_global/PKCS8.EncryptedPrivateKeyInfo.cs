// namespace: (global)
// kind: class
// source: dump.cs lines 2396-2434

public class PKCS8.EncryptedPrivateKeyInfo // TypeDefIndex: 70
{
	// Fields
	private string _algorithm; // 0x10
	private byte[] _salt; // 0x18
	private int _iterations; // 0x20
	private byte[] _data; // 0x28

	// Properties
	public string Algorithm { get; }
	public byte[] EncryptedData { get; }
	public byte[] Salt { get; }
	public int IterationCount { get; }

	// Methods

	// RVA: 0x21DEBD0 Offset: 0x21DEBD0 VA: 0x21DEBD0
	public void .ctor() { }

	// RVA: 0x21DEBD8 Offset: 0x21DEBD8 VA: 0x21DEBD8
	public void .ctor(byte[] data) { }

	// RVA: 0x21DEE90 Offset: 0x21DEE90 VA: 0x21DEE90
	public string get_Algorithm() { }

	// RVA: 0x21DEE98 Offset: 0x21DEE98 VA: 0x21DEE98
	public byte[] get_EncryptedData() { }

	// RVA: 0x21DEF14 Offset: 0x21DEF14 VA: 0x21DEF14
	public byte[] get_Salt() { }

	// RVA: 0x21DEFD8 Offset: 0x21DEFD8 VA: 0x21DEFD8
	public int get_IterationCount() { }

	// RVA: 0x21DEC08 Offset: 0x21DEC08 VA: 0x21DEC08
	private void Decode(byte[] data) { }
}

// Namespace: Mono.Security.Cryptography
