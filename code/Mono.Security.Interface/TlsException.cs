// namespace: Mono.Security.Interface
// kind: class
// source: dump.cs lines 172135-172150

public sealed class TlsException : Exception // TypeDefIndex: 1658
{
	// Fields
	private Alert alert; // 0x88

	// Methods

	// RVA: 0x25703F0 Offset: 0x25703F0 VA: 0x25703F0
	public void .ctor(Alert alert, string message) { }

	// RVA: 0x2570474 Offset: 0x2570474 VA: 0x2570474
	public void .ctor(AlertDescription description, string message) { }
}

// Namespace: Mono.Security.Interface
[FlagsAttribute] // RVA: 0xD9D18C Offset: 0xD9D18C VA: 0xD9D18C
