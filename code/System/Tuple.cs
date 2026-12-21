// namespace: System
// kind: class
// source: dump.cs lines 35453-35487

public static class Tuple // TypeDefIndex: 121
{
	// Methods

	// RVA: -1 Offset: -1
	public static Tuple<T1, T2> Create<T1, T2>(T1 item1, T2 item2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19245D8 Offset: 0x19245D8 VA: 0x19245D8
	|-Tuple.Create<Dictionary<int, float>, Dictionary<int, float>>
	|-Tuple.Create<Assembly, Assembly>
	|-Tuple.Create<Stream, Stream.ReadWriteTask>
	|-Tuple.Create<object, object>
	*/

	// RVA: -1 Offset: -1
	public static Tuple<T1, T2, T3> Create<T1, T2, T3>(T1 item1, T2 item2, T3 item3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1924644 Offset: 0x1924644 VA: 0x1924644
	|-Tuple.Create<object, object, object>
	*/

	// RVA: 0x284BA60 Offset: 0x284BA60 VA: 0x284BA60
	internal static int CombineHashCodes(int h1, int h2) { }

	// RVA: 0x284BA6C Offset: 0x284BA6C VA: 0x284BA6C
	internal static int CombineHashCodes(int h1, int h2, int h3) { }

	// RVA: 0x284BA80 Offset: 0x284BA80 VA: 0x284BA80
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4) { }
}

// Namespace: System
[Serializable]
