// namespace: System.Net
// kind: class
// source: dump.cs lines 220478-220614

public class FileWebRequest : WebRequest, ISerializable // TypeDefIndex: 2880
{
	// Fields
	private static WaitCallback s_GetRequestStreamCallback; // 0x0
	private static WaitCallback s_GetResponseCallback; // 0x8
	private string m_connectionGroupName; // 0x38
	private long m_contentLength; // 0x40
	private ICredentials m_credentials; // 0x48
	private FileAccess m_fileAccess; // 0x50
	private WebHeaderCollection m_headers; // 0x58
	private string m_method; // 0x60
	private bool m_preauthenticate; // 0x68
	private IWebProxy m_proxy; // 0x70
	private ManualResetEvent m_readerEvent; // 0x78
	private bool m_readPending; // 0x80
	private WebResponse m_response; // 0x88
	private Stream m_stream; // 0x90
	private bool m_syncHint; // 0x98
	private int m_timeout; // 0x9C
	private Uri m_uri; // 0xA0
	private bool m_writePending; // 0xA8
	private bool m_writing; // 0xA9
	private LazyAsyncResult m_WriteAResult; // 0xB0
	private LazyAsyncResult m_ReadAResult; // 0xB8
	private int m_Aborted; // 0xC0

	// Properties
	internal bool Aborted { get; }
	public override string ConnectionGroupName { set; }
	public override long ContentLength { get; set; }
	public override ICredentials Credentials { get; set; }
	public override WebHeaderCollection Headers { get; }
	public override string Method { get; set; }
	public override bool PreAuthenticate { set; }
	public override IWebProxy Proxy { get; set; }
	public override int Timeout { get; }
	public override Uri RequestUri { get; }
	public override bool UseDefaultCredentials { get; set; }

	// Methods

	// RVA: 0x1A1761C Offset: 0x1A1761C VA: 0x1A1761C
	internal void .ctor(Uri uri) { }

	[ObsoleteAttribute] // RVA: 0xDA4B9C Offset: 0xDA4B9C VA: 0xDA4B9C
	// RVA: 0x1A1776C Offset: 0x1A1776C VA: 0x1A1776C
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A17A10 Offset: 0x1A17A10 VA: 0x1A17A10 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A17A1C Offset: 0x1A17A1C VA: 0x1A17A1C Slot: 7
	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A17C30 Offset: 0x1A17C30 VA: 0x1A17C30
	internal bool get_Aborted() { }

	// RVA: 0x1A17C40 Offset: 0x1A17C40 VA: 0x1A17C40 Slot: 12
	public override void set_ConnectionGroupName(string value) { }

	// RVA: 0x1A17C48 Offset: 0x1A17C48 VA: 0x1A17C48 Slot: 14
	public override long get_ContentLength() { }

	// RVA: 0x1A17C50 Offset: 0x1A17C50 VA: 0x1A17C50 Slot: 15
	public override void set_ContentLength(long value) { }

	// RVA: 0x1A17D00 Offset: 0x1A17D00 VA: 0x1A17D00 Slot: 16
	public override ICredentials get_Credentials() { }

	// RVA: 0x1A17D08 Offset: 0x1A17D08 VA: 0x1A17D08 Slot: 17
	public override void set_Credentials(ICredentials value) { }

	// RVA: 0x1A17D10 Offset: 0x1A17D10 VA: 0x1A17D10 Slot: 13
	public override WebHeaderCollection get_Headers() { }

	// RVA: 0x1A17D18 Offset: 0x1A17D18 VA: 0x1A17D18 Slot: 9
	public override string get_Method() { }

	// RVA: 0x1A17D20 Offset: 0x1A17D20 VA: 0x1A17D20 Slot: 10
	public override void set_Method(string value) { }

	// RVA: 0x1A17DFC Offset: 0x1A17DFC VA: 0x1A17DFC Slot: 22
	public override void set_PreAuthenticate(bool value) { }

	// RVA: 0x1A17E08 Offset: 0x1A17E08 VA: 0x1A17E08 Slot: 20
	public override IWebProxy get_Proxy() { }

	// RVA: 0x1A17E10 Offset: 0x1A17E10 VA: 0x1A17E10 Slot: 21
	public override void set_Proxy(IWebProxy value) { }

	// RVA: 0x1A17E18 Offset: 0x1A17E18 VA: 0x1A17E18 Slot: 23
	public override int get_Timeout() { }

	// RVA: 0x1A17E20 Offset: 0x1A17E20 VA: 0x1A17E20 Slot: 11
	public override Uri get_RequestUri() { }

	// RVA: 0x1A17E28 Offset: 0x1A17E28 VA: 0x1A17E28 Slot: 27
	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	// RVA: 0x1A18248 Offset: 0x1A18248 VA: 0x1A18248 Slot: 25
	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	// RVA: 0x1A181C4 Offset: 0x1A181C4 VA: 0x1A181C4
	private bool CanGetRequestStream() { }

	// RVA: 0x1A18524 Offset: 0x1A18524 VA: 0x1A18524 Slot: 28
	public override Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	// RVA: 0x1A18798 Offset: 0x1A18798 VA: 0x1A18798 Slot: 26
	public override WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	// RVA: 0x1A18A0C Offset: 0x1A18A0C VA: 0x1A18A0C Slot: 24
	public override WebResponse GetResponse() { }

	// RVA: 0x1A18D78 Offset: 0x1A18D78 VA: 0x1A18D78
	private static void GetRequestStreamCallback(object state) { }

	// RVA: 0x1A19030 Offset: 0x1A19030 VA: 0x1A19030
	private static void GetResponseCallback(object state) { }

	// RVA: 0x1A19580 Offset: 0x1A19580 VA: 0x1A19580
	internal void UnblockReader() { }

	// RVA: 0x1A19618 Offset: 0x1A19618 VA: 0x1A19618 Slot: 18
	public override bool get_UseDefaultCredentials() { }

	// RVA: 0x1A1965C Offset: 0x1A1965C VA: 0x1A1965C Slot: 19
	public override void set_UseDefaultCredentials(bool value) { }

	// RVA: 0x1A196A0 Offset: 0x1A196A0 VA: 0x1A196A0 Slot: 31
	public override void Abort() { }

	// RVA: 0x1A19A14 Offset: 0x1A19A14 VA: 0x1A19A14
	private static void .cctor() { }
}

// Namespace: System.Net
