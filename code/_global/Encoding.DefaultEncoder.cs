// namespace: (global)
// kind: class
// source: dump.cs lines 59960-59995

internal class Encoding.DefaultEncoder : Encoder, ISerializable, IObjectReference // TypeDefIndex: 455
{
	// Fields
	private Encoding m_encoding; // 0x20
	private bool m_hasInitializedEncoding; // 0x28
	internal char charLeftOver; // 0x2A

	// Methods

	// RVA: 0x237E0FC Offset: 0x237E0FC VA: 0x237E0FC
	public void .ctor(Encoding encoding) { }

	// RVA: 0x237EA64 Offset: 0x237EA64 VA: 0x237EA64
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x237ED0C Offset: 0x237ED0C VA: 0x237ED0C Slot: 12
	public object GetRealObject(StreamingContext context) { }

	// RVA: 0x237EDCC Offset: 0x237EDCC VA: 0x237EDCC Slot: 11
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x237EE70 Offset: 0x237EE70 VA: 0x237EE70 Slot: 5
	public override int GetByteCount(char[] chars, int index, int count, bool flush) { }

	// RVA: 0x237EE90 Offset: 0x237EE90 VA: 0x237EE90 Slot: 6
	public override int GetByteCount(char* chars, int count, bool flush) { }

	// RVA: 0x237EEB4 Offset: 0x237EEB4 VA: 0x237EEB4 Slot: 7
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush) { }

	// RVA: 0x237EED8 Offset: 0x237EED8 VA: 0x237EED8 Slot: 8
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }
}

// Namespace: 
[Serializable]
