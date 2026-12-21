// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 333707-333761

public class HttpClient : HttpMessageInvoker // TypeDefIndex: 5529
{
	// Fields
	private static readonly TimeSpan TimeoutDefault; // 0x0
	private Uri base_address; // 0x20
	private CancellationTokenSource cts; // 0x28
	private bool disposed; // 0x30
	private HttpRequestHeaders headers; // 0x38
	private long buffer_size; // 0x40
	private TimeSpan timeout; // 0x48

	// Properties
	public long MaxResponseContentBufferSize { get; }

	// Methods

	// RVA: 0x1C1A6B4 Offset: 0x1C1A6B4 VA: 0x1C1A6B4
	public void .ctor() { }

	// RVA: 0x1C1A7E0 Offset: 0x1C1A7E0 VA: 0x1C1A7E0
	public void .ctor(HttpMessageHandler handler, bool disposeHandler) { }

	// RVA: 0x1C1A940 Offset: 0x1C1A940 VA: 0x1C1A940
	public long get_MaxResponseContentBufferSize() { }

	// RVA: 0x1C1A948 Offset: 0x1C1A948 VA: 0x1C1A948 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1C1A9F4 Offset: 0x1C1A9F4 VA: 0x1C1A9F4
	public Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content) { }

	// RVA: 0x1C1AB84 Offset: 0x1C1AB84 VA: 0x1C1AB84
	public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request) { }

	// RVA: 0x1C1AE8C Offset: 0x1C1AE8C VA: 0x1C1AE8C Slot: 6
	public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

	// RVA: 0x1C1AC08 Offset: 0x1C1AC08 VA: 0x1C1AC08
	public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xDFACE0 Offset: 0xDFACE0 VA: 0xDFACE0
	// RVA: 0x1C1B004 Offset: 0x1C1B004 VA: 0x1C1B004
	private Task<HttpResponseMessage> SendAsyncWorker(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken) { }

	// RVA: 0x1C1B138 Offset: 0x1C1B138 VA: 0x1C1B138
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAD44 Offset: 0xDFAD44 VA: 0xDFAD44
	[DebuggerHiddenAttribute] // RVA: 0xDFAD44 Offset: 0xDFAD44 VA: 0xDFAD44
	// RVA: 0x1C1B1B8 Offset: 0x1C1B1B8 VA: 0x1C1B1B8
	private Task<HttpResponseMessage> <>n__0(HttpRequestMessage request, CancellationToken cancellationToken) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFA920 Offset: 0xDFA920 VA: 0xDFA920
