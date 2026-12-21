// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83063-83108

public class ToBase64Transform : ICryptoTransform, IDisposable // TypeDefIndex: 965
{
	// Properties
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }
	public bool CanTransformMultipleBlocks { get; }
	public virtual bool CanReuseTransform { get; }

	// Methods

	// RVA: 0x249EA18 Offset: 0x249EA18 VA: 0x249EA18 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x249EA20 Offset: 0x249EA20 VA: 0x249EA20 Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x249EA28 Offset: 0x249EA28 VA: 0x249EA28 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x249EA30 Offset: 0x249EA30 VA: 0x249EA30 Slot: 11
	public virtual bool get_CanReuseTransform() { }

	// RVA: 0x249EA38 Offset: 0x249EA38 VA: 0x249EA38 Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x249EC8C Offset: 0x249EC8C VA: 0x249EC8C Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x249EE98 Offset: 0x249EE98 VA: 0x249EE98 Slot: 10
	public void Dispose() { }

	// RVA: 0x249EE9C Offset: 0x249EE9C VA: 0x249EE9C
	public void Clear() { }

	// RVA: 0x249EF18 Offset: 0x249EF18 VA: 0x249EF18 Slot: 12
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x249EF1C Offset: 0x249EF1C VA: 0x249EF1C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x249EF90 Offset: 0x249EF90 VA: 0x249EF90
	public void .ctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD911A8 Offset: 0xD911A8 VA: 0xD911A8
