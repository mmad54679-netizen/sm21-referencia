// namespace: System.Text
// kind: class
// source: dump.cs lines 59698-59959

public abstract class Encoding : ICloneable // TypeDefIndex: 454
{
	// Fields
	private static Encoding defaultEncoding; // 0x0
	private static Encoding unicodeEncoding; // 0x8
	private static Encoding bigEndianUnicode; // 0x10
	private static Encoding utf7Encoding; // 0x18
	private static Encoding utf8Encoding; // 0x20
	private static Encoding utf32Encoding; // 0x28
	private static Encoding asciiEncoding; // 0x30
	private static Encoding latin1Encoding; // 0x38
	private static Hashtable encodings; // 0x40
	internal int m_codePage; // 0x10
	internal CodePageDataItem dataItem; // 0x18
	internal bool m_deserializedFromEverett; // 0x20
	[OptionalFieldAttribute] // RVA: 0xD95E8C Offset: 0xD95E8C VA: 0xD95E8C
	private bool m_isReadOnly; // 0x21
	[OptionalFieldAttribute] // RVA: 0xD95EC4 Offset: 0xD95EC4 VA: 0xD95EC4
	internal EncoderFallback encoderFallback; // 0x28
	[OptionalFieldAttribute] // RVA: 0xD95EFC Offset: 0xD95EFC VA: 0xD95EFC
	internal DecoderFallback decoderFallback; // 0x30
	private static object s_InternalSyncObject; // 0x48

