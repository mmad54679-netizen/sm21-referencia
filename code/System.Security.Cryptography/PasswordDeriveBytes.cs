// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84254-84340

public class PasswordDeriveBytes : DeriveBytes // TypeDefIndex: 1000
{
	// Fields
	private int _extraCount; // 0x10
	private int _prefix; // 0x14
	private int _iterations; // 0x18
	private byte[] _baseValue; // 0x20
	private byte[] _extra; // 0x28
	private byte[] _salt; // 0x30
	private string _hashName; // 0x38
	private byte[] _password; // 0x40
	private HashAlgorithm _hash; // 0x48

	// Properties
	public string HashName { get; set; }
	public int IterationCount { get; set; }
	public byte[] Salt { get; set; }

	// Methods

	// RVA: 0x22D6CC8 Offset: 0x22D6CC8 VA: 0x22D6CC8
	public void .ctor(string strPassword, byte[] rgbSalt) { }

	// RVA: 0x22D6DC8 Offset: 0x22D6DC8 VA: 0x22D6DC8
	public void .ctor(byte[] password, byte[] salt) { }

	// RVA: 0x22D6EB8 Offset: 0x22D6EB8 VA: 0x22D6EB8
	public void .ctor(string strPassword, byte[] rgbSalt, string strHashName, int iterations) { }

	// RVA: 0x22D7008 Offset: 0x22D7008 VA: 0x22D7008
	public void .ctor(byte[] password, byte[] salt, string hashName, int iterations) { }

	// RVA: 0x22D6D4C Offset: 0x22D6D4C VA: 0x22D6D4C
	public void .ctor(string strPassword, byte[] rgbSalt, CspParameters cspParams) { }

	// RVA: 0x22D6E4C Offset: 0x22D6E4C VA: 0x22D6E4C
	public void .ctor(byte[] password, byte[] salt, CspParameters cspParams) { }

	// RVA: 0x22D6F54 Offset: 0x22D6F54 VA: 0x22D6F54
	public void .ctor(string strPassword, byte[] rgbSalt, string strHashName, int iterations, CspParameters cspParams) { }

	// RVA: 0x22D709C Offset: 0x22D709C VA: 0x22D709C
	public void .ctor(byte[] password, byte[] salt, string hashName, int iterations, CspParameters cspParams) { }

	// RVA: 0x22D74A4 Offset: 0x22D74A4 VA: 0x22D74A4
	public string get_HashName() { }

	// RVA: 0x22D7370 Offset: 0x22D7370 VA: 0x22D7370
	public void set_HashName(string value) { }

	// RVA: 0x22D74AC Offset: 0x22D74AC VA: 0x22D74AC
	public int get_IterationCount() { }

	// RVA: 0x22D7108 Offset: 0x22D7108 VA: 0x22D7108
	public void set_IterationCount(int value) { }

	// RVA: 0x22D74B4 Offset: 0x22D74B4 VA: 0x22D74B4
	public byte[] get_Salt() { }

	// RVA: 0x22D7244 Offset: 0x22D7244 VA: 0x22D7244
	public void set_Salt(byte[] value) { }

	[ObsoleteAttribute] // RVA: 0xD9A8D0 Offset: 0xD9A8D0 VA: 0xD9A8D0
	// RVA: 0x22D7530 Offset: 0x22D7530 VA: 0x22D7530 Slot: 5
	public override byte[] GetBytes(int cb) { }

	// RVA: 0x22D7CA8 Offset: 0x22D7CA8 VA: 0x22D7CA8 Slot: 6
	public override void Reset() { }

	// RVA: 0x22D7CB4 Offset: 0x22D7CB4 VA: 0x22D7CB4 Slot: 7
	protected override void Dispose(bool disposing) { }

	// RVA: 0x22D7D40 Offset: 0x22D7D40 VA: 0x22D7D40
	public byte[] CryptDeriveKey(string algname, string alghashname, int keySize, byte[] rgbIV) { }

	// RVA: 0x22D76B4 Offset: 0x22D76B4 VA: 0x22D76B4
	private byte[] ComputeBaseValue() { }

	// RVA: 0x22D7830 Offset: 0x22D7830 VA: 0x22D7830
	private byte[] ComputeBytes(int cb) { }

	// RVA: 0x22D7E00 Offset: 0x22D7E00 VA: 0x22D7E00
	private void HashPrefix(CryptoStream cs) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9145C Offset: 0xD9145C VA: 0xD9145C
