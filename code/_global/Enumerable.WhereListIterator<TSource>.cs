// namespace: (global)
// kind: class
// source: dump.cs lines 232446-232697

private class Enumerable.WhereListIterator<TSource> : Enumerable.Iterator<TSource> // TypeDefIndex: 3093
{
	// Fields
	private List<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private List.Enumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(List<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232D9B8 Offset: 0x232D9B8 VA: 0x232D9B8
	|-Enumerable.WhereListIterator<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x232DC48 Offset: 0x232DC48 VA: 0x232DC48
	|-Enumerable.WhereListIterator<bool>..ctor
	|
	|-RVA: 0x232DE84 Offset: 0x232DE84 VA: 0x232DE84
	|-Enumerable.WhereListIterator<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x232E0C4 Offset: 0x232E0C4 VA: 0x232E0C4
	|-Enumerable.WhereListIterator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x232E2FC Offset: 0x232E2FC VA: 0x232E2FC
	|-Enumerable.WhereListIterator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x232E534 Offset: 0x232E534 VA: 0x232E534
	|-Enumerable.WhereListIterator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x232E774 Offset: 0x232E774 VA: 0x232E774
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x232E9B4 Offset: 0x232E9B4 VA: 0x232E9B4
	|-Enumerable.WhereListIterator<short>..ctor
	|
	|-RVA: 0x232EBEC Offset: 0x232EBEC VA: 0x232EBEC
	|-Enumerable.WhereListIterator<int>..ctor
	|
	|-RVA: 0x232EE24 Offset: 0x232EE24 VA: 0x232EE24
	|-Enumerable.WhereListIterator<object>..ctor
	|
	|-RVA: 0x232F05C Offset: 0x232F05C VA: 0x232F05C
	|-Enumerable.WhereListIterator<float>..ctor
	|
	|-RVA: 0x232F29C Offset: 0x232F29C VA: 0x232F29C
	|-Enumerable.WhereListIterator<RaycastHit2D>..ctor
	|
	|-RVA: 0x232F530 Offset: 0x232F530 VA: 0x232F530
	|-Enumerable.WhereListIterator<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TSource> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232DA04 Offset: 0x232DA04 VA: 0x232DA04
	|-Enumerable.WhereListIterator<CandleChartData.CandleValue>.Clone
	|
	|-RVA: 0x232DC94 Offset: 0x232DC94 VA: 0x232DC94
	|-Enumerable.WhereListIterator<bool>.Clone
	|
	|-RVA: 0x232DED0 Offset: 0x232DED0 VA: 0x232DED0
	|-Enumerable.WhereListIterator<KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x232E110 Offset: 0x232E110 VA: 0x232E110
	|-Enumerable.WhereListIterator<KeyValuePair<int, short>>.Clone
	|
	|-RVA: 0x232E348 Offset: 0x232E348 VA: 0x232E348
	|-Enumerable.WhereListIterator<KeyValuePair<int, int>>.Clone
	|
	|-RVA: 0x232E580 Offset: 0x232E580 VA: 0x232E580
	|-Enumerable.WhereListIterator<KeyValuePair<int, object>>.Clone
	|
	|-RVA: 0x232E7C0 Offset: 0x232E7C0 VA: 0x232E7C0
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x232EA00 Offset: 0x232EA00 VA: 0x232EA00
	|-Enumerable.WhereListIterator<short>.Clone
	|
	|-RVA: 0x232EC38 Offset: 0x232EC38 VA: 0x232EC38
	|-Enumerable.WhereListIterator<int>.Clone
	|
	|-RVA: 0x232EE70 Offset: 0x232EE70 VA: 0x232EE70
	|-Enumerable.WhereListIterator<object>.Clone
	|
	|-RVA: 0x232F0A8 Offset: 0x232F0A8 VA: 0x232F0A8
	|-Enumerable.WhereListIterator<float>.Clone
	|
	|-RVA: 0x232F2E8 Offset: 0x232F2E8 VA: 0x232F2E8
	|-Enumerable.WhereListIterator<RaycastHit2D>.Clone
	|
	|-RVA: 0x232F57C Offset: 0x232F57C VA: 0x232F57C
	|-Enumerable.WhereListIterator<paragraph>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232DA74 Offset: 0x232DA74 VA: 0x232DA74
	|-Enumerable.WhereListIterator<CandleChartData.CandleValue>.MoveNext
	|
	|-RVA: 0x232DD04 Offset: 0x232DD04 VA: 0x232DD04
	|-Enumerable.WhereListIterator<bool>.MoveNext
	|
	|-RVA: 0x232DF40 Offset: 0x232DF40 VA: 0x232DF40
	|-Enumerable.WhereListIterator<KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x232E180 Offset: 0x232E180 VA: 0x232E180
	|-Enumerable.WhereListIterator<KeyValuePair<int, short>>.MoveNext
	|
	|-RVA: 0x232E3B8 Offset: 0x232E3B8 VA: 0x232E3B8
	|-Enumerable.WhereListIterator<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0x232E5F0 Offset: 0x232E5F0 VA: 0x232E5F0
	|-Enumerable.WhereListIterator<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x232E830 Offset: 0x232E830 VA: 0x232E830
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x232EA70 Offset: 0x232EA70 VA: 0x232EA70
	|-Enumerable.WhereListIterator<short>.MoveNext
	|
	|-RVA: 0x232ECA8 Offset: 0x232ECA8 VA: 0x232ECA8
	|-Enumerable.WhereListIterator<int>.MoveNext
	|
	|-RVA: 0x232EEE0 Offset: 0x232EEE0 VA: 0x232EEE0
	|-Enumerable.WhereListIterator<object>.MoveNext
	|
	|-RVA: 0x232F118 Offset: 0x232F118 VA: 0x232F118
	|-Enumerable.WhereListIterator<float>.MoveNext
	|
	|-RVA: 0x232F358 Offset: 0x232F358 VA: 0x232F358
	|-Enumerable.WhereListIterator<RaycastHit2D>.MoveNext
	|
	|-RVA: 0x232F5EC Offset: 0x232F5EC VA: 0x232F5EC
	|-Enumerable.WhereListIterator<paragraph>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18E9CE0 Offset: 0x18E9CE0 VA: 0x18E9CE0
	|-Enumerable.WhereListIterator<bool>.Select<object>
	|
	|-RVA: 0x18E9D58 Offset: 0x18E9D58 VA: 0x18E9D58
	|-Enumerable.WhereListIterator<KeyValuePair<int, int>>.Select<int>
	|
	|-RVA: 0x18E9DD0 Offset: 0x18E9DD0 VA: 0x18E9DD0
	|-Enumerable.WhereListIterator<KeyValuePair<int, object>>.Select<int>
	|
	|-RVA: 0x18E9E48 Offset: 0x18E9E48 VA: 0x18E9E48
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E9EC0 Offset: 0x18E9EC0 VA: 0x18E9EC0
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E9F38 Offset: 0x18E9F38 VA: 0x18E9F38
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E9FB0 Offset: 0x18E9FB0 VA: 0x18E9FB0
	|-Enumerable.WhereListIterator<int>.Select<int>
	|
	|-RVA: 0x18EA028 Offset: 0x18EA028 VA: 0x18EA028
	|-Enumerable.WhereListIterator<int>.Select<object>
	|
	|-RVA: 0x18EA0A0 Offset: 0x18EA0A0 VA: 0x18EA0A0
	|-Enumerable.WhereListIterator<int>.Select<float>
	|
	|-RVA: 0x18EA118 Offset: 0x18EA118 VA: 0x18EA118
	|-Enumerable.WhereListIterator<object>.Select<byte>
	|
	|-RVA: 0x18EA190 Offset: 0x18EA190 VA: 0x18EA190
	|-Enumerable.WhereListIterator<object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18EA208 Offset: 0x18EA208 VA: 0x18EA208
	|-Enumerable.WhereListIterator<object>.Select<short>
	|
	|-RVA: 0x18EA280 Offset: 0x18EA280 VA: 0x18EA280
	|-Enumerable.WhereListIterator<object>.Select<int>
	|
	|-RVA: 0x18EA2F8 Offset: 0x18EA2F8 VA: 0x18EA2F8
	|-Enumerable.WhereListIterator<object>.Select<Int32Enum>
	|
	|-RVA: 0x18EA370 Offset: 0x18EA370 VA: 0x18EA370
	|-Enumerable.WhereListIterator<object>.Select<IntPtr>
	|
	|-RVA: 0x18EA3E8 Offset: 0x18EA3E8 VA: 0x18EA3E8
	|-Enumerable.WhereListIterator<object>.Select<object>
	|
	|-RVA: 0x18EA460 Offset: 0x18EA460 VA: 0x18EA460
	|-Enumerable.WhereListIterator<object>.Select<float>
	|
	|-RVA: 0x18EA4D8 Offset: 0x18EA4D8 VA: 0x18EA4D8
	|-Enumerable.WhereListIterator<object>.Select<Vector3>
	|
	|-RVA: 0x18EA550 Offset: 0x18EA550 VA: 0x18EA550
	|-Enumerable.WhereListIterator<float>.Select<double>
	|
	|-RVA: 0x18EA5C8 Offset: 0x18EA5C8 VA: 0x18EA5C8
	|-Enumerable.WhereListIterator<float>.Select<int>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232DBBC Offset: 0x232DBBC VA: 0x232DBBC
	|-Enumerable.WhereListIterator<CandleChartData.CandleValue>.Where
	|
	|-RVA: 0x232DDF8 Offset: 0x232DDF8 VA: 0x232DDF8
	|-Enumerable.WhereListIterator<bool>.Where
	|
	|-RVA: 0x232E038 Offset: 0x232E038 VA: 0x232E038
	|-Enumerable.WhereListIterator<KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x232E270 Offset: 0x232E270 VA: 0x232E270
	|-Enumerable.WhereListIterator<KeyValuePair<int, short>>.Where
	|
	|-RVA: 0x232E4A8 Offset: 0x232E4A8 VA: 0x232E4A8
	|-Enumerable.WhereListIterator<KeyValuePair<int, int>>.Where
	|
	|-RVA: 0x232E6E8 Offset: 0x232E6E8 VA: 0x232E6E8
	|-Enumerable.WhereListIterator<KeyValuePair<int, object>>.Where
	|
	|-RVA: 0x232E928 Offset: 0x232E928 VA: 0x232E928
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x232EB60 Offset: 0x232EB60 VA: 0x232EB60
	|-Enumerable.WhereListIterator<short>.Where
	|
	|-RVA: 0x232ED98 Offset: 0x232ED98 VA: 0x232ED98
	|-Enumerable.WhereListIterator<int>.Where
	|
	|-RVA: 0x232EFD0 Offset: 0x232EFD0 VA: 0x232EFD0
	|-Enumerable.WhereListIterator<object>.Where
	|
	|-RVA: 0x232F210 Offset: 0x232F210 VA: 0x232F210
	|-Enumerable.WhereListIterator<float>.Where
	|
	|-RVA: 0x232F4A4 Offset: 0x232F4A4 VA: 0x232F4A4
	|-Enumerable.WhereListIterator<RaycastHit2D>.Where
	|
	|-RVA: 0x232F724 Offset: 0x232F724 VA: 0x232F724
	|-Enumerable.WhereListIterator<paragraph>.Where
	*/
}

// Namespace: 
