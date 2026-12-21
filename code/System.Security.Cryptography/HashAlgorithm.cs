// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83788-83868

public abstract class HashAlgorithm : IDisposable, ICryptoTransform // TypeDefIndex: 986
{
	// Fields
	protected int HashSizeValue; // 0x10
	protected internal byte[] HashValue; // 0x18
	protected int State; // 0x20
	private bool m_bDisposed; // 0x24

	// Properties
	public virtual int HashSize { get; }
	public virtual byte[] Hash { get; }
	public virtual int InputBlockSize { get; }
	public virtual int OutputBlockSize { get; }
	public virtual bool CanTransformMultipleBlocks { get; }
	public virtual bool CanReuseTransform { get; }

	// Methods

	// RVA: 0x22D463C Offset: 0x22D463C VA: 0x22D463C
	protected void .ctor() { }

	// RVA: 0x22D4644 Offset: 0x22D4644 VA: 0x22D4644 Slot: 11
	public virtual int get_HashSize() { }

	// RVA: 0x22D464C Offset: 0x22D464C VA: 0x22D464C Slot: 12
	public virtual byte[] get_Hash() { }

	// RVA: 0x22D475C Offset: 0x22D475C VA: 0x22D475C
	public static HashAlgorithm Create() { }

	// RVA: 0x22D1550 Offset: 0x22D1550 VA: 0x22D1550
	public static HashAlgorithm Create(string hashName) { }

	// RVA: 0x22D0F7C Offset: 0x22D0F7C VA: 0x22D0F7C
	public byte[] ComputeHash(Stream inputStream) { }

	// RVA: 0x22D0B58 Offset: 0x22D0B58 VA: 0x22D0B58
	public byte[] ComputeHash(byte[] buffer) { }

	// RVA: 0x22D0D0C Offset: 0x22D0D0C VA: 0x22D0D0C
	public byte[] ComputeHash(byte[] buffer, int offset, int count) { }

	// RVA: 0x22D47B8 Offset: 0x22D47B8 VA: 0x22D47B8 Slot: 13
	public virtual int get_InputBlockSize() { }

	// RVA: 0x22D47C0 Offset: 0x22D47C0 VA: 0x22D47C0 Slot: 14
	public virtual int get_OutputBlockSize() { }

	// RVA: 0x22D47C8 Offset: 0x22D47C8 VA: 0x22D47C8 Slot: 15
	public virtual bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x22D47D0 Offset: 0x22D47D0 VA: 0x22D47D0 Slot: 16
	public virtual bool get_CanReuseTransform() { }

	// RVA: 0x22D3440 Offset: 0x22D3440 VA: 0x22D3440 Slot: 9
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x22D3780 Offset: 0x22D3780 VA: 0x22D3780 Slot: 10
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x22D47D8 Offset: 0x22D47D8 VA: 0x22D47D8 Slot: 4
	public void Dispose() { }

	// RVA: 0x22D4858 Offset: 0x22D4858 VA: 0x22D4858
	public void Clear() { }

	// RVA: 0x22D48FC Offset: 0x22D48FC VA: 0x22D48FC Slot: 17
	protected virtual void Dispose(bool disposing) { }

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void Initialize();

	// RVA: -1 Offset: -1 Slot: 19
	protected abstract void HashCore(byte[] array, int ibStart, int cbSize);

	// RVA: -1 Offset: -1 Slot: 20
	protected abstract byte[] HashFinal();
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91358 Offset: 0xD91358 VA: 0xD91358
