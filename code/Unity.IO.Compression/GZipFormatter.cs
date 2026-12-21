// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421399-421427

internal class GZipFormatter : IFileFormatWriter // TypeDefIndex: 7795
{
	// Fields
	private byte[] headerBytes; // 0x10
	private uint _crc32; // 0x18
	private long _inputStreamSizeModulo; // 0x20

	// Methods

	// RVA: 0x2AEF860 Offset: 0x2AEF860 VA: 0x2AEF860
	internal void .ctor() { }

	// RVA: 0x2AEF868 Offset: 0x2AEF868 VA: 0x2AEF868
	internal void .ctor(int compressionLevel) { }

	// RVA: 0x2AEF924 Offset: 0x2AEF924 VA: 0x2AEF924 Slot: 4
	public byte[] GetHeader() { }

	// RVA: 0x2AEF92C Offset: 0x2AEF92C VA: 0x2AEF92C Slot: 5
	public void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy) { }

	// RVA: 0x2AEF9F4 Offset: 0x2AEF9F4 VA: 0x2AEF9F4 Slot: 6
	public byte[] GetFooter() { }

	// RVA: 0x2AEFA70 Offset: 0x2AEFA70 VA: 0x2AEFA70
	internal void WriteUInt32(byte[] b, uint value, int startIndex) { }
}

// Namespace: Unity.IO.Compression
