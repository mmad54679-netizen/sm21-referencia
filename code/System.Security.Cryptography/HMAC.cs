// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83869-83937

public abstract class HMAC : KeyedHashAlgorithm // TypeDefIndex: 987
{
	// Fields
	private int blockSizeValue; // 0x30
	internal string m_hashName; // 0x38
	internal HashAlgorithm m_hash1; // 0x40
	internal HashAlgorithm m_hash2; // 0x48
	private byte[] m_inner; // 0x50
	private byte[] m_outer; // 0x58
	private bool m_hashing; // 0x60

	// Properties
	protected int BlockSizeValue { get; set; }
	public override byte[] Key { get; set; }
	public string HashName { get; set; }

	// Methods

	// RVA: 0x22D2DD8 Offset: 0x22D2DD8 VA: 0x22D2DD8
	protected int get_BlockSizeValue() { }

	// RVA: 0x22D2DE0 Offset: 0x22D2DE0 VA: 0x22D2DE0
	protected void set_BlockSizeValue(int value) { }

	// RVA: 0x22D2DE8 Offset: 0x22D2DE8 VA: 0x22D2DE8
	private void UpdateIOPadBuffers() { }

	// RVA: 0x22D2F64 Offset: 0x22D2F64 VA: 0x22D2F64
	internal void InitializeKey(byte[] key) { }

	// RVA: 0x22D3020 Offset: 0x22D3020 VA: 0x22D3020 Slot: 21
	public override byte[] get_Key() { }

	// RVA: 0x22D30A0 Offset: 0x22D30A0 VA: 0x22D30A0 Slot: 22
	public override void set_Key(byte[] value) { }

	// RVA: 0x22D3148 Offset: 0x22D3148 VA: 0x22D3148
	public string get_HashName() { }

	// RVA: 0x22D3150 Offset: 0x22D3150 VA: 0x22D3150
	public void set_HashName(string value) { }

	// RVA: 0x22D3210 Offset: 0x22D3210 VA: 0x22D3210
	public static HMAC Create() { }

	// RVA: 0x22D32E0 Offset: 0x22D32E0 VA: 0x22D32E0
	public static HMAC Create(string algorithmName) { }

	// RVA: 0x22D3368 Offset: 0x22D3368 VA: 0x22D3368 Slot: 18
	public override void Initialize() { }

	// RVA: 0x22D33BC Offset: 0x22D33BC VA: 0x22D33BC Slot: 19
	protected override void HashCore(byte[] rgb, int ib, int cb) { }

	// RVA: 0x22D3638 Offset: 0x22D3638 VA: 0x22D3638 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x22D39B4 Offset: 0x22D39B4 VA: 0x22D39B4 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x22D3B7C Offset: 0x22D3B7C VA: 0x22D3B7C
	internal static HashAlgorithm GetHashAlgorithmWithFipsFallback(Func<HashAlgorithm> createStandardHashAlgorithmCallback, Func<HashAlgorithm> createFipsHashAlgorithmCallback) { }

	// RVA: 0x22D3CE0 Offset: 0x22D3CE0 VA: 0x22D3CE0
	protected void .ctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9136C Offset: 0xD9136C VA: 0xD9136C
