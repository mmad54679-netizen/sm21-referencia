// namespace: System.Text
// kind: class
// source: dump.cs lines 60294-60495

public sealed class StringBuilder : ISerializable // TypeDefIndex: 463
{
	// Fields
	internal char[] m_ChunkChars; // 0x10
	internal StringBuilder m_ChunkPrevious; // 0x18
	internal int m_ChunkLength; // 0x20
	internal int m_ChunkOffset; // 0x24
	internal int m_MaxCapacity; // 0x28
	internal const int DefaultCapacity = 16;
	private const string CapacityField = "Capacity";
	private const string MaxCapacityField = "m_MaxCapacity";
	private const string StringValueField = "m_StringValue";
	private const string ThreadIDField = "m_currentThread";
	internal const int MaxChunkSize = 8000;

	// Properties
	public int Capacity { get; set; }
	public int MaxCapacity { get; }
	public int Length { get; set; }
	public char Chars { get; set; }

	// Methods

	// RVA: 0x2384374 Offset: 0x2384374 VA: 0x2384374
	public void .ctor() { }

	// RVA: 0x23763D8 Offset: 0x23763D8 VA: 0x23763D8
	public void .ctor(int capacity) { }

	// RVA: 0x23843A8 Offset: 0x23843A8 VA: 0x23843A8
	public void .ctor(string value) { }

	// RVA: 0x238437C Offset: 0x238437C VA: 0x238437C
	public void .ctor(string value, int capacity) { }

	// RVA: 0x23843B0 Offset: 0x23843B0 VA: 0x23843B0
	public void .ctor(string value, int startIndex, int length, int capacity) { }

	// RVA: 0x238471C Offset: 0x238471C VA: 0x238471C
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23849C0 Offset: 0x23849C0 VA: 0x23849C0 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2384ADC Offset: 0x2384ADC VA: 0x2384ADC
	public int get_Capacity() { }

	// RVA: 0x2384B00 Offset: 0x2384B00 VA: 0x2384B00
	public void set_Capacity(int value) { }

	// RVA: 0x2384C30 Offset: 0x2384C30 VA: 0x2384C30
	public int get_MaxCapacity() { }

	// RVA: 0x2384C38 Offset: 0x2384C38 VA: 0x2384C38 Slot: 3
	public override string ToString() { }

	// RVA: 0x2384D84 Offset: 0x2384D84 VA: 0x2384D84
	public string ToString(int startIndex, int length) { }

	// RVA: 0x2384FC4 Offset: 0x2384FC4 VA: 0x2384FC4
	public StringBuilder Clear() { }

	// RVA: 0x2376D38 Offset: 0x2376D38 VA: 0x2376D38
	public int get_Length() { }

	// RVA: 0x2384FEC Offset: 0x2384FEC VA: 0x2384FEC
	public void set_Length(int value) { }

	// RVA: 0x2382EFC Offset: 0x2382EFC VA: 0x2382EFC
	public char get_Chars(int index) { }

	// RVA: 0x2383254 Offset: 0x2383254 VA: 0x2383254
	public void set_Chars(int index, char value) { }

	// RVA: 0x2385188 Offset: 0x2385188 VA: 0x2385188
	public StringBuilder Append(char value, int repeatCount) { }

	// RVA: 0x238546C Offset: 0x238546C VA: 0x238546C
	public StringBuilder Append(char[] value, int startIndex, int charCount) { }

	// RVA: 0x2376440 Offset: 0x2376440 VA: 0x2376440
	public StringBuilder Append(string value) { }

	// RVA: 0x2385750 Offset: 0x2385750 VA: 0x2385750
	private void AppendHelper(string value) { }

	// RVA: 0x2383894 Offset: 0x2383894 VA: 0x2383894
	public StringBuilder Append(string value, int startIndex, int count) { }

	[ComVisibleAttribute] // RVA: 0xD98E10 Offset: 0xD98E10 VA: 0xD98E10
	// RVA: 0x238578C Offset: 0x238578C VA: 0x238578C
	public StringBuilder AppendLine() { }

	[ComVisibleAttribute] // RVA: 0xD98E24 Offset: 0xD98E24 VA: 0xD98E24
	// RVA: 0x23857B8 Offset: 0x23857B8 VA: 0x23857B8
	public StringBuilder AppendLine(string value) { }

	// RVA: 0x23857E8 Offset: 0x23857E8 VA: 0x23857E8
	public StringBuilder Insert(int index, string value, int count) { }

	// RVA: 0x2383350 Offset: 0x2383350 VA: 0x2383350
	public StringBuilder Remove(int startIndex, int length) { }

	// RVA: 0x2385EA0 Offset: 0x2385EA0 VA: 0x2385EA0
	public StringBuilder Append(byte value) { }

	// RVA: 0x2383EA8 Offset: 0x2383EA8 VA: 0x2383EA8
	public StringBuilder Append(char value) { }

	// RVA: 0x2385F30 Offset: 0x2385F30 VA: 0x2385F30
	public StringBuilder Append(int value) { }

