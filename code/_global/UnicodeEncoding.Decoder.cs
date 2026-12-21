// namespace: (global)
// kind: class
// source: dump.cs lines 60626-60654

private class UnicodeEncoding.Decoder : DecoderNLS, ISerializable // TypeDefIndex: 466
{
	// Fields
	internal int lastByte; // 0x30
	internal char lastChar; // 0x34

	// Properties
	internal override bool HasState { get; }

	// Methods

	// RVA: 0x213A110 Offset: 0x213A110 VA: 0x213A110
	public void .ctor(UnicodeEncoding encoding) { }

	// RVA: 0x213A6AC Offset: 0x213A6AC VA: 0x213A6AC
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x213AA64 Offset: 0x213AA64 VA: 0x213AA64 Slot: 13
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x213ABBC Offset: 0x213ABBC VA: 0x213ABBC Slot: 4
	public override void Reset() { }

	// RVA: 0x213ABE4 Offset: 0x213ABE4 VA: 0x213ABE4 Slot: 14
	internal override bool get_HasState() { }
}

// Namespace: System.Text
[Serializable]
