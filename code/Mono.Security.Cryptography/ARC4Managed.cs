// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 1897-1970

internal class ARC4Managed : RC4, ICryptoTransform, IDisposable // TypeDefIndex: 59
{
	// Fields
	private byte[] key; // 0x48
	private byte[] state; // 0x50
	private byte x; // 0x58
	private byte y; // 0x59
	private bool m_disposed; // 0x5A

	// Properties
	public override byte[] Key { get; set; }
	public bool CanReuseTransform { get; }
	public bool CanTransformMultipleBlocks { get; }
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }

	// Methods

	// RVA: 0x21D5298 Offset: 0x21D5298 VA: 0x21D5298
	public void .ctor() { }

	// RVA: 0x21D53B4 Offset: 0x21D53B4 VA: 0x21D53B4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x21D5428 Offset: 0x21D5428 VA: 0x21D5428 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x21D54E4 Offset: 0x21D54E4 VA: 0x21D54E4 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x21D5580 Offset: 0x21D5580 VA: 0x21D5580 Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x21D574C Offset: 0x21D574C VA: 0x21D574C Slot: 31
	public bool get_CanReuseTransform() { }

	// RVA: 0x21D5754 Offset: 0x21D5754 VA: 0x21D5754 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgvIV) { }

	// RVA: 0x21D5784 Offset: 0x21D5784 VA: 0x21D5784 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgvIV) { }

	// RVA: 0x21D57C0 Offset: 0x21D57C0 VA: 0x21D57C0 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x21D5824 Offset: 0x21D5824 VA: 0x21D5824 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x21D58C8 Offset: 0x21D58C8 VA: 0x21D58C8 Slot: 30
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x21D58D0 Offset: 0x21D58D0 VA: 0x21D58D0 Slot: 28
	public int get_InputBlockSize() { }

	// RVA: 0x21D58D8 Offset: 0x21D58D8 VA: 0x21D58D8 Slot: 29
	public int get_OutputBlockSize() { }

	// RVA: 0x21D5658 Offset: 0x21D5658 VA: 0x21D5658
	private void KeySetup(byte[] key) { }

	// RVA: 0x21D58E0 Offset: 0x21D58E0 VA: 0x21D58E0
	private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x21D5A38 Offset: 0x21D5A38 VA: 0x21D5A38 Slot: 32
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x21D5BB4 Offset: 0x21D5BB4 VA: 0x21D5BB4
	private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x21D5D0C Offset: 0x21D5D0C VA: 0x21D5D0C Slot: 33
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }
}

// Namespace: Mono.Security.Cryptography
