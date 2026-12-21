// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84483-84549

public class Rfc2898DeriveBytes : DeriveBytes // TypeDefIndex: 1005
{
	// Fields
	private byte[] m_buffer; // 0x10
	private byte[] m_salt; // 0x18
	private HMACSHA1 m_hmacsha1; // 0x20
	private byte[] m_password; // 0x28
	private uint m_iterations; // 0x30
	private uint m_block; // 0x34
	private int m_startIndex; // 0x38
	private int m_endIndex; // 0x3C
	private const int BlockSize = 20;

	// Properties
	public int IterationCount { get; set; }
	public byte[] Salt { get; set; }

	// Methods

	// RVA: 0x2493D78 Offset: 0x2493D78 VA: 0x2493D78
	public void .ctor(string password, int saltSize) { }

	// RVA: 0x2493D80 Offset: 0x2493D80 VA: 0x2493D80
	public void .ctor(string password, int saltSize, int iterations) { }

	// RVA: 0x2494260 Offset: 0x2494260 VA: 0x2494260
	public void .ctor(string password, byte[] salt) { }

	// RVA: 0x2494268 Offset: 0x2494268 VA: 0x2494268
	public void .ctor(string password, byte[] salt, int iterations) { }

	// RVA: 0x2494314 Offset: 0x2494314 VA: 0x2494314
	public void .ctor(byte[] password, byte[] salt, int iterations) { }

	// RVA: 0x24943C0 Offset: 0x24943C0 VA: 0x24943C0
	public int get_IterationCount() { }

	// RVA: 0x2494128 Offset: 0x2494128 VA: 0x2494128
	public void set_IterationCount(int value) { }

	// RVA: 0x24943C8 Offset: 0x24943C8 VA: 0x24943C8
	public byte[] get_Salt() { }

	// RVA: 0x2494000 Offset: 0x2494000 VA: 0x2494000
	public void set_Salt(byte[] value) { }

	// RVA: 0x2494448 Offset: 0x2494448 VA: 0x2494448 Slot: 5
	public override byte[] GetBytes(int cb) { }

	// RVA: 0x2494858 Offset: 0x2494858 VA: 0x2494858 Slot: 6
	public override void Reset() { }

	// RVA: 0x249485C Offset: 0x249485C VA: 0x249485C Slot: 7
	protected override void Dispose(bool disposing) { }

	// RVA: 0x24941E0 Offset: 0x24941E0 VA: 0x24941E0
	private void Initialize() { }

	// RVA: 0x249460C Offset: 0x249460C VA: 0x249460C
	private byte[] Func() { }

	// RVA: 0x2494A0C Offset: 0x2494A0C VA: 0x2494A0C
	public byte[] CryptDeriveKey(string algname, string alghashname, int keySize, byte[] rgbIV) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD914C0 Offset: 0xD914C0 VA: 0xD914C0