	// Properties
	private static object InternalSyncObject { get; }
	public virtual string EncodingName { get; }
	public virtual string HeaderName { get; }
	public virtual string WebName { get; }
	[ComVisibleAttribute] // RVA: 0xD9C3D4 Offset: 0xD9C3D4 VA: 0xD9C3D4
	public EncoderFallback EncoderFallback { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C3E8 Offset: 0xD9C3E8 VA: 0xD9C3E8
	public DecoderFallback DecoderFallback { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C3FC Offset: 0xD9C3FC VA: 0xD9C3FC
	public bool IsReadOnly { get; }
	public static Encoding ASCII { get; }
	private static Encoding Latin1 { get; }
	public virtual int CodePage { get; }
	public static Encoding Default { get; }
	public static Encoding Unicode { get; }
	public static Encoding BigEndianUnicode { get; }
	public static Encoding UTF7 { get; }
	public static Encoding UTF8 { get; }
	public static Encoding UTF32 { get; }

	// Methods

	// RVA: 0x237AFF4 Offset: 0x237AFF4 VA: 0x237AFF4
	protected void .ctor() { }

	// RVA: 0x2372EA0 Offset: 0x2372EA0 VA: 0x2372EA0
	protected void .ctor(int codePage) { }

	// RVA: 0x237AFFC Offset: 0x237AFFC VA: 0x237AFFC Slot: 5
	internal virtual void SetDefaultFallbacks() { }

	// RVA: 0x237B110 Offset: 0x237B110 VA: 0x237B110
	internal void OnDeserializing() { }

	// RVA: 0x237B120 Offset: 0x237B120 VA: 0x237B120
	internal void OnDeserialized() { }

	[OnDeserializingAttribute] // RVA: 0xD98CCC Offset: 0xD98CCC VA: 0xD98CCC
	// RVA: 0x237B168 Offset: 0x237B168 VA: 0x237B168
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserializedAttribute] // RVA: 0xD98CDC Offset: 0xD98CDC VA: 0xD98CDC
	// RVA: 0x237B178 Offset: 0x237B178 VA: 0x237B178
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializingAttribute] // RVA: 0xD98CEC Offset: 0xD98CEC VA: 0xD98CEC
	// RVA: 0x237B1C0 Offset: 0x237B1C0 VA: 0x237B1C0
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x237B1C8 Offset: 0x237B1C8 VA: 0x237B1C8
	internal void DeserializeEncoding(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x237B4F0 Offset: 0x237B4F0 VA: 0x237B4F0
	internal void SerializeEncoding(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x237B63C Offset: 0x237B63C VA: 0x237B63C
	private static object get_InternalSyncObject() { }

	// RVA: 0x237B6D0 Offset: 0x237B6D0 VA: 0x237B6D0
	public static Encoding GetEncoding(int codepage) { }

	// RVA: 0x237CB38 Offset: 0x237CB38 VA: 0x237CB38
	public static Encoding GetEncoding(string name) { }

	// RVA: 0x237CCE0 Offset: 0x237CCE0 VA: 0x237CCE0 Slot: 6
	public virtual byte[] GetPreamble() { }

	// RVA: 0x237CD48 Offset: 0x237CD48 VA: 0x237CD48
	private void GetDataItem() { }

	// RVA: 0x237CE80 Offset: 0x237CE80 VA: 0x237CE80 Slot: 7
	public virtual string get_EncodingName() { }

	// RVA: 0x237CE8C Offset: 0x237CE8C VA: 0x237CE8C Slot: 8
	public virtual string get_HeaderName() { }

	// RVA: 0x237CEC8 Offset: 0x237CEC8 VA: 0x237CEC8 Slot: 9
	public virtual string get_WebName() { }

	// RVA: 0x237CF04 Offset: 0x237CF04 VA: 0x237CF04
	public EncoderFallback get_EncoderFallback() { }

	// RVA: 0x237CF0C Offset: 0x237CF0C VA: 0x237CF0C
	public void set_EncoderFallback(EncoderFallback value) { }

	// RVA: 0x237CFF4 Offset: 0x237CFF4 VA: 0x237CFF4
	public DecoderFallback get_DecoderFallback() { }

	// RVA: 0x237CFFC Offset: 0x237CFFC VA: 0x237CFFC
	public void set_DecoderFallback(DecoderFallback value) { }

	[ComVisibleAttribute] // RVA: 0xD98CFC Offset: 0xD98CFC VA: 0xD98CFC
	// RVA: 0x237D0E4 Offset: 0x237D0E4 VA: 0x237D0E4 Slot: 10
	public virtual object Clone() { }

	// RVA: 0x237D174 Offset: 0x237D174 VA: 0x237D174
	public bool get_IsReadOnly() { }

	// RVA: 0x2372DF8 Offset: 0x2372DF8 VA: 0x2372DF8
	public static Encoding get_ASCII() { }

	// RVA: 0x237C480 Offset: 0x237C480 VA: 0x237C480
	private static Encoding get_Latin1() { }

	// RVA: 0x237D184 Offset: 0x237D184 VA: 0x237D184 Slot: 11
	public virtual int GetByteCount(string s) { }

	// RVA: -1 Offset: -1 Slot: 12
	public abstract int GetByteCount(char[] chars, int index, int count);

	[CLSCompliantAttribute] // RVA: 0xD98D10 Offset: 0xD98D10 VA: 0xD98D10
	[ComVisibleAttribute] // RVA: 0xD98D10 Offset: 0xD98D10 VA: 0xD98D10
	// RVA: 0x237D23C Offset: 0x237D23C VA: 0x237D23C Slot: 13
	public virtual int GetByteCount(char* chars, int count) { }

	// RVA: 0x237D3AC Offset: 0x237D3AC VA: 0x237D3AC Slot: 14
	internal virtual int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	// RVA: 0x237D3BC Offset: 0x237D3BC VA: 0x237D3BC Slot: 15
	public virtual byte[] GetBytes(char[] chars) { }

	// RVA: 0x237D484 Offset: 0x237D484 VA: 0x237D484 Slot: 16
	public virtual byte[] GetBytes(char[] chars, int index, int count) { }

	// RVA: -1 Offset: -1 Slot: 17
	public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex);

	// RVA: 0x237D544 Offset: 0x237D544 VA: 0x237D544 Slot: 18
	public virtual byte[] GetBytes(string s) { }

	// RVA: 0x237D64C Offset: 0x237D64C VA: 0x237D64C Slot: 19
	public virtual int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x237D728 Offset: 0x237D728 VA: 0x237D728 Slot: 20
	internal virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	[CLSCompliantAttribute] // RVA: 0xD98D50 Offset: 0xD98D50 VA: 0xD98D50
	[ComVisibleAttribute] // RVA: 0xD98D50 Offset: 0xD98D50 VA: 0xD98D50
	// RVA: 0x237D738 Offset: 0x237D738 VA: 0x237D738 Slot: 21
	public virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: -1 Offset: -1 Slot: 22
	public abstract int GetCharCount(byte[] bytes, int index, int count);

	[ComVisibleAttribute] // RVA: 0xD98D90 Offset: 0xD98D90 VA: 0xD98D90
	[CLSCompliantAttribute] // RVA: 0xD98D90 Offset: 0xD98D90 VA: 0xD98D90
	// RVA: 0x237D958 Offset: 0x237D958 VA: 0x237D958 Slot: 23
	public virtual int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x237DACC Offset: 0x237DACC VA: 0x237DACC Slot: 24
	internal virtual int GetCharCount(byte* bytes, int count, DecoderNLS decoder) { }

	// RVA: 0x237DADC Offset: 0x237DADC VA: 0x237DADC Slot: 25
	public virtual char[] GetChars(byte[] bytes, int index, int count) { }

	// RVA: -1 Offset: -1 Slot: 26
	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

	[ComVisibleAttribute] // RVA: 0xD98DD0 Offset: 0xD98DD0 VA: 0xD98DD0
	[CLSCompliantAttribute] // RVA: 0xD98DD0 Offset: 0xD98DD0 VA: 0xD98DD0
	// RVA: 0x237DBA0 Offset: 0x237DBA0 VA: 0x237DBA0 Slot: 27
	public virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x237DDC0 Offset: 0x237DDC0 VA: 0x237DDC0 Slot: 28
	internal virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder) { }

