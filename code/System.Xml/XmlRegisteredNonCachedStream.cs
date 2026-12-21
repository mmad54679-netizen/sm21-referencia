// namespace: System.Xml
// kind: class
// source: dump.cs lines 189027-189104

internal class XmlRegisteredNonCachedStream : Stream // TypeDefIndex: 1994
{
	// Fields
	protected Stream stream; // 0x28
	private XmlDownloadManager downloadManager; // 0x30
	private string host; // 0x38

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1E7D5D0 Offset: 0x1E7D5D0 VA: 0x1E7D5D0
	internal void .ctor(Stream stream, XmlDownloadManager downloadManager, string host) { }

	// RVA: 0x1E7D660 Offset: 0x1E7D660 VA: 0x1E7D660 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1E7D6DC Offset: 0x1E7D6DC VA: 0x1E7D6DC Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1E7D7F4 Offset: 0x1E7D7F4 VA: 0x1E7D7F4 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1E7D818 Offset: 0x1E7D818 VA: 0x1E7D818 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1E7D83C Offset: 0x1E7D83C VA: 0x1E7D83C Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1E7D860 Offset: 0x1E7D860 VA: 0x1E7D860 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x1E7D884 Offset: 0x1E7D884 VA: 0x1E7D884 Slot: 18
	public override void Flush() { }

	// RVA: 0x1E7D8A8 Offset: 0x1E7D8A8 VA: 0x1E7D8A8 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1E7D8CC Offset: 0x1E7D8CC VA: 0x1E7D8CC Slot: 29
	public override int ReadByte() { }

	// RVA: 0x1E7D8F0 Offset: 0x1E7D8F0 VA: 0x1E7D8F0 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1E7D914 Offset: 0x1E7D914 VA: 0x1E7D914 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1E7D938 Offset: 0x1E7D938 VA: 0x1E7D938 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1E7D95C Offset: 0x1E7D95C VA: 0x1E7D95C Slot: 31
	public override void WriteByte(byte value) { }

	// RVA: 0x1E7D980 Offset: 0x1E7D980 VA: 0x1E7D980 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1E7D9A0 Offset: 0x1E7D9A0 VA: 0x1E7D9A0 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1E7D9C0 Offset: 0x1E7D9C0 VA: 0x1E7D9C0 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1E7D9E0 Offset: 0x1E7D9E0 VA: 0x1E7D9E0 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1E7DA00 Offset: 0x1E7DA00 VA: 0x1E7DA00 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1E7DA20 Offset: 0x1E7DA20 VA: 0x1E7DA20 Slot: 12
	public override void set_Position(long value) { }
}

// Namespace: System.Xml
