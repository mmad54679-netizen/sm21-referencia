// namespace: (global)
// kind: class
// source: dump.cs lines 59996-60035

internal class Encoding.DefaultDecoder : Decoder, ISerializable, IObjectReference // TypeDefIndex: 456
{
	// Fields
	private Encoding m_encoding; // 0x20
	private bool m_hasInitializedEncoding; // 0x28

	// Methods

	// RVA: 0x237DE44 Offset: 0x237DE44 VA: 0x237DE44
	public void .ctor(Encoding encoding) { }

	// RVA: 0x237E684 Offset: 0x237E684 VA: 0x237E684
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x237E8B8 Offset: 0x237E8B8 VA: 0x237E8B8 Slot: 14
	public object GetRealObject(StreamingContext context) { }

	// RVA: 0x237E910 Offset: 0x237E910 VA: 0x237E910 Slot: 13
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x237E9B4 Offset: 0x237E9B4 VA: 0x237E9B4 Slot: 5
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x237E9C4 Offset: 0x237E9C4 VA: 0x237E9C4 Slot: 6
	public override int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	// RVA: 0x237E9E8 Offset: 0x237E9E8 VA: 0x237E9E8 Slot: 7
	public override int GetCharCount(byte* bytes, int count, bool flush) { }

	// RVA: 0x237EA0C Offset: 0x237EA0C VA: 0x237EA0C Slot: 8
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x237EA1C Offset: 0x237EA1C VA: 0x237EA1C Slot: 9
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	// RVA: 0x237EA40 Offset: 0x237EA40 VA: 0x237EA40 Slot: 10
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }
}

// Namespace: 
