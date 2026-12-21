// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2563-2658

internal abstract class SymmetricTransform : ICryptoTransform, IDisposable // TypeDefIndex: 74
{
	// Fields
	protected SymmetricAlgorithm algo; // 0x10
	protected bool encrypt; // 0x18
	protected int BlockSizeByte; // 0x1C
	protected byte[] temp; // 0x20
	protected byte[] temp2; // 0x28
	private byte[] workBuff; // 0x30
	private byte[] workout; // 0x38
	protected PaddingMode padmode; // 0x40
	protected int FeedBackByte; // 0x44
	private bool m_disposed; // 0x48
	protected bool lastBlock; // 0x49
	private RandomNumberGenerator _rng; // 0x50

	// Properties
	public virtual bool CanTransformMultipleBlocks { get; }
	public virtual bool CanReuseTransform { get; }
	public virtual int InputBlockSize { get; }
	public virtual int OutputBlockSize { get; }
	private bool KeepLastBlock { get; }

	// Methods

	// RVA: 0x21E1DE8 Offset: 0x21E1DE8 VA: 0x21E1DE8
	public void .ctor(SymmetricAlgorithm symmAlgo, bool encryption, byte[] rgbIV) { }

	// RVA: 0x21E20AC Offset: 0x21E20AC VA: 0x21E20AC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x21E2120 Offset: 0x21E2120 VA: 0x21E2120 Slot: 10
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21E219C Offset: 0x21E219C VA: 0x21E219C Slot: 11
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x21E2200 Offset: 0x21E2200 VA: 0x21E2200 Slot: 12
	public virtual bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x21E2208 Offset: 0x21E2208 VA: 0x21E2208 Slot: 13
	public virtual bool get_CanReuseTransform() { }

	// RVA: 0x21E2210 Offset: 0x21E2210 VA: 0x21E2210 Slot: 14
	public virtual int get_InputBlockSize() { }

	// RVA: 0x21E2218 Offset: 0x21E2218 VA: 0x21E2218 Slot: 15
	public virtual int get_OutputBlockSize() { }

	// RVA: 0x21E2220 Offset: 0x21E2220 VA: 0x21E2220 Slot: 16
	protected virtual void Transform(byte[] input, byte[] output) { }

	// RVA: -1 Offset: -1 Slot: 17
	protected abstract void ECB(byte[] input, byte[] output);

	// RVA: 0x21E23D4 Offset: 0x21E23D4 VA: 0x21E23D4 Slot: 18
	protected virtual void CBC(byte[] input, byte[] output) { }

	// RVA: 0x21E254C Offset: 0x21E254C VA: 0x21E254C Slot: 19
	protected virtual void CFB(byte[] input, byte[] output) { }

	// RVA: 0x21E2728 Offset: 0x21E2728 VA: 0x21E2728 Slot: 20
	protected virtual void OFB(byte[] input, byte[] output) { }

	// RVA: 0x21E2794 Offset: 0x21E2794 VA: 0x21E2794 Slot: 21
	protected virtual void CTS(byte[] input, byte[] output) { }

	// RVA: 0x21E2800 Offset: 0x21E2800 VA: 0x21E2800
	private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x21E2958 Offset: 0x21E2958 VA: 0x21E2958 Slot: 22
	public virtual int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x21E2B70 Offset: 0x21E2B70 VA: 0x21E2B70
	private bool get_KeepLastBlock() { }

	// RVA: 0x21E2B94 Offset: 0x21E2B94 VA: 0x21E2B94
	private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x21E2D74 Offset: 0x21E2D74 VA: 0x21E2D74
	private void Random(byte[] buffer, int start, int length) { }

	// RVA: 0x21E2E34 Offset: 0x21E2E34 VA: 0x21E2E34
	private void ThrowBadPaddingException(PaddingMode padding, int length, int position) { }

	// RVA: 0x21E2FA0 Offset: 0x21E2FA0 VA: 0x21E2FA0 Slot: 23
	protected virtual byte[] FinalEncrypt(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x21E3244 Offset: 0x21E3244 VA: 0x21E3244 Slot: 24
	protected virtual byte[] FinalDecrypt(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x21E34F8 Offset: 0x21E34F8 VA: 0x21E34F8 Slot: 25
	public virtual byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }
}

// Namespace: Mono.Security.Cryptography
