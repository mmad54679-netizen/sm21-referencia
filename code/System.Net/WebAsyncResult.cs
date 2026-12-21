// namespace: System.Net
// kind: class
// source: dump.cs lines 222864-222941

internal class WebAsyncResult : SimpleAsyncResult // TypeDefIndex: 2932
{
	// Fields
	private int nbytes; // 0x4C
	private IAsyncResult innerAsyncResult; // 0x50
	private HttpWebResponse response; // 0x58
	private Stream writeStream; // 0x60
	private byte[] buffer; // 0x68
	private int offset; // 0x70
	private int size; // 0x74
	public bool EndCalled; // 0x78
	public bool AsyncWriteAll; // 0x79
	public HttpWebRequest AsyncObject; // 0x80

	// Properties
	internal int NBytes { get; set; }
	internal IAsyncResult InnerAsyncResult { get; set; }
	internal Stream WriteStream { get; }
	internal HttpWebResponse Response { get; }
	internal byte[] Buffer { get; }
	internal int Offset { get; }
	internal int Size { get; }

	// Methods

	// RVA: 0x1A91260 Offset: 0x1A91260 VA: 0x1A91260
	public void .ctor(AsyncCallback cb, object state) { }

	// RVA: 0x1A91268 Offset: 0x1A91268 VA: 0x1A91268
	public void .ctor(HttpWebRequest request, AsyncCallback cb, object state) { }

	// RVA: 0x1A9129C Offset: 0x1A9129C VA: 0x1A9129C
	public void .ctor(AsyncCallback cb, object state, byte[] buffer, int offset, int size) { }

	// RVA: 0x1A912DC Offset: 0x1A912DC VA: 0x1A912DC
	internal void Reset() { }

	// RVA: 0x1A912F0 Offset: 0x1A912F0 VA: 0x1A912F0
	internal void SetCompleted(bool synch, int nbytes) { }

	// RVA: 0x1A91300 Offset: 0x1A91300 VA: 0x1A91300
	internal void SetCompleted(bool synch, Stream writeStream) { }

	// RVA: 0x1A91310 Offset: 0x1A91310 VA: 0x1A91310
	internal void SetCompleted(bool synch, HttpWebResponse response) { }

	// RVA: 0x1A91320 Offset: 0x1A91320 VA: 0x1A91320
	internal void DoCallback() { }

	// RVA: 0x1A91328 Offset: 0x1A91328 VA: 0x1A91328
	internal int get_NBytes() { }

	// RVA: 0x1A91330 Offset: 0x1A91330 VA: 0x1A91330
	internal void set_NBytes(int value) { }

	// RVA: 0x1A91338 Offset: 0x1A91338 VA: 0x1A91338
	internal IAsyncResult get_InnerAsyncResult() { }

	// RVA: 0x1A91340 Offset: 0x1A91340 VA: 0x1A91340
	internal void set_InnerAsyncResult(IAsyncResult value) { }

	// RVA: 0x1A91348 Offset: 0x1A91348 VA: 0x1A91348
	internal Stream get_WriteStream() { }

	// RVA: 0x1A91350 Offset: 0x1A91350 VA: 0x1A91350
	internal HttpWebResponse get_Response() { }

	// RVA: 0x1A91358 Offset: 0x1A91358 VA: 0x1A91358
	internal byte[] get_Buffer() { }

	// RVA: 0x1A91360 Offset: 0x1A91360 VA: 0x1A91360
	internal int get_Offset() { }

	// RVA: 0x1A91368 Offset: 0x1A91368 VA: 0x1A91368
	internal int get_Size() { }
}

// Namespace: System.Net
