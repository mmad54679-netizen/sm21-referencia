// namespace: System.Text
// kind: class
// source: dump.cs lines 59027-59046

public sealed class DecoderFallbackException : ArgumentException // TypeDefIndex: 437
{
	// Fields
	private byte[] bytesUnknown; // 0x90
	private int index; // 0x98

	// Methods

	// RVA: 0x2376D44 Offset: 0x2376D44 VA: 0x2376D44
	public void .ctor() { }

	// RVA: 0x2376DB8 Offset: 0x2376DB8 VA: 0x2376DB8
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2376550 Offset: 0x2376550 VA: 0x2376550
	public void .ctor(string message, byte[] bytesUnknown, int index) { }
}

// Namespace: System.Text
[Serializable]
