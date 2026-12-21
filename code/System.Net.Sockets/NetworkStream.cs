// namespace: System.Net.Sockets
// kind: class
// source: dump.cs lines 223735-223828

public class NetworkStream : Stream // TypeDefIndex: 2951
{
	// Fields
	private Socket m_StreamSocket; // 0x28
	private bool m_Readable; // 0x30
	private bool m_Writeable; // 0x31
	private bool m_OwnsSocket; // 0x32
	private int m_CloseTimeout; // 0x34
	private bool m_CleanedUp; // 0x38
	private int m_CurrentReadTimeout; // 0x3C
	private int m_CurrentWriteTimeout; // 0x40

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override int ReadTimeout { get; }
	public override int WriteTimeout { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1DEB75C Offset: 0x1DEB75C VA: 0x1DEB75C
	public void .ctor(Socket socket) { }

	// RVA: 0x1DEB940 Offset: 0x1DEB940 VA: 0x1DEB940
	public void .ctor(Socket socket, bool ownsSocket) { }

	// RVA: 0x1DEBA24 Offset: 0x1DEBA24 VA: 0x1DEBA24 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1DEBA2C Offset: 0x1DEBA2C VA: 0x1DEBA2C Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1DEBA34 Offset: 0x1DEBA34 VA: 0x1DEBA34 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1DEBA3C Offset: 0x1DEBA3C VA: 0x1DEBA3C Slot: 13
	public override int get_ReadTimeout() { }

	// RVA: 0x1DEBC50 Offset: 0x1DEBC50 VA: 0x1DEBC50 Slot: 14
	public override int get_WriteTimeout() { }

	// RVA: 0x1DEBCE0 Offset: 0x1DEBCE0 VA: 0x1DEBCE0 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1DEBD60 Offset: 0x1DEBD60 VA: 0x1DEBD60 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1DEBDE0 Offset: 0x1DEBDE0 VA: 0x1DEBDE0 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1DEBE60 Offset: 0x1DEBE60 VA: 0x1DEBE60 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1DEB830 Offset: 0x1DEB830 VA: 0x1DEB830
	internal void InitNetworkStream(Socket socket, FileAccess Access) { }

	// RVA: 0x1DEBEE0 Offset: 0x1DEBEE0 VA: 0x1DEBEE0 Slot: 28
	public override int Read([In] [Out] byte[] buffer, int offset, int size) { }

	// RVA: 0x1DEC3A4 Offset: 0x1DEC3A4 VA: 0x1DEC3A4 Slot: 30
	public override void Write(byte[] buffer, int offset, int size) { }

	// RVA: 0x1DEC868 Offset: 0x1DEC868 VA: 0x1DEC868 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1DEC988 Offset: 0x1DEC988 VA: 0x1DEC988 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1DECA00 Offset: 0x1DECA00 VA: 0x1DECA00 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	// RVA: 0x1DECEFC Offset: 0x1DECEFC VA: 0x1DECEFC Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1DED2C0 Offset: 0x1DED2C0 VA: 0x1DED2C0 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	// RVA: 0x1DED7BC Offset: 0x1DED7BC VA: 0x1DED7BC Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x1DEDB80 Offset: 0x1DEDB80 VA: 0x1DEDB80 Slot: 18
	public override void Flush() { }

	// RVA: 0x1DEDB84 Offset: 0x1DEDB84 VA: 0x1DEDB84 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x1DEDBE4 Offset: 0x1DEDBE4 VA: 0x1DEDBE4 Slot: 27
	public override void SetLength(long value) { }
}

// Namespace: System.Net.Sockets
