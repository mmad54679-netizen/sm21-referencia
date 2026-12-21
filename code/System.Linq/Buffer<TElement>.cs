// namespace: System.Linq
// kind: struct
// source: dump.cs lines 242436-242599

internal struct Buffer<TElement> // TypeDefIndex: 3131
{
	// Fields
	internal TElement[] items; // 0x0
	internal int count; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(IEnumerable<TElement> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF56900 Offset: 0xF56900 VA: 0xF56900
	|-Buffer<CupTeamsInfo>..ctor
	|
	|-RVA: 0xF56910 Offset: 0xF56910 VA: 0xF56910
	|-Buffer<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0xF56920 Offset: 0xF56920 VA: 0xF56920
	|-Buffer<bool>..ctor
	|
	|-RVA: 0xF56930 Offset: 0xF56930 VA: 0xF56930
	|-Buffer<byte>..ctor
	|
	|-RVA: 0xF56940 Offset: 0xF56940 VA: 0xF56940
	|-Buffer<KeyValuePair<DateTime, int>>..ctor
	|
	|-RVA: 0xF56950 Offset: 0xF56950 VA: 0xF56950
	|-Buffer<KeyValuePair<short, double>>..ctor
	|
	|-RVA: 0xF56960 Offset: 0xF56960 VA: 0xF56960
	|-Buffer<KeyValuePair<short, short>>..ctor
	|
	|-RVA: 0xF56970 Offset: 0xF56970 VA: 0xF56970
	|-Buffer<KeyValuePair<short, float>>..ctor
	|
	|-RVA: 0xF56980 Offset: 0xF56980 VA: 0xF56980
	|-Buffer<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0xF56990 Offset: 0xF56990 VA: 0xF56990
	|-Buffer<KeyValuePair<int, double>>..ctor
	|
	|-RVA: 0xF569A0 Offset: 0xF569A0 VA: 0xF569A0
	|-Buffer<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0xF569B0 Offset: 0xF569B0 VA: 0xF569B0
	|-Buffer<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0xF569C0 Offset: 0xF569C0 VA: 0xF569C0
	|-Buffer<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0xF569D0 Offset: 0xF569D0 VA: 0xF569D0
	|-Buffer<KeyValuePair<Int32Enum, object>>..ctor
	|
	|-RVA: 0xF569E0 Offset: 0xF569E0 VA: 0xF569E0
	|-Buffer<double>..ctor
	|
	|-RVA: 0xF569F0 Offset: 0xF569F0 VA: 0xF569F0
	|-Buffer<short>..ctor
	|
	|-RVA: 0xF56A00 Offset: 0xF56A00 VA: 0xF56A00
	|-Buffer<int>..ctor
	|
	|-RVA: 0xF56A10 Offset: 0xF56A10 VA: 0xF56A10
	|-Buffer<IntPtr>..ctor
	|
	|-RVA: 0xF56A20 Offset: 0xF56A20 VA: 0xF56A20
	|-Buffer<object>..ctor
	|
	|-RVA: 0xF56A30 Offset: 0xF56A30 VA: 0xF56A30
	|-Buffer<float>..ctor
	|
	|-RVA: 0xF56A40 Offset: 0xF56A40 VA: 0xF56A40
	|-Buffer<uint>..ctor
	|
	|-RVA: 0xF56A50 Offset: 0xF56A50 VA: 0xF56A50
	|-Buffer<Color>..ctor
	|
	|-RVA: 0xF56A60 Offset: 0xF56A60 VA: 0xF56A60
	|-Buffer<RaycastHit2D>..ctor
	|
	|-RVA: 0xF56A70 Offset: 0xF56A70 VA: 0xF56A70
	|-Buffer<Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	internal TElement[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF56908 Offset: 0xF56908 VA: 0xF56908
	|-Buffer<CupTeamsInfo>.ToArray
	|
	|-RVA: 0xF56918 Offset: 0xF56918 VA: 0xF56918
	|-Buffer<LeagueWeekNumInfo>.ToArray
	|
	|-RVA: 0xF56928 Offset: 0xF56928 VA: 0xF56928
	|-Buffer<bool>.ToArray
	|
	|-RVA: 0xF56938 Offset: 0xF56938 VA: 0xF56938
	|-Buffer<byte>.ToArray
	|
	|-RVA: 0xF56948 Offset: 0xF56948 VA: 0xF56948
	|-Buffer<KeyValuePair<DateTime, int>>.ToArray
	|
	|-RVA: 0xF56958 Offset: 0xF56958 VA: 0xF56958
	|-Buffer<KeyValuePair<short, double>>.ToArray
	|
	|-RVA: 0xF56968 Offset: 0xF56968 VA: 0xF56968
	|-Buffer<KeyValuePair<short, short>>.ToArray
	|
	|-RVA: 0xF56978 Offset: 0xF56978 VA: 0xF56978
	|-Buffer<KeyValuePair<short, float>>.ToArray
	|
	|-RVA: 0xF56988 Offset: 0xF56988 VA: 0xF56988
	|-Buffer<KeyValuePair<int, byte>>.ToArray
	|
	|-RVA: 0xF56998 Offset: 0xF56998 VA: 0xF56998
	|-Buffer<KeyValuePair<int, double>>.ToArray
	|
	|-RVA: 0xF569A8 Offset: 0xF569A8 VA: 0xF569A8
	|-Buffer<KeyValuePair<int, int>>.ToArray
	|
	|-RVA: 0xF569B8 Offset: 0xF569B8 VA: 0xF569B8
	|-Buffer<KeyValuePair<int, object>>.ToArray
	|
	|-RVA: 0xF569C8 Offset: 0xF569C8 VA: 0xF569C8
	|-Buffer<KeyValuePair<int, float>>.ToArray
	|
	|-RVA: 0xF569D8 Offset: 0xF569D8 VA: 0xF569D8
	|-Buffer<KeyValuePair<Int32Enum, object>>.ToArray
	|
	|-RVA: 0xF569E8 Offset: 0xF569E8 VA: 0xF569E8
	|-Buffer<double>.ToArray
	|
	|-RVA: 0xF569F8 Offset: 0xF569F8 VA: 0xF569F8
	|-Buffer<short>.ToArray
	|
	|-RVA: 0xF56A08 Offset: 0xF56A08 VA: 0xF56A08
	|-Buffer<int>.ToArray
	|
	|-RVA: 0xF56A18 Offset: 0xF56A18 VA: 0xF56A18
	|-Buffer<IntPtr>.ToArray
	|
	|-RVA: 0xF56A28 Offset: 0xF56A28 VA: 0xF56A28
	|-Buffer<object>.ToArray
	|
	|-RVA: 0xF56A38 Offset: 0xF56A38 VA: 0xF56A38
	|-Buffer<float>.ToArray
	|
	|-RVA: 0xF56A48 Offset: 0xF56A48 VA: 0xF56A48
	|-Buffer<uint>.ToArray
	|
	|-RVA: 0xF56A58 Offset: 0xF56A58 VA: 0xF56A58
	|-Buffer<Color>.ToArray
	|
	|-RVA: 0xF56A68 Offset: 0xF56A68 VA: 0xF56A68
	|-Buffer<RaycastHit2D>.ToArray
	|
	|-RVA: 0xF56A78 Offset: 0xF56A78 VA: 0xF56A78
	|-Buffer<Vector3>.ToArray
	*/
}

// Namespace: System.Linq.Expressions
