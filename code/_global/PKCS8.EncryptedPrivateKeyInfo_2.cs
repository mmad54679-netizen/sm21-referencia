// namespace: (global)
// kind: class
// source: dump.cs lines 172366-172404

public class PKCS8.EncryptedPrivateKeyInfo // TypeDefIndex: 1668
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

	// RVA: 0x256D2B8 Offset: 0x256D2B8 VA: 0x256D2B8
	public void .ctor() { }

	// RVA: 0x256D2C0 Offset: 0x256D2C0 VA: 0x256D2C0
	public void .ctor(byte[] data) { }

	// RVA: 0x256D570 Offset: 0x256D570 VA: 0x256D570
	public string get_Algorithm() { }

	// RVA: 0x256D578 Offset: 0x256D578 VA: 0x256D578
	public byte[] get_EncryptedData() { }

	// RVA: 0x256D5F4 Offset: 0x256D5F4 VA: 0x256D5F4
	public byte[] get_Salt() { }

	// RVA: 0x256D6B8 Offset: 0x256D6B8 VA: 0x256D6B8
	public int get_IterationCount() { }

	// RVA: 0x256D2F0 Offset: 0x256D2F0 VA: 0x256D2F0
	private void Decode(byte[] data) { }
}

// Namespace: Mono.Security.Cryptography
