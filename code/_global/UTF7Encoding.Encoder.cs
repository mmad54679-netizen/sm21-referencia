// namespace: (global)
// kind: class
// source: dump.cs lines 60922-60950

private class UTF7Encoding.Encoder : EncoderNLS, ISerializable // TypeDefIndex: 471
{
	// Fields
	internal int bits; // 0x38
	internal int bitCount; // 0x3C

	// Properties
	internal override bool HasState { get; }

	// Methods

	// RVA: 0x21323E4 Offset: 0x21323E4 VA: 0x21323E4
	public void .ctor(UTF7Encoding encoding) { }

	// RVA: 0x2132AE8 Offset: 0x2132AE8 VA: 0x2132AE8
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2132CC8 Offset: 0x2132CC8 VA: 0x2132CC8 Slot: 11
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2132DA4 Offset: 0x2132DA4 VA: 0x2132DA4 Slot: 4
	public override void Reset() { }

	// RVA: 0x2132DC8 Offset: 0x2132DC8 VA: 0x2132DC8 Slot: 12
	internal override bool get_HasState() { }
}

// Namespace: 
[Serializable]
