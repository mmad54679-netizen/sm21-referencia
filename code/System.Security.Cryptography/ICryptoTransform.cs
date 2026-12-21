// namespace: System.Security.Cryptography
// kind: interface
// source: dump.cs lines 84051-84081

public interface ICryptoTransform : IDisposable // TypeDefIndex: 994
{
	// Properties
	public abstract int InputBlockSize { get; }
	public abstract int OutputBlockSize { get; }
	public abstract bool CanTransformMultipleBlocks { get; }
	public abstract bool CanReuseTransform { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract int get_InputBlockSize();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract int get_OutputBlockSize();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool get_CanTransformMultipleBlocks();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract bool get_CanReuseTransform();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount);
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD913F8 Offset: 0xD913F8 VA: 0xD913F8
