// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 334270-334300

public class StreamContent : HttpContent // TypeDefIndex: 5545
{
	// Fields
	private readonly Stream content; // 0x28
	private readonly int bufferSize; // 0x30
	private readonly CancellationToken cancellationToken; // 0x38
	private readonly long startPosition; // 0x40
	private bool contentCopied; // 0x48

	// Methods

	// RVA: 0x1C1F264 Offset: 0x1C1F264 VA: 0x1C1F264
	public void .ctor(Stream content) { }

	// RVA: 0x1C1F26C Offset: 0x1C1F26C VA: 0x1C1F26C
	public void .ctor(Stream content, int bufferSize) { }

	// RVA: 0x1C1C278 Offset: 0x1C1C278 VA: 0x1C1C278
	internal void .ctor(Stream content, CancellationToken cancellationToken) { }

	// RVA: 0x1C1F36C Offset: 0x1C1F36C VA: 0x1C1F36C Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1C1F3C8 Offset: 0x1C1F3C8 VA: 0x1C1F3C8 Slot: 6
	protected internal override Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

	// RVA: 0x1C1F4C8 Offset: 0x1C1F4C8 VA: 0x1C1F4C8 Slot: 7
	protected internal override bool TryComputeLength(out long length) { }
}

// Namespace: System.Net.Http.Headers
