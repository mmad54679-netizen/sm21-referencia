// namespace: (global)
// kind: class
// source: dump.cs lines 232194-232445

private class Enumerable.WhereArrayIterator<TSource> : Enumerable.Iterator<TSource> // TypeDefIndex: 3092
{
	// Fields
	private TSource[] source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private int index; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TSource[] source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A45D4 Offset: 0x25A45D4 VA: 0x25A45D4
	|-Enumerable.WhereArrayIterator<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x25A482C Offset: 0x25A482C VA: 0x25A482C
	|-Enumerable.WhereArrayIterator<bool>..ctor
	|
	|-RVA: 0x25A4A30 Offset: 0x25A4A30 VA: 0x25A4A30
	|-Enumerable.WhereArrayIterator<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x25A4C34 Offset: 0x25A4C34 VA: 0x25A4C34
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x25A4E34 Offset: 0x25A4E34 VA: 0x25A4E34
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x25A5034 Offset: 0x25A5034 VA: 0x25A5034
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x25A5238 Offset: 0x25A5238 VA: 0x25A5238
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x25A543C Offset: 0x25A543C VA: 0x25A543C
	|-Enumerable.WhereArrayIterator<short>..ctor
	|
	|-RVA: 0x25A563C Offset: 0x25A563C VA: 0x25A563C
	|-Enumerable.WhereArrayIterator<int>..ctor
	|
	|-RVA: 0x25A583C Offset: 0x25A583C VA: 0x25A583C
	|-Enumerable.WhereArrayIterator<object>..ctor
	|
	|-RVA: 0x25A5A3C Offset: 0x25A5A3C VA: 0x25A5A3C
	|-Enumerable.WhereArrayIterator<float>..ctor
	|
	|-RVA: 0x25A5C3C Offset: 0x25A5C3C VA: 0x25A5C3C
	|-Enumerable.WhereArrayIterator<RaycastHit2D>..ctor
	|
	|-RVA: 0x25A5E98 Offset: 0x25A5E98 VA: 0x25A5E98
	|-Enumerable.WhereArrayIterator<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TSource> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A4620 Offset: 0x25A4620 VA: 0x25A4620
	|-Enumerable.WhereArrayIterator<CandleChartData.CandleValue>.Clone
	|
	|-RVA: 0x25A4878 Offset: 0x25A4878 VA: 0x25A4878
	|-Enumerable.WhereArrayIterator<bool>.Clone
	|
	|-RVA: 0x25A4A7C Offset: 0x25A4A7C VA: 0x25A4A7C
	|-Enumerable.WhereArrayIterator<KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x25A4C80 Offset: 0x25A4C80 VA: 0x25A4C80
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, short>>.Clone
	|
	|-RVA: 0x25A4E80 Offset: 0x25A4E80 VA: 0x25A4E80
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, int>>.Clone
	|
	|-RVA: 0x25A5080 Offset: 0x25A5080 VA: 0x25A5080
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, object>>.Clone
	|
	|-RVA: 0x25A5284 Offset: 0x25A5284 VA: 0x25A5284
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x25A5488 Offset: 0x25A5488 VA: 0x25A5488
	|-Enumerable.WhereArrayIterator<short>.Clone
	|
	|-RVA: 0x25A5688 Offset: 0x25A5688 VA: 0x25A5688
	|-Enumerable.WhereArrayIterator<int>.Clone
	|
	|-RVA: 0x25A5888 Offset: 0x25A5888 VA: 0x25A5888
	|-Enumerable.WhereArrayIterator<object>.Clone
	|
	|-RVA: 0x25A5A88 Offset: 0x25A5A88 VA: 0x25A5A88
	|-Enumerable.WhereArrayIterator<float>.Clone
	|
	|-RVA: 0x25A5C88 Offset: 0x25A5C88 VA: 0x25A5C88
	|-Enumerable.WhereArrayIterator<RaycastHit2D>.Clone
	|
	|-RVA: 0x25A5EE4 Offset: 0x25A5EE4 VA: 0x25A5EE4
	|-Enumerable.WhereArrayIterator<paragraph>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A4690 Offset: 0x25A4690 VA: 0x25A4690
	|-Enumerable.WhereArrayIterator<CandleChartData.CandleValue>.MoveNext
	|
	|-RVA: 0x25A48E8 Offset: 0x25A48E8 VA: 0x25A48E8
	|-Enumerable.WhereArrayIterator<bool>.MoveNext
	|
	|-RVA: 0x25A4AEC Offset: 0x25A4AEC VA: 0x25A4AEC
	|-Enumerable.WhereArrayIterator<KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x25A4CF0 Offset: 0x25A4CF0 VA: 0x25A4CF0
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, short>>.MoveNext
	|
	|-RVA: 0x25A4EF0 Offset: 0x25A4EF0 VA: 0x25A4EF0
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0x25A50F0 Offset: 0x25A50F0 VA: 0x25A50F0
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x25A52F4 Offset: 0x25A52F4 VA: 0x25A52F4
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x25A54F8 Offset: 0x25A54F8 VA: 0x25A54F8
	|-Enumerable.WhereArrayIterator<short>.MoveNext
	|
	|-RVA: 0x25A56F8 Offset: 0x25A56F8 VA: 0x25A56F8
	|-Enumerable.WhereArrayIterator<int>.MoveNext
	|
	|-RVA: 0x25A58F8 Offset: 0x25A58F8 VA: 0x25A58F8
	|-Enumerable.WhereArrayIterator<object>.MoveNext
	|
	|-RVA: 0x25A5AF8 Offset: 0x25A5AF8 VA: 0x25A5AF8
	|-Enumerable.WhereArrayIterator<float>.MoveNext
	|
	|-RVA: 0x25A5CF8 Offset: 0x25A5CF8 VA: 0x25A5CF8
	|-Enumerable.WhereArrayIterator<RaycastHit2D>.MoveNext
	|
	|-RVA: 0x25A5F54 Offset: 0x25A5F54 VA: 0x25A5F54
	|-Enumerable.WhereArrayIterator<paragraph>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18E87C8 Offset: 0x18E87C8 VA: 0x18E87C8
	|-Enumerable.WhereArrayIterator<bool>.Select<object>
	|
	|-RVA: 0x18E8840 Offset: 0x18E8840 VA: 0x18E8840
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, int>>.Select<int>
	|
	|-RVA: 0x18E88B8 Offset: 0x18E88B8 VA: 0x18E88B8
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, object>>.Select<int>
	|
	|-RVA: 0x18E8930 Offset: 0x18E8930 VA: 0x18E8930
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E89A8 Offset: 0x18E89A8 VA: 0x18E89A8
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E8A20 Offset: 0x18E8A20 VA: 0x18E8A20
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E8A98 Offset: 0x18E8A98 VA: 0x18E8A98
	|-Enumerable.WhereArrayIterator<int>.Select<int>
	|
	|-RVA: 0x18E8B10 Offset: 0x18E8B10 VA: 0x18E8B10
	|-Enumerable.WhereArrayIterator<int>.Select<object>
	|
	|-RVA: 0x18E8B88 Offset: 0x18E8B88 VA: 0x18E8B88
	|-Enumerable.WhereArrayIterator<int>.Select<float>
	|
	|-RVA: 0x18E8C00 Offset: 0x18E8C00 VA: 0x18E8C00
	|-Enumerable.WhereArrayIterator<object>.Select<byte>
	|
	|-RVA: 0x18E8C78 Offset: 0x18E8C78 VA: 0x18E8C78
	|-Enumerable.WhereArrayIterator<object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E8CF0 Offset: 0x18E8CF0 VA: 0x18E8CF0
	|-Enumerable.WhereArrayIterator<object>.Select<short>
	|
	|-RVA: 0x18E8D68 Offset: 0x18E8D68 VA: 0x18E8D68
	|-Enumerable.WhereArrayIterator<object>.Select<int>
	|
	|-RVA: 0x18E8DE0 Offset: 0x18E8DE0 VA: 0x18E8DE0
	|-Enumerable.WhereArrayIterator<object>.Select<Int32Enum>
	|
	|-RVA: 0x18E8E58 Offset: 0x18E8E58 VA: 0x18E8E58
	|-Enumerable.WhereArrayIterator<object>.Select<IntPtr>
	|
	|-RVA: 0x18E8ED0 Offset: 0x18E8ED0 VA: 0x18E8ED0
	|-Enumerable.WhereArrayIterator<object>.Select<object>
	|
	|-RVA: 0x18E8F48 Offset: 0x18E8F48 VA: 0x18E8F48
	|-Enumerable.WhereArrayIterator<object>.Select<float>
	|
	|-RVA: 0x18E8FC0 Offset: 0x18E8FC0 VA: 0x18E8FC0
	|-Enumerable.WhereArrayIterator<object>.Select<Vector3>
	|
	|-RVA: 0x18E9038 Offset: 0x18E9038 VA: 0x18E9038
	|-Enumerable.WhereArrayIterator<float>.Select<double>
	|
	|-RVA: 0x18E90B0 Offset: 0x18E90B0 VA: 0x18E90B0
	|-Enumerable.WhereArrayIterator<float>.Select<int>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A47A0 Offset: 0x25A47A0 VA: 0x25A47A0
	|-Enumerable.WhereArrayIterator<CandleChartData.CandleValue>.Where
	|
	|-RVA: 0x25A49A4 Offset: 0x25A49A4 VA: 0x25A49A4
	|-Enumerable.WhereArrayIterator<bool>.Where
	|
	|-RVA: 0x25A4BA8 Offset: 0x25A4BA8 VA: 0x25A4BA8
	|-Enumerable.WhereArrayIterator<KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x25A4DA8 Offset: 0x25A4DA8 VA: 0x25A4DA8
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, short>>.Where
	|
	|-RVA: 0x25A4FA8 Offset: 0x25A4FA8 VA: 0x25A4FA8
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, int>>.Where
	|
	|-RVA: 0x25A51AC Offset: 0x25A51AC VA: 0x25A51AC
	|-Enumerable.WhereArrayIterator<KeyValuePair<int, object>>.Where
	|
	|-RVA: 0x25A53B0 Offset: 0x25A53B0 VA: 0x25A53B0
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x25A55B0 Offset: 0x25A55B0 VA: 0x25A55B0
	|-Enumerable.WhereArrayIterator<short>.Where
	|
	|-RVA: 0x25A57B0 Offset: 0x25A57B0 VA: 0x25A57B0
	|-Enumerable.WhereArrayIterator<int>.Where
	|
	|-RVA: 0x25A59B0 Offset: 0x25A59B0 VA: 0x25A59B0
	|-Enumerable.WhereArrayIterator<object>.Where
	|
	|-RVA: 0x25A5BB0 Offset: 0x25A5BB0 VA: 0x25A5BB0
	|-Enumerable.WhereArrayIterator<float>.Where
	|
	|-RVA: 0x25A5E0C Offset: 0x25A5E0C VA: 0x25A5E0C
	|-Enumerable.WhereArrayIterator<RaycastHit2D>.Where
	|
	|-RVA: 0x25A605C Offset: 0x25A605C VA: 0x25A605C
	|-Enumerable.WhereArrayIterator<paragraph>.Where
	*/
}

// Namespace: 
