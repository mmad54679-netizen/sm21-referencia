// namespace: (global)
// kind: class
// source: dump.cs lines 60892-60921

private class UTF7Encoding.Decoder : DecoderNLS, ISerializable // TypeDefIndex: 470
{
	// Fields
	internal int bits; // 0x30
	internal int bitCount; // 0x34
	internal bool firstByte; // 0x38

	// Properties
	internal override bool HasState { get; }

	// Methods

	// RVA: 0x2132378 Offset: 0x2132378 VA: 0x2132378
	public void .ctor(UTF7Encoding encoding) { }

	// RVA: 0x2132558 Offset: 0x2132558 VA: 0x2132558
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2132798 Offset: 0x2132798 VA: 0x2132798 Slot: 13
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2132890 Offset: 0x2132890 VA: 0x2132890 Slot: 4
	public override void Reset() { }

	// RVA: 0x21328B8 Offset: 0x21328B8 VA: 0x21328B8 Slot: 14
	internal override bool get_HasState() { }
}

// Namespace: 
[Serializable]
