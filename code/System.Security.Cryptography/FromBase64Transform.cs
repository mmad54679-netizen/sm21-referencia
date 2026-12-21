// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83109-83169

public class FromBase64Transform : ICryptoTransform, IDisposable // TypeDefIndex: 966
{
	// Fields
	private byte[] _inputBuffer; // 0x10
	private int _inputIndex; // 0x18
	private FromBase64TransformMode _whitespaces; // 0x1C

	// Properties
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }
	public bool CanTransformMultipleBlocks { get; }
	public virtual bool CanReuseTransform { get; }

	// Methods

	// RVA: 0x22D2388 Offset: 0x22D2388 VA: 0x22D2388
	public void .ctor() { }

	// RVA: 0x22D2390 Offset: 0x22D2390 VA: 0x22D2390
	public void .ctor(FromBase64TransformMode whitespaces) { }

	// RVA: 0x22D2404 Offset: 0x22D2404 VA: 0x22D2404 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x22D240C Offset: 0x22D240C VA: 0x22D240C Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x22D2414 Offset: 0x22D2414 VA: 0x22D2414 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x22D241C Offset: 0x22D241C VA: 0x22D241C Slot: 11
	public virtual bool get_CanReuseTransform() { }

	// RVA: 0x22D2424 Offset: 0x22D2424 VA: 0x22D2424 Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x22D295C Offset: 0x22D295C VA: 0x22D295C Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x22D278C Offset: 0x22D278C VA: 0x22D278C
	private byte[] DiscardWhiteSpaces(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x22D2CA4 Offset: 0x22D2CA4 VA: 0x22D2CA4 Slot: 10
	public void Dispose() { }

	// RVA: 0x22D2C9C Offset: 0x22D2C9C VA: 0x22D2C9C
	private void Reset() { }

	// RVA: 0x22D2D20 Offset: 0x22D2D20 VA: 0x22D2D20
	public void Clear() { }

	// RVA: 0x22D2D24 Offset: 0x22D2D24 VA: 0x22D2D24 Slot: 12
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x22D2D64 Offset: 0x22D2D64 VA: 0x22D2D64 Slot: 1
	protected override void Finalize() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD911BC Offset: 0xD911BC VA: 0xD911BC
[Serializable]
