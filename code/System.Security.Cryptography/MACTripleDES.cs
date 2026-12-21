// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84113-84157

public class MACTripleDES : KeyedHashAlgorithm // TypeDefIndex: 996
{
	// Fields
	private ICryptoTransform m_encryptor; // 0x30
	private CryptoStream _cs; // 0x38
	private TailStream _ts; // 0x40
	private const int m_bitsPerByte = 8;
	private int m_bytesPerBlock; // 0x48
	private TripleDES des; // 0x50

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C958 Offset: 0xD9C958 VA: 0xD9C958
	public PaddingMode Padding { get; set; }

	// Methods

	// RVA: 0x22D4EC8 Offset: 0x22D4EC8 VA: 0x22D4EC8
	public void .ctor() { }

	// RVA: 0x22D5024 Offset: 0x22D5024 VA: 0x22D5024
	public void .ctor(byte[] rgbKey) { }

	// RVA: 0x22D5084 Offset: 0x22D5084 VA: 0x22D5084
	public void .ctor(string strTripleDES, byte[] rgbKey) { }

	// RVA: 0x22D5240 Offset: 0x22D5240 VA: 0x22D5240 Slot: 18
	public override void Initialize() { }

	// RVA: 0x22D5248 Offset: 0x22D5248 VA: 0x22D5248
	public PaddingMode get_Padding() { }

	// RVA: 0x22D526C Offset: 0x22D526C VA: 0x22D526C
	public void set_Padding(PaddingMode value) { }

	// RVA: 0x22D532C Offset: 0x22D532C VA: 0x22D532C Slot: 19
	protected override void HashCore(byte[] rgbData, int ibStart, int cbSize) { }

	// RVA: 0x22D5494 Offset: 0x22D5494 VA: 0x22D5494 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x22D55D8 Offset: 0x22D55D8 VA: 0x22D55D8 Slot: 17
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.Security.Cryptography
