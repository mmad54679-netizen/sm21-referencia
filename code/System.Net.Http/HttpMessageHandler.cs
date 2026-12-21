// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 334030-334047

public abstract class HttpMessageHandler : IDisposable // TypeDefIndex: 5539
{
	// Methods

	// RVA: 0x1C1E608 Offset: 0x1C1E608 VA: 0x1C1E608 Slot: 4
	public void Dispose() { }

	// RVA: 0x1C1B960 Offset: 0x1C1B960 VA: 0x1C1B960 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: -1 Offset: -1 Slot: 6
	protected internal abstract Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken);

	// RVA: 0x1C1B844 Offset: 0x1C1B844 VA: 0x1C1B844
	protected void .ctor() { }
}

// Namespace: System.Net.Http
