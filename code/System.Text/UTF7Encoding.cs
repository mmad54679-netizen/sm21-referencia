// namespace: System.Text
// kind: class
// source: dump.cs lines 60782-60891

public class UTF7Encoding : Encoding // TypeDefIndex: 469
{
	// Fields
	private byte[] base64Bytes; // 0x38
	private sbyte[] base64Values; // 0x40
	private bool[] directEncode; // 0x48
	[OptionalFieldAttribute] // RVA: 0xD95F7C Offset: 0xD95F7C VA: 0xD95F7C
	private bool m_allowOptionals; // 0x50

	// Methods

	// RVA: 0x21303F8 Offset: 0x21303F8 VA: 0x21303F8
	public void .ctor() { }

	// RVA: 0x2130428 Offset: 0x2130428 VA: 0x2130428
	public void .ctor(bool allowOptionals) { }

	// RVA: 0x2130460 Offset: 0x2130460 VA: 0x2130460
	private void MakeTables() { }

	// RVA: 0x21306BC Offset: 0x21306BC VA: 0x21306BC Slot: 5
	internal override void SetDefaultFallbacks() { }

	[OnDeserializingAttribute] // RVA: 0xD98FD4 Offset: 0xD98FD4 VA: 0xD98FD4
	// RVA: 0x2130764 Offset: 0x2130764 VA: 0x2130764
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserializedAttribute] // RVA: 0xD98FE4 Offset: 0xD98FE4 VA: 0xD98FE4
	// RVA: 0x213076C Offset: 0x213076C VA: 0x213076C
	private void OnDeserialized(StreamingContext ctx) { }

	[ComVisibleAttribute] // RVA: 0xD98FF4 Offset: 0xD98FF4 VA: 0xD98FF4
	// RVA: 0x2130814 Offset: 0x2130814 VA: 0x2130814 Slot: 0
	public override bool Equals(object value) { }

	[ComVisibleAttribute] // RVA: 0xD99008 Offset: 0xD99008 VA: 0xD99008
	// RVA: 0x2130908 Offset: 0x2130908 VA: 0x2130908 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2130978 Offset: 0x2130978 VA: 0x2130978 Slot: 12
	public override int GetByteCount(char[] chars, int index, int count) { }

	[ComVisibleAttribute] // RVA: 0xD9901C Offset: 0xD9901C VA: 0xD9901C
	// RVA: 0x2130B4C Offset: 0x2130B4C VA: 0x2130B4C Slot: 11
	public override int GetByteCount(string s) { }

	[CLSCompliantAttribute] // RVA: 0xD99030 Offset: 0xD99030 VA: 0xD99030
	[ComVisibleAttribute] // RVA: 0xD99030 Offset: 0xD99030 VA: 0xD99030
	// RVA: 0x2130BFC Offset: 0x2130BFC VA: 0x2130BFC Slot: 13
	public override int GetByteCount(char* chars, int count) { }

	[ComVisibleAttribute] // RVA: 0xD99070 Offset: 0xD99070 VA: 0xD99070
	// RVA: 0x2130D18 Offset: 0x2130D18 VA: 0x2130D18 Slot: 19
	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x2130F88 Offset: 0x2130F88 VA: 0x2130F88 Slot: 17
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[ComVisibleAttribute] // RVA: 0xD99084 Offset: 0xD99084 VA: 0xD99084
	[CLSCompliantAttribute] // RVA: 0xD99084 Offset: 0xD99084 VA: 0xD99084
	// RVA: 0x2131228 Offset: 0x2131228 VA: 0x2131228 Slot: 21
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x213138C Offset: 0x213138C VA: 0x213138C Slot: 22
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliantAttribute] // RVA: 0xD990C4 Offset: 0xD990C4 VA: 0xD990C4
	[ComVisibleAttribute] // RVA: 0xD990C4 Offset: 0xD990C4 VA: 0xD990C4
	// RVA: 0x2131560 Offset: 0x2131560 VA: 0x2131560 Slot: 23
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x213167C Offset: 0x213167C VA: 0x213167C Slot: 26
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[ComVisibleAttribute] // RVA: 0xD99104 Offset: 0xD99104 VA: 0xD99104
	[CLSCompliantAttribute] // RVA: 0xD99104 Offset: 0xD99104 VA: 0xD99104
	// RVA: 0x213191C Offset: 0x213191C VA: 0x213191C Slot: 27
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	[ComVisibleAttribute] // RVA: 0xD99144 Offset: 0xD99144 VA: 0xD99144
	// RVA: 0x2131A80 Offset: 0x2131A80 VA: 0x2131A80 Slot: 35
	public override string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x2131C58 Offset: 0x2131C58 VA: 0x2131C58 Slot: 14
	internal override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder) { }

	// RVA: 0x2131C74 Offset: 0x2131C74 VA: 0x2131C74 Slot: 20
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	// RVA: 0x2132038 Offset: 0x2132038 VA: 0x2132038 Slot: 24
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	// RVA: 0x2132054 Offset: 0x2132054 VA: 0x2132054 Slot: 28
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	// RVA: 0x2132314 Offset: 0x2132314 VA: 0x2132314 Slot: 30
	public override Decoder GetDecoder() { }

	// RVA: 0x2132380 Offset: 0x2132380 VA: 0x2132380 Slot: 31
	public override Encoder GetEncoder() { }

	// RVA: 0x21323EC Offset: 0x21323EC VA: 0x21323EC Slot: 32
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x21324B0 Offset: 0x21324B0 VA: 0x21324B0 Slot: 33
	public override int GetMaxCharCount(int byteCount) { }
}

// Namespace: 
[Serializable]
