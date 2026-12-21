// namespace: System.Net
// kind: class
// source: dump.cs lines 222261-222337

public class HttpWebResponse : WebResponse, ISerializable, IDisposable // TypeDefIndex: 2917
{
	// Fields
	private Uri uri; // 0x18
	private WebHeaderCollection webHeaders; // 0x20
	private CookieCollection cookieCollection; // 0x28
	private string method; // 0x30
	private Version version; // 0x38
	private HttpStatusCode statusCode; // 0x40
	private string statusDescription; // 0x48
	private long contentLength; // 0x50
	private string contentType; // 0x58
	private CookieContainer cookie_container; // 0x60
	private bool disposed; // 0x68
	private Stream stream; // 0x70

	// Properties
	public override WebHeaderCollection Headers { get; }
	public override Uri ResponseUri { get; }
	public virtual HttpStatusCode StatusCode { get; }
	public virtual string StatusDescription { get; }

	// Methods

	// RVA: 0x1DDF110 Offset: 0x1DDF110 VA: 0x1DDF110
	internal void .ctor(Uri uri, string method, WebConnectionData data, CookieContainer container) { }

	[ObsoleteAttribute] // RVA: 0xDA4D44 Offset: 0xDA4D44 VA: 0xDA4D44
	// RVA: 0x1DDF59C Offset: 0x1DDF59C VA: 0x1DDF59C
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1DDF81C Offset: 0x1DDF81C VA: 0x1DDF81C Slot: 13
	public override WebHeaderCollection get_Headers() { }

	// RVA: 0x1DDF824 Offset: 0x1DDF824 VA: 0x1DDF824 Slot: 12
	public override Uri get_ResponseUri() { }

	// RVA: 0x1DDF8F4 Offset: 0x1DDF8F4 VA: 0x1DDF8F4 Slot: 14
	public virtual HttpStatusCode get_StatusCode() { }

	// RVA: 0x1DDF8FC Offset: 0x1DDF8FC VA: 0x1DDF8FC Slot: 15
	public virtual string get_StatusDescription() { }

	// RVA: 0x1DDF920 Offset: 0x1DDF920 VA: 0x1DDF920
	internal void ReadAll() { }

	// RVA: 0x1DDFA24 Offset: 0x1DDFA24 VA: 0x1DDFA24 Slot: 11
	public override Stream GetResponseStream() { }

	// RVA: 0x1DDFAC4 Offset: 0x1DDFAC4 VA: 0x1DDFAC4 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1DDFAD0 Offset: 0x1DDFAD0 VA: 0x1DDFAD0 Slot: 8
	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1DDFC20 Offset: 0x1DDFC20 VA: 0x1DDFC20 Slot: 9
	public override void Close() { }

	// RVA: 0x1DDFC44 Offset: 0x1DDFC44 VA: 0x1DDFC44 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DDFC54 Offset: 0x1DDFC54 VA: 0x1DDFC54 Slot: 10
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1DDF848 Offset: 0x1DDF848 VA: 0x1DDF848
	private void CheckDisposed() { }

	// RVA: 0x1DDF384 Offset: 0x1DDF384 VA: 0x1DDF384
	private void FillCookies() { }

	[EditorBrowsableAttribute] // RVA: 0xDA4D80 Offset: 0xDA4D80 VA: 0xDA4D80
	[ObsoleteAttribute] // RVA: 0xDA4D80 Offset: 0xDA4D80 VA: 0xDA4D80
	// RVA: 0x1DDFC68 Offset: 0x1DDFC68 VA: 0x1DDFC68
	public void .ctor() { }
}

// Namespace: System.Net
