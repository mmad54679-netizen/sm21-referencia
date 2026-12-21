// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 333787-333840

public class HttpClientHandler : HttpMessageHandler // TypeDefIndex: 5531
{
	// Fields
	private static long groupCounter; // 0x0
	private bool allowAutoRedirect; // 0x10
	private DecompressionMethods automaticDecompression; // 0x14
	private CookieContainer cookieContainer; // 0x18
	private ICredentials credentials; // 0x20
	private int maxAutomaticRedirections; // 0x28
	private long maxRequestContentBufferSize; // 0x30
	private bool preAuthenticate; // 0x38
	private IWebProxy proxy; // 0x40
	private bool useCookies; // 0x48
	private bool useDefaultCredentials; // 0x49
	private bool useProxy; // 0x4A
	private bool sentRequest; // 0x4B
	private string connectionGroupName; // 0x50
	private bool disposed; // 0x58

	// Properties
	public CookieContainer CookieContainer { get; }
	public long MaxRequestContentBufferSize { get; }

	// Methods

	// RVA: 0x1C1A718 Offset: 0x1C1A718 VA: 0x1C1A718
	public void .ctor() { }

	// RVA: 0x1C1B84C Offset: 0x1C1B84C VA: 0x1C1B84C
	public CookieContainer get_CookieContainer() { }

	// RVA: 0x1C1B8B8 Offset: 0x1C1B8B8 VA: 0x1C1B8B8
	public long get_MaxRequestContentBufferSize() { }

	// RVA: 0x1C1B8C0 Offset: 0x1C1B8C0 VA: 0x1C1B8C0 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1C1B964 Offset: 0x1C1B964 VA: 0x1C1B964 Slot: 7
	internal virtual HttpWebRequest CreateWebRequest(HttpRequestMessage request) { }

	// RVA: 0x1C1C028 Offset: 0x1C1C028 VA: 0x1C1C028
	private HttpResponseMessage CreateResponseMessage(HttpWebResponse wr, HttpRequestMessage requestMessage, CancellationToken cancellationToken) { }

	// RVA: 0x1C1C30C Offset: 0x1C1C30C VA: 0x1C1C30C
	private static bool MethodHasBody(HttpMethod method) { }

	[AsyncStateMachineAttribute] // RVA: 0xDFAD8C Offset: 0xDFAD8C VA: 0xDFAD8C
	// RVA: 0x1C1C3F0 Offset: 0x1C1C3F0 VA: 0x1C1C3F0 Slot: 6
	protected internal override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFA930 Offset: 0xDFA930 VA: 0xDFA930
[Serializable]
