// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421236-421270

internal class GZipDecoder : IFileFormatReader // TypeDefIndex: 7790
{
	// Fields
	private GZipDecoder.GzipHeaderState gzipHeaderSubstate; // 0x10
	private GZipDecoder.GzipHeaderState gzipFooterSubstate; // 0x14
	private int gzip_header_flag; // 0x18
	private int gzip_header_xlen; // 0x1C
	private uint expectedCrc32; // 0x20
	private uint expectedOutputStreamSizeModulo; // 0x24
	private int loopCounter; // 0x28
	private uint actualCrc32; // 0x2C
	private long actualStreamSizeModulo; // 0x30

	// Methods

	// RVA: 0x2AEF0A4 Offset: 0x2AEF0A4 VA: 0x2AEF0A4
	public void .ctor() { }

	// RVA: 0x2AEF0D8 Offset: 0x2AEF0D8 VA: 0x2AEF0D8
	public void Reset() { }

	// RVA: 0x2AEF0EC Offset: 0x2AEF0EC VA: 0x2AEF0EC Slot: 4
	public bool ReadHeader(InputBuffer input) { }

	// RVA: 0x2AEF5A0 Offset: 0x2AEF5A0 VA: 0x2AEF5A0 Slot: 5
	public bool ReadFooter(InputBuffer input) { }

	// RVA: 0x2AEF6F0 Offset: 0x2AEF6F0 VA: 0x2AEF6F0 Slot: 6
	public void UpdateWithBytesRead(byte[] buffer, int offset, int copied) { }

	// RVA: 0x2AEF7B8 Offset: 0x2AEF7B8 VA: 0x2AEF7B8 Slot: 7
	public void Validate() { }
}

// Namespace: 
