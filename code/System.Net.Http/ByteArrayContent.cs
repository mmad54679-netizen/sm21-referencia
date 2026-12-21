// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 333672-333691

public class ByteArrayContent : HttpContent // TypeDefIndex: 5527
{
	// Fields
	private readonly byte[] content; // 0x28
	private readonly int offset; // 0x30
	private readonly int count; // 0x34

	// Methods

	// RVA: 0x1C0B228 Offset: 0x1C0B228 VA: 0x1C0B228
	public void .ctor(byte[] content) { }

	// RVA: 0x1C0B2D4 Offset: 0x1C0B2D4 VA: 0x1C0B2D4 Slot: 6
	protected internal override Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

	// RVA: 0x1C0B2FC Offset: 0x1C0B2FC VA: 0x1C0B2FC Slot: 7
	protected internal override bool TryComputeLength(out long length) { }
}

// Namespace: System.Net.Http
