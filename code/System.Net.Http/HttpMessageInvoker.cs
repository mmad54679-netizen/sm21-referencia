// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 334048-334069

public class HttpMessageInvoker : IDisposable // TypeDefIndex: 5540
{
	// Fields
	private HttpMessageHandler handler; // 0x10
	private readonly bool disposeHandler; // 0x18

	// Methods

	// RVA: 0x1C1A898 Offset: 0x1C1A898 VA: 0x1C1A898
	public void .ctor(HttpMessageHandler handler, bool disposeHandler) { }

	// RVA: 0x1C1E618 Offset: 0x1C1E618 VA: 0x1C1E618 Slot: 4
	public void Dispose() { }

	// RVA: 0x1C1A9B0 Offset: 0x1C1A9B0 VA: 0x1C1A9B0 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1C1B1D8 Offset: 0x1C1B1D8 VA: 0x1C1B1D8 Slot: 6
	public virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }
}

// Namespace: System.Net.Http
