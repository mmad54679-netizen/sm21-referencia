// namespace: System.Text
// kind: class
// source: dump.cs lines 59447-59471

public sealed class EncoderFallbackException : ArgumentException // TypeDefIndex: 448
{
	// Fields
	private char charUnknown; // 0x90
	private char charUnknownHigh; // 0x92
	private char charUnknownLow; // 0x94
	private int index; // 0x98

	// Methods

	// RVA: 0x23798C4 Offset: 0x23798C4 VA: 0x23798C4
	public void .ctor() { }

	// RVA: 0x2379938 Offset: 0x2379938 VA: 0x2379938
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2378D24 Offset: 0x2378D24 VA: 0x2378D24
	internal void .ctor(string message, char charUnknown, int index) { }

	// RVA: 0x23790E8 Offset: 0x23790E8 VA: 0x23790E8
	internal void .ctor(string message, char charUnknownHigh, char charUnknownLow, int index) { }
}

// Namespace: System.Text
[Serializable]
