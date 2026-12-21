// namespace: FSG.Utilities
// kind: class
// source: dump.cs lines 570840-570872

public sealed class Crypto // TypeDefIndex: 11533
{
	// Fields
	private readonly object cryptLock; // 0x10
	private readonly string pw; // 0x18
	private readonly byte[] salt; // 0x20
	private Aes aes; // 0x28
	private ICryptoTransform currentEncryptor; // 0x30
	private ICryptoTransform currentDecryptor; // 0x38

	// Properties
	private ICryptoTransform encryptor { get; }
	private ICryptoTransform decryptor { get; }

	// Methods

	// RVA: 0x16CCBC0 Offset: 0x16CCBC0 VA: 0x16CCBC0
	private ICryptoTransform get_encryptor() { }

	// RVA: 0x16CCCA0 Offset: 0x16CCCA0 VA: 0x16CCCA0
	private ICryptoTransform get_decryptor() { }

	// RVA: 0x16CCD80 Offset: 0x16CCD80 VA: 0x16CCD80
	public void .ctor(string pw, string salt) { }

	// RVA: 0x16CCF5C Offset: 0x16CCF5C VA: 0x16CCF5C
	public byte[] Encrypt(byte[] input) { }

	// RVA: 0x16CD26C Offset: 0x16CD26C VA: 0x16CD26C
	public byte[] Decrypt(byte[] input) { }
}

// Namespace: EasyAlphabetArabic
