// namespace: System.Net
// kind: class
// source: dump.cs lines 223277-223475

internal class WebConnectionStream : Stream // TypeDefIndex: 2940
{
	// Fields
	private static byte[] crlf; // 0x0
	private bool isRead; // 0x28
	private WebConnection cnc; // 0x30
	private HttpWebRequest request; // 0x38
	private byte[] readBuffer; // 0x40
	private int readBufferOffset; // 0x48
	private int readBufferSize; // 0x4C
	private int stream_length; // 0x50
	private long contentLength; // 0x58
	private long totalRead; // 0x60
	internal long totalWritten; // 0x68
	private bool nextReadCalled; // 0x70
	private int pendingReads; // 0x74
	private int pendingWrites; // 0x78
	private ManualResetEvent pending; // 0x80
	private bool allowBuffering; // 0x88
	private bool sendChunked; // 0x89
	private MemoryStream writeBuffer; // 0x90
	private bool requestWritten; // 0x98
	private byte[] headers; // 0xA0
	private bool disposed; // 0xA8
	private bool headersSent; // 0xA9
	private object locker; // 0xB0
	private bool initRead; // 0xB8
	private bool read_eof; // 0xB9
	private bool complete_request_written; // 0xBA
	private int read_timeout; // 0xBC
	private int write_timeout; // 0xC0
	private AsyncCallback cb_wrapper; // 0xC8
	internal bool IgnoreIOErrors; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xDA43C4 Offset: 0xDA43C4 VA: 0xDA43C4
	private bool <GetResponseOnClose>k__BackingField; // 0xD1

