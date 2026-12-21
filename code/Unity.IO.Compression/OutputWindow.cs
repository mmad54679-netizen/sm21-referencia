// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421787-421824

internal class OutputWindow // TypeDefIndex: 7805
{
	// Fields
	private const int WindowSize = 32768;
	private const int WindowMask = 32767;
	private byte[] window; // 0x10
	private int end; // 0x18
	private int bytesUsed; // 0x1C

	// Properties
	public int FreeBytes { get; }
	public int AvailableBytes { get; }

	// Methods

	// RVA: 0x2AF2398 Offset: 0x2AF2398 VA: 0x2AF2398
	public void Write(byte b) { }

	// RVA: 0x2AF23FC Offset: 0x2AF23FC VA: 0x2AF23FC
	public void WriteLengthDistance(int length, int distance) { }

	// RVA: 0x2AF2268 Offset: 0x2AF2268 VA: 0x2AF2268
	public int CopyFrom(InputBuffer input, int length) { }

	// RVA: 0x2AF2388 Offset: 0x2AF2388 VA: 0x2AF2388
	public int get_FreeBytes() { }

	// RVA: 0x2AF2904 Offset: 0x2AF2904 VA: 0x2AF2904
	public int get_AvailableBytes() { }

	// RVA: 0x2AF0FC4 Offset: 0x2AF0FC4 VA: 0x2AF0FC4
	public int CopyTo(byte[] output, int offset, int length) { }

	// RVA: 0x2AF0EE4 Offset: 0x2AF0EE4 VA: 0x2AF0EE4
	public void .ctor() { }
}

// Namespace: Unity.IO.Compression
