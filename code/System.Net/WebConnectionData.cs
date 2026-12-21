// namespace: System.Net
// kind: class
// source: dump.cs lines 223126-223164

internal class WebConnectionData // TypeDefIndex: 2937
{
	// Fields
	private HttpWebRequest _request; // 0x10
	public int StatusCode; // 0x18
	public string StatusDescription; // 0x20
	public WebHeaderCollection Headers; // 0x28
	public Version Version; // 0x30
	public Version ProxyVersion; // 0x38
	public Stream stream; // 0x40
	public string[] Challenge; // 0x48
	private ReadState _readState; // 0x50

	// Properties
	public HttpWebRequest request { get; set; }
	public ReadState ReadState { get; set; }

	// Methods

	// RVA: 0x1A91508 Offset: 0x1A91508 VA: 0x1A91508
	public void .ctor() { }

	// RVA: 0x1A951B4 Offset: 0x1A951B4 VA: 0x1A951B4
	public void .ctor(HttpWebRequest request) { }

	// RVA: 0x1A97984 Offset: 0x1A97984 VA: 0x1A97984
	public HttpWebRequest get_request() { }

	// RVA: 0x1A9798C Offset: 0x1A9798C VA: 0x1A9798C
	public void set_request(HttpWebRequest value) { }

	// RVA: 0x1A97994 Offset: 0x1A97994 VA: 0x1A97994
	public ReadState get_ReadState() { }

	// RVA: 0x1A94598 Offset: 0x1A94598 VA: 0x1A94598
	public void set_ReadState(ReadState value) { }
}

// Namespace: System.Net
