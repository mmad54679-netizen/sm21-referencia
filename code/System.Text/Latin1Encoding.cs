// namespace: System.Text
// kind: class
// source: dump.cs lines 60249-60293

internal class Latin1Encoding : EncodingNLS, ISerializable // TypeDefIndex: 462
{
	// Fields
	private static readonly char[] arrayCharBestFit; // 0x0

	// Methods

	// RVA: 0x237D17C Offset: 0x237D17C VA: 0x237D17C
	public void .ctor() { }

	// RVA: 0x23819AC Offset: 0x23819AC VA: 0x23819AC
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23819DC Offset: 0x23819DC VA: 0x23819DC Slot: 38
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2381AA0 Offset: 0x2381AA0 VA: 0x2381AA0 Slot: 14
	internal override int GetByteCount(char* chars, int charCount, EncoderNLS encoder) { }

	// RVA: 0x2381C8C Offset: 0x2381C8C VA: 0x2381C8C Slot: 20
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x2382014 Offset: 0x2382014 VA: 0x2382014 Slot: 24
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS decoder) { }

	// RVA: 0x238201C Offset: 0x238201C VA: 0x238201C Slot: 28
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder) { }

	// RVA: 0x2382094 Offset: 0x2382094 VA: 0x2382094 Slot: 32
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x23821A0 Offset: 0x23821A0 VA: 0x23821A0 Slot: 33
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x23822A8 Offset: 0x23822A8 VA: 0x23822A8 Slot: 36
	internal override char[] GetBestFitUnicodeToBytesData() { }

	// RVA: 0x2382310 Offset: 0x2382310 VA: 0x2382310
	private static void .cctor() { }
}

// Namespace: System.Text
[DefaultMemberAttribute] // RVA: 0xD8EA44 Offset: 0xD8EA44 VA: 0xD8EA44
[ComVisibleAttribute] // RVA: 0xD8EA44 Offset: 0xD8EA44 VA: 0xD8EA44
[Serializable]