	// RVA: 0x237DDD0 Offset: 0x237DDD0 VA: 0x237DDD0 Slot: 29
	public virtual int get_CodePage() { }

	// RVA: 0x237DDD8 Offset: 0x237DDD8 VA: 0x237DDD8 Slot: 30
	public virtual Decoder GetDecoder() { }

	// RVA: 0x237DE78 Offset: 0x237DE78 VA: 0x237DE78
	private static Encoding CreateDefaultEncoding() { }

	// RVA: 0x237E084 Offset: 0x237E084 VA: 0x237E084
	internal void setReadOnly(bool value = True) { }

	// RVA: 0x237C0A4 Offset: 0x237C0A4 VA: 0x237C0A4
	public static Encoding get_Default() { }

	// RVA: 0x237E090 Offset: 0x237E090 VA: 0x237E090 Slot: 31
	public virtual Encoder GetEncoder() { }

	// RVA: -1 Offset: -1 Slot: 32
	public abstract int GetMaxByteCount(int charCount);

	// RVA: -1 Offset: -1 Slot: 33
	public abstract int GetMaxCharCount(int byteCount);

	// RVA: 0x237E130 Offset: 0x237E130 VA: 0x237E130 Slot: 34
	public virtual string GetString(byte[] bytes) { }

	// RVA: 0x237E1F8 Offset: 0x237E1F8 VA: 0x237E1F8 Slot: 35
	public virtual string GetString(byte[] bytes, int index, int count) { }

	// RVA: 0x237C128 Offset: 0x237C128 VA: 0x237C128
	public static Encoding get_Unicode() { }

	// RVA: 0x237C1D0 Offset: 0x237C1D0 VA: 0x237C1D0
	public static Encoding get_BigEndianUnicode() { }

	// RVA: 0x237C278 Offset: 0x237C278 VA: 0x237C278
	public static Encoding get_UTF7() { }

	// RVA: 0x237C3DC Offset: 0x237C3DC VA: 0x237C3DC
	public static Encoding get_UTF8() { }

	// RVA: 0x237C318 Offset: 0x237C318 VA: 0x237C318
	public static Encoding get_UTF32() { }

	// RVA: 0x237E224 Offset: 0x237E224 VA: 0x237E224 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x237E308 Offset: 0x237E308 VA: 0x237E308 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x237E364 Offset: 0x237E364 VA: 0x237E364 Slot: 36
	internal virtual char[] GetBestFitUnicodeToBytesData() { }

	// RVA: 0x237E3CC Offset: 0x237E3CC VA: 0x237E3CC Slot: 37
	internal virtual char[] GetBestFitBytesToUnicodeData() { }

	// RVA: 0x237E434 Offset: 0x237E434 VA: 0x237E434
	internal void ThrowBytesOverflow() { }

	// RVA: 0x2374D24 Offset: 0x2374D24 VA: 0x2374D24
	internal void ThrowBytesOverflow(EncoderNLS encoder, bool nothingEncoded) { }

	// RVA: 0x237E55C Offset: 0x237E55C VA: 0x237E55C
	internal void ThrowCharsOverflow() { }

	// RVA: 0x2375200 Offset: 0x2375200 VA: 0x2375200
	internal void ThrowCharsOverflow(DecoderNLS decoder, bool nothingDecoded) { }
}

// Namespace: 
[Serializable]
