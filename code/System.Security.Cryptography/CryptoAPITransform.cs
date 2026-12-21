// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86011-86064

public sealed class CryptoAPITransform : ICryptoTransform, IDisposable // TypeDefIndex: 1040
{
	// Fields
	private bool m_disposed; // 0x10

	// Properties
	public bool CanReuseTransform { get; }
	public bool CanTransformMultipleBlocks { get; }
	public int InputBlockSize { get; }
	public IntPtr KeyHandle { get; }
	public int OutputBlockSize { get; }

	// Methods

	// RVA: 0x1ED0F38 Offset: 0x1ED0F38 VA: 0x1ED0F38
	internal void .ctor() { }

	// RVA: 0x1ED0F60 Offset: 0x1ED0F60 VA: 0x1ED0F60 Slot: 7
	public bool get_CanReuseTransform() { }

	// RVA: 0x1ED0F68 Offset: 0x1ED0F68 VA: 0x1ED0F68 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x1ED0F70 Offset: 0x1ED0F70 VA: 0x1ED0F70 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x1ED0F78 Offset: 0x1ED0F78 VA: 0x1ED0F78
	public IntPtr get_KeyHandle() { }

	// RVA: 0x1ED0FB8 Offset: 0x1ED0FB8 VA: 0x1ED0FB8 Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x1ED0FC0 Offset: 0x1ED0FC0 VA: 0x1ED0FC0 Slot: 10
	public void Dispose() { }

	// RVA: 0x1ED1050 Offset: 0x1ED1050 VA: 0x1ED1050
	public void Clear() { }

	// RVA: 0x1ED1038 Offset: 0x1ED1038 VA: 0x1ED1038
	private void Dispose(bool disposing) { }

	// RVA: 0x1ED1068 Offset: 0x1ED1068 VA: 0x1ED1068 Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x1ED1070 Offset: 0x1ED1070 VA: 0x1ED1070 Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	[ComVisibleAttribute] // RVA: 0xD9A930 Offset: 0xD9A930 VA: 0xD9A930
	// RVA: 0x1ED1078 Offset: 0x1ED1078 VA: 0x1ED1078
	public void Reset() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD916B4 Offset: 0xD916B4 VA: 0xD916B4
