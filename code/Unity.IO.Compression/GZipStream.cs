// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421307-421383

public class GZipStream : Stream // TypeDefIndex: 7793
{
	// Fields
	private DeflateStream deflateStream; // 0x28

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	public Stream BaseStream { get; }

	// Methods

	// RVA: 0x2AEFAFC Offset: 0x2AEFAFC VA: 0x2AEFAFC
	public void .ctor(Stream stream, CompressionMode mode) { }

	// RVA: 0x2AEFB04 Offset: 0x2AEFB04 VA: 0x2AEFB04
	public void .ctor(Stream stream, CompressionMode mode, bool leaveOpen) { }

	// RVA: 0x2AEFBBC Offset: 0x2AEFBBC VA: 0x2AEFBBC
	private void SetDeflateStreamFileFormatter(CompressionMode mode) { }

	// RVA: 0x2AEFC94 Offset: 0x2AEFC94 VA: 0x2AEFC94 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x2AEFCAC Offset: 0x2AEFCAC VA: 0x2AEFCAC Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x2AEFCC4 Offset: 0x2AEFCC4 VA: 0x2AEFCC4 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x2AEFCDC Offset: 0x2AEFCDC VA: 0x2AEFCDC Slot: 10
	public override long get_Length() { }

	// RVA: 0x2AEFD4C Offset: 0x2AEFD4C VA: 0x2AEFD4C Slot: 11
	public override long get_Position() { }

	// RVA: 0x2AEFDBC Offset: 0x2AEFDBC VA: 0x2AEFDBC Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x2AEFE2C Offset: 0x2AEFE2C VA: 0x2AEFE2C Slot: 18
	public override void Flush() { }

	// RVA: 0x2AEFEC4 Offset: 0x2AEFEC4 VA: 0x2AEFEC4 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x2AEFF34 Offset: 0x2AEFF34 VA: 0x2AEFF34 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x2AEFFA4 Offset: 0x2AEFFA4 VA: 0x2AEFFA4 Slot: 20
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x2AF0078 Offset: 0x2AF0078 VA: 0x2AF0078 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x2AF011C Offset: 0x2AF011C VA: 0x2AF011C Slot: 23
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x2AF01F0 Offset: 0x2AF01F0 VA: 0x2AF01F0 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x2AF0294 Offset: 0x2AF0294 VA: 0x2AF0294 Slot: 28
	public override int Read(byte[] array, int offset, int count) { }

	// RVA: 0x2AF0354 Offset: 0x2AF0354 VA: 0x2AF0354 Slot: 30
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x2AF0414 Offset: 0x2AF0414 VA: 0x2AF0414 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x2AF049C Offset: 0x2AF049C VA: 0x2AF049C
	public Stream get_BaseStream() { }
}

// Namespace: Unity.IO.Compression
