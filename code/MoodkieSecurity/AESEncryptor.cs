// namespace: MoodkieSecurity
// kind: class
// source: dump.cs lines 433240-433291

public class AESEncryptor // TypeDefIndex: 8084
{
	// Fields
	private string fPassword; // 0x10
	private AESBits fEncryptionBits; // 0x18
	private byte[] fSalt; // 0x20

	// Properties
	public string Password { get; set; }
	public AESBits EncryptionBits { get; set; }
	public byte[] Salt { get; set; }

	// Methods

	// RVA: 0x1EA2104 Offset: 0x1EA2104 VA: 0x1EA2104
	public void .ctor(string password, AESBits encryptionBits) { }

	// RVA: 0x1EACACC Offset: 0x1EACACC VA: 0x1EACACC
	public void .ctor(string password, AESBits encryptionBits, byte[] salt) { }

	// RVA: 0x1EACB70 Offset: 0x1EACB70 VA: 0x1EACB70
	private byte[] Encrypt(byte[] data, byte[] key, byte[] iV) { }

	// RVA: 0x1EA2198 Offset: 0x1EA2198 VA: 0x1EA2198
	public byte[] Encrypt(byte[] data) { }

	// RVA: 0x1EACCC0 Offset: 0x1EACCC0 VA: 0x1EACCC0
	private byte[] Decrypt(byte[] data, byte[] key, byte[] iv) { }

	// RVA: 0x1EACE10 Offset: 0x1EACE10 VA: 0x1EACE10
	public byte[] Decrypt(byte[] data) { }

	// RVA: 0x1EACF24 Offset: 0x1EACF24 VA: 0x1EACF24
	public string get_Password() { }

	// RVA: 0x1EACF2C Offset: 0x1EACF2C VA: 0x1EACF2C
	public void set_Password(string value) { }

	// RVA: 0x1EACF34 Offset: 0x1EACF34 VA: 0x1EACF34
	public AESBits get_EncryptionBits() { }

	// RVA: 0x1EACF3C Offset: 0x1EACF3C VA: 0x1EACF3C
	public void set_EncryptionBits(AESBits value) { }

	// RVA: 0x1EACF44 Offset: 0x1EACF44 VA: 0x1EACF44
	public byte[] get_Salt() { }

	// RVA: 0x1EACF4C Offset: 0x1EACF4C VA: 0x1EACF4C
	public void set_Salt(byte[] value) { }
}

// Namespace: MoodkieSecurity
