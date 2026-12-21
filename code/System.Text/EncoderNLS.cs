// namespace: System.Text
// kind: class
// source: dump.cs lines 59563-59626

internal class EncoderNLS : Encoder, ISerializable // TypeDefIndex: 451
{
	// Fields
	internal char charLeftOver; // 0x20
	protected Encoding m_encoding; // 0x28
	protected bool m_mustFlush; // 0x30
	internal bool m_throwOnOverflow; // 0x31
	internal int m_charsUsed; // 0x34

	// Properties
	public Encoding Encoding { get; }
	public bool MustFlush { get; }
	internal virtual bool HasState { get; }

	// Methods

	// RVA: 0x2379940 Offset: 0x2379940 VA: 0x2379940
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2379A28 Offset: 0x2379A28 VA: 0x2379A28 Slot: 11
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23755A0 Offset: 0x23755A0 VA: 0x23755A0
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x2379B04 Offset: 0x2379B04 VA: 0x2379B04
	internal void .ctor() { }

	// RVA: 0x2379B38 Offset: 0x2379B38 VA: 0x2379B38 Slot: 4
	public override void Reset() { }

	// RVA: 0x2379B58 Offset: 0x2379B58 VA: 0x2379B58 Slot: 5
	public override int GetByteCount(char[] chars, int index, int count, bool flush) { }

	// RVA: 0x2379D38 Offset: 0x2379D38 VA: 0x2379D38 Slot: 6
	public override int GetByteCount(char* chars, int count, bool flush) { }

	// RVA: 0x2379E78 Offset: 0x2379E78 VA: 0x2379E78 Slot: 7
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush) { }

	// RVA: 0x237A11C Offset: 0x237A11C VA: 0x237A11C Slot: 8
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }

	// RVA: 0x237A2A4 Offset: 0x237A2A4 VA: 0x237A2A4 Slot: 9
	public override void Convert(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	// RVA: 0x237A59C Offset: 0x237A59C VA: 0x237A59C Slot: 10
	public override void Convert(char* chars, int charCount, byte* bytes, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	// RVA: 0x237A798 Offset: 0x237A798 VA: 0x237A798
	public Encoding get_Encoding() { }

	// RVA: 0x237A7A0 Offset: 0x237A7A0 VA: 0x237A7A0
	public bool get_MustFlush() { }

	// RVA: 0x237A7A8 Offset: 0x237A7A8 VA: 0x237A7A8 Slot: 12
	internal virtual bool get_HasState() { }

	// RVA: 0x237A7B8 Offset: 0x237A7B8 VA: 0x237A7B8
	internal void ClearMustFlush() { }
}

// Namespace: System.Text
[Serializable]