	// RVA: 0x2385FC0 Offset: 0x2385FC0 VA: 0x2385FC0
	public StringBuilder Append(long value) { }

	// RVA: 0x2386050 Offset: 0x2386050 VA: 0x2386050
	public StringBuilder Append(object value) { }

	// RVA: 0x238609C Offset: 0x238609C VA: 0x238609C
	public StringBuilder Append(char[] value) { }

	// RVA: 0x23860D0 Offset: 0x23860D0 VA: 0x23860D0
	public StringBuilder Insert(int index, string value) { }

	// RVA: 0x23862C4 Offset: 0x23862C4 VA: 0x23862C4
	public StringBuilder Insert(int index, char value) { }

	// RVA: 0x23862F4 Offset: 0x23862F4 VA: 0x23862F4
	public StringBuilder AppendFormat(string format, object arg0) { }

	// RVA: 0x2386B38 Offset: 0x2386B38 VA: 0x2386B38
	public StringBuilder AppendFormat(string format, object arg0, object arg1) { }

	// RVA: 0x2386B98 Offset: 0x2386B98 VA: 0x2386B98
	public StringBuilder AppendFormat(string format, object arg0, object arg1, object arg2) { }

	// RVA: 0x2386BFC Offset: 0x2386BFC VA: 0x2386BFC
	public StringBuilder AppendFormat(string format, object[] args) { }

	// RVA: 0x2386CDC Offset: 0x2386CDC VA: 0x2386CDC
	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0) { }

	// RVA: 0x2386D44 Offset: 0x2386D44 VA: 0x2386D44
	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0, object arg1) { }

	// RVA: 0x2386DB0 Offset: 0x2386DB0 VA: 0x2386DB0
	private static void FormatError() { }

	// RVA: 0x2386350 Offset: 0x2386350 VA: 0x2386350
	internal StringBuilder AppendFormatHelper(IFormatProvider provider, string format, ParamsArray args) { }

	// RVA: 0x2386E30 Offset: 0x2386E30 VA: 0x2386E30
	public StringBuilder Replace(string oldValue, string newValue) { }

	// RVA: 0x2386E40 Offset: 0x2386E40 VA: 0x2386E40
	public StringBuilder Replace(string oldValue, string newValue, int startIndex, int count) { }

	[CLSCompliantAttribute] // RVA: 0xD98E38 Offset: 0xD98E38 VA: 0xD98E38
	// RVA: 0x2385618 Offset: 0x2385618 VA: 0x2385618
	public StringBuilder Append(char* value, int valueCount) { }

	// RVA: 0x23861B0 Offset: 0x23861B0 VA: 0x23861B0
	private void Insert(int index, char* value, int valueCount) { }

	// RVA: 0x2387264 Offset: 0x2387264 VA: 0x2387264
	private void ReplaceAllInChunk(int[] replacements, int replacementsCount, StringBuilder sourceChunk, int removeCount, string value) { }

	// RVA: 0x238717C Offset: 0x238717C VA: 0x238717C
	private bool StartsWith(StringBuilder chunk, int indexInChunk, int count, string value) { }

	// RVA: 0x2385C90 Offset: 0x2385C90 VA: 0x2385C90
	private void ReplaceInPlaceAtChunk(ref StringBuilder chunk, ref int indexInChunk, char* value, int count) { }

	// RVA: 0x2384600 Offset: 0x2384600 VA: 0x2384600
	private static void ThreadSafeCopy(char* sourcePtr, char[] destination, int destinationIndex, int count) { }

	// RVA: 0x2387474 Offset: 0x2387474 VA: 0x2387474
	private static void ThreadSafeCopy(char[] source, int sourceIndex, char[] destination, int destinationIndex, int count) { }

	// RVA: 0x23852B0 Offset: 0x23852B0 VA: 0x23852B0
	private StringBuilder FindChunkForIndex(int index) { }

	// RVA: 0x2387430 Offset: 0x2387430 VA: 0x2387430
	private StringBuilder Next(StringBuilder chunk) { }

	// RVA: 0x23852D8 Offset: 0x23852D8 VA: 0x23852D8
	private void ExpandByABlock(int minBlockCharCount) { }

	// RVA: 0x2387594 Offset: 0x2387594 VA: 0x2387594
	private void .ctor(StringBuilder from) { }

	// RVA: 0x23859A8 Offset: 0x23859A8 VA: 0x23859A8
	private void MakeRoom(int index, int count, out StringBuilder chunk, out int indexInChunk, bool doneMoveFollowingChars) { }

	// RVA: 0x23875EC Offset: 0x23875EC VA: 0x23875EC
	private void .ctor(int size, int maxCapacity, StringBuilder previousBlock) { }

	// RVA: 0x2385DA8 Offset: 0x2385DA8 VA: 0x2385DA8
	private void Remove(int startIndex, int count, out StringBuilder chunk, out int indexInChunk) { }
}

// Namespace: System.Text