	// Properties
	internal WebConnection Connection { get; }
	public override int ReadTimeout { get; }
	public override int WriteTimeout { get; }
	internal bool CompleteRequestWritten { get; }
	internal bool SendChunked { set; }
	internal byte[] ReadBuffer { set; }
	internal int ReadBufferOffset { set; }
	internal int ReadBufferSize { set; }
	internal byte[] WriteBuffer { get; }
	internal int WriteBufferLength { get; }
	internal bool RequestWritten { get; }
	internal bool GetResponseOnClose { get; }
	public override bool CanSeek { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1A94800 Offset: 0x1A94800 VA: 0x1A94800
	public void .ctor(WebConnection cnc, WebConnectionData data) { }

	// RVA: 0x1A951F4 Offset: 0x1A951F4 VA: 0x1A951F4
	public void .ctor(WebConnection cnc, HttpWebRequest request) { }

	// RVA: 0x1A99214 Offset: 0x1A99214 VA: 0x1A99214
	private bool CheckAuthHeader(string headerName) { }

	// RVA: 0x1A98CFC Offset: 0x1A98CFC VA: 0x1A98CFC
	private bool IsNtlmAuth() { }

	// RVA: 0x1A94B80 Offset: 0x1A94B80 VA: 0x1A94B80
	internal void CheckResponseInBuffer() { }

	// RVA: 0x1A992AC Offset: 0x1A992AC VA: 0x1A992AC
	internal WebConnection get_Connection() { }

	// RVA: 0x1A992B4 Offset: 0x1A992B4 VA: 0x1A992B4 Slot: 13
	public override int get_ReadTimeout() { }

	// RVA: 0x1A992BC Offset: 0x1A992BC VA: 0x1A992BC Slot: 14
	public override int get_WriteTimeout() { }

	// RVA: 0x1A992C4 Offset: 0x1A992C4 VA: 0x1A992C4
	internal bool get_CompleteRequestWritten() { }

	// RVA: 0x1A992CC Offset: 0x1A992CC VA: 0x1A992CC
	internal void set_SendChunked(bool value) { }

	// RVA: 0x1A992D8 Offset: 0x1A992D8 VA: 0x1A992D8
	internal void set_ReadBuffer(byte[] value) { }

	// RVA: 0x1A992E0 Offset: 0x1A992E0 VA: 0x1A992E0
	internal void set_ReadBufferOffset(int value) { }

	// RVA: 0x1A992E8 Offset: 0x1A992E8 VA: 0x1A992E8
	internal void set_ReadBufferSize(int value) { }

	// RVA: 0x1A992F0 Offset: 0x1A992F0 VA: 0x1A992F0
	internal byte[] get_WriteBuffer() { }

	// RVA: 0x1A99314 Offset: 0x1A99314 VA: 0x1A99314
	internal int get_WriteBufferLength() { }

	// RVA: 0x1A94BD4 Offset: 0x1A94BD4 VA: 0x1A94BD4
	internal void ForceCompletion() { }

	// RVA: 0x1A99340 Offset: 0x1A99340 VA: 0x1A99340
	internal void CheckComplete() { }

	// RVA: 0x1A98E40 Offset: 0x1A98E40 VA: 0x1A98E40
	internal void ReadAll() { }

	// RVA: 0x1A99384 Offset: 0x1A99384 VA: 0x1A99384
	private void WriteCallbackWrapper(IAsyncResult r) { }

	// RVA: 0x1A995C8 Offset: 0x1A995C8 VA: 0x1A995C8
	private void ReadCallbackWrapper(IAsyncResult r) { }

	// RVA: 0x1A997D4 Offset: 0x1A997D4 VA: 0x1A997D4 Slot: 28
	public override int Read(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A9994C Offset: 0x1A9994C VA: 0x1A9994C Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	// RVA: 0x1A99C64 Offset: 0x1A99C64 VA: 0x1A99C64 Slot: 21
	public override int EndRead(IAsyncResult r) { }

	// RVA: 0x1A99FAC Offset: 0x1A99FAC VA: 0x1A99FAC
	private void WriteAsyncCB(IAsyncResult r) { }

	// RVA: 0x1A9A284 Offset: 0x1A9A284 VA: 0x1A9A284 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	// RVA: 0x1A9A8FC Offset: 0x1A9A8FC VA: 0x1A9A8FC
	private void CheckWriteOverflow(long contentLength, long totalWritten, long size) { }

	// RVA: 0x1A9A9CC Offset: 0x1A9A9CC VA: 0x1A9A9CC Slot: 24
	public override void EndWrite(IAsyncResult r) { }

	// RVA: 0x1A9ABC0 Offset: 0x1A9ABC0 VA: 0x1A9ABC0 Slot: 30
	public override void Write(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A9AD3C Offset: 0x1A9AD3C VA: 0x1A9AD3C Slot: 18
	public override void Flush() { }

	// RVA: 0x1A9AD40 Offset: 0x1A9AD40 VA: 0x1A9AD40
	internal void SetHeadersAsync(bool setInternalLength, SimpleAsyncCallback callback) { }

	// RVA: 0x1A9AE08 Offset: 0x1A9AE08 VA: 0x1A9AE08
	private bool SetHeadersAsync(SimpleAsyncResult result, bool setInternalLength) { }

	// RVA: 0x1A9B0F4 Offset: 0x1A9B0F4 VA: 0x1A9B0F4
	internal bool get_RequestWritten() { }

	// RVA: 0x1A9B0FC Offset: 0x1A9B0FC VA: 0x1A9B0FC
	internal bool WriteRequestAsync(SimpleAsyncResult result) { }

	// RVA: 0x1A9B2C0 Offset: 0x1A9B2C0 VA: 0x1A9B2C0
	internal void InternalClose() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4E54 Offset: 0xDA4E54 VA: 0xDA4E54
	// RVA: 0x1A9B2CC Offset: 0x1A9B2CC VA: 0x1A9B2CC
	internal bool get_GetResponseOnClose() { }

	// RVA: 0x1A9B2D4 Offset: 0x1A9B2D4 VA: 0x1A9B2D4 Slot: 16
	public override void Close() { }

	// RVA: 0x1A9A27C Offset: 0x1A9A27C VA: 0x1A9A27C
	internal void KillBuffer() { }

	// RVA: 0x1A9B5E0 Offset: 0x1A9B5E0 VA: 0x1A9B5E0 Slot: 26
	public override long Seek(long a, SeekOrigin b) { }

	// RVA: 0x1A9B640 Offset: 0x1A9B640 VA: 0x1A9B640 Slot: 27
	public override void SetLength(long a) { }

	// RVA: 0x1A9B6A0 Offset: 0x1A9B6A0 VA: 0x1A9B6A0 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1A9B6A8 Offset: 0x1A9B6A8 VA: 0x1A9B6A8 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1A9B6C8 Offset: 0x1A9B6C8 VA: 0x1A9B6C8 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1A9B6E8 Offset: 0x1A9B6E8 VA: 0x1A9B6E8 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1A9B764 Offset: 0x1A9B764 VA: 0x1A9B764 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1A9B7C4 Offset: 0x1A9B7C4 VA: 0x1A9B7C4 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1A9B824 Offset: 0x1A9B824 VA: 0x1A9B824
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA3BE8 Offset: 0xDA3BE8 VA: 0xDA3BE8
