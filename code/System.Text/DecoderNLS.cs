// namespace: System.Text
// kind: class
// source: dump.cs lines 59127-59191

internal class DecoderNLS : Decoder, ISerializable // TypeDefIndex: 440
{
	// Fields
	protected Encoding m_encoding; // 0x20
	protected bool m_mustFlush; // 0x28
	internal bool m_throwOnOverflow; // 0x29
	internal int m_bytesUsed; // 0x2C

	// Properties
	public bool MustFlush { get; }
	internal virtual bool HasState { get; }

	// Methods

	// RVA: 0x2376DC0 Offset: 0x2376DC0 VA: 0x2376DC0
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2376EA8 Offset: 0x2376EA8 VA: 0x2376EA8 Slot: 13
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23754F8 Offset: 0x23754F8 VA: 0x23754F8
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x2376F68 Offset: 0x2376F68 VA: 0x2376F68
	internal void .ctor() { }

	// RVA: 0x2376F9C Offset: 0x2376F9C VA: 0x2376F9C Slot: 4
	public override void Reset() { }

	// RVA: 0x2376FB4 Offset: 0x2376FB4 VA: 0x2376FB4 Slot: 5
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x2376FC4 Offset: 0x2376FC4 VA: 0x2376FC4 Slot: 6
	public override int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	// RVA: 0x23771A4 Offset: 0x23771A4 VA: 0x23771A4 Slot: 7
	public override int GetCharCount(byte* bytes, int count, bool flush) { }

	// RVA: 0x23772E4 Offset: 0x23772E4 VA: 0x23772E4 Slot: 8
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x23772F4 Offset: 0x23772F4 VA: 0x23772F4 Slot: 9
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	// RVA: 0x2377598 Offset: 0x2377598 VA: 0x2377598 Slot: 10
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }

	// RVA: 0x2377720 Offset: 0x2377720 VA: 0x2377720 Slot: 11
	public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	// RVA: 0x2377A18 Offset: 0x2377A18 VA: 0x2377A18 Slot: 12
	public override void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	// RVA: 0x2377C18 Offset: 0x2377C18 VA: 0x2377C18
	public bool get_MustFlush() { }

	// RVA: 0x2377C20 Offset: 0x2377C20 VA: 0x2377C20 Slot: 14
	internal virtual bool get_HasState() { }

	// RVA: 0x2377C28 Offset: 0x2377C28 VA: 0x2377C28
	internal void ClearMustFlush() { }
}

// Namespace: System.Text
[Serializable]
