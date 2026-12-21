// namespace: System.IO
// kind: class
// source: dump.cs lines 66912-66932

internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream // TypeDefIndex: 634
{
	// Fields
	private byte[] _array; // 0x68
	private GCHandle _pinningHandle; // 0x70

	// Methods

	// RVA: 0x1F983D4 Offset: 0x1F983D4 VA: 0x1F983D4
	internal void .ctor(byte[] array) { }

	// RVA: 0x1F98784 Offset: 0x1F98784 VA: 0x1F98784 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1F987FC Offset: 0x1F987FC VA: 0x1F987FC Slot: 17
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FE5C Offset: 0xD8FE5C VA: 0xD8FE5C
[Serializable]
