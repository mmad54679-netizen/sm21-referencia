// namespace: (global)
// kind: class
// source: dump.cs lines 231763-232193

private class Enumerable.WhereEnumerableIterator<TSource> : Enumerable.Iterator<TSource> // TypeDefIndex: 3091
{
	// Fields
	private IEnumerable<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private IEnumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A60E8 Offset: 0x25A60E8 VA: 0x25A60E8
	|-Enumerable.WhereEnumerableIterator<ButtonInfo>..ctor
	|
	|-RVA: 0x25A656C Offset: 0x25A656C VA: 0x25A656C
	|-Enumerable.WhereEnumerableIterator<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x25A6A40 Offset: 0x25A6A40 VA: 0x25A6A40
	|-Enumerable.WhereEnumerableIterator<bool>..ctor
	|
	|-RVA: 0x25A6EC0 Offset: 0x25A6EC0 VA: 0x25A6EC0
	|-Enumerable.WhereEnumerableIterator<byte>..ctor
	|
	|-RVA: 0x25A7340 Offset: 0x25A7340 VA: 0x25A7340
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x25A77C4 Offset: 0x25A77C4 VA: 0x25A77C4
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x25A7C44 Offset: 0x25A7C44 VA: 0x25A7C44
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x25A80C4 Offset: 0x25A80C4 VA: 0x25A80C4
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x25A8548 Offset: 0x25A8548 VA: 0x25A8548
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x25A89CC Offset: 0x25A89CC VA: 0x25A89CC
	|-Enumerable.WhereEnumerableIterator<double>..ctor
	|
	|-RVA: 0x25A8E4C Offset: 0x25A8E4C VA: 0x25A8E4C
	|-Enumerable.WhereEnumerableIterator<short>..ctor
	|
	|-RVA: 0x25A92CC Offset: 0x25A92CC VA: 0x25A92CC
	|-Enumerable.WhereEnumerableIterator<int>..ctor
	|
	|-RVA: 0x25A974C Offset: 0x25A974C VA: 0x25A974C
	|-Enumerable.WhereEnumerableIterator<Int32Enum>..ctor
	|
	|-RVA: 0x25A9BCC Offset: 0x25A9BCC VA: 0x25A9BCC
	|-Enumerable.WhereEnumerableIterator<IntPtr>..ctor
	|
	|-RVA: 0x25AA04C Offset: 0x25AA04C VA: 0x25AA04C
	|-Enumerable.WhereEnumerableIterator<object>..ctor
	|
	|-RVA: 0x25AA4CC Offset: 0x25AA4CC VA: 0x25AA4CC
	|-Enumerable.WhereEnumerableIterator<float>..ctor
	|
	|-RVA: 0x25AA94C Offset: 0x25AA94C VA: 0x25AA94C
	|-Enumerable.WhereEnumerableIterator<Color>..ctor
	|
	|-RVA: 0x25AADE4 Offset: 0x25AADE4 VA: 0x25AADE4
	|-Enumerable.WhereEnumerableIterator<RaycastHit2D>..ctor
	|
	|-RVA: 0x25AB2C4 Offset: 0x25AB2C4 VA: 0x25AB2C4
	|-Enumerable.WhereEnumerableIterator<Vector3>..ctor
	|
	|-RVA: 0x25AB758 Offset: 0x25AB758 VA: 0x25AB758
	|-Enumerable.WhereEnumerableIterator<Vector4>..ctor
	|
	|-RVA: 0x25ABBF0 Offset: 0x25ABBF0 VA: 0x25ABBF0
	|-Enumerable.WhereEnumerableIterator<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TSource> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A6134 Offset: 0x25A6134 VA: 0x25A6134
	|-Enumerable.WhereEnumerableIterator<ButtonInfo>.Clone
	|
	|-RVA: 0x25A65B8 Offset: 0x25A65B8 VA: 0x25A65B8
	|-Enumerable.WhereEnumerableIterator<CandleChartData.CandleValue>.Clone
	|
	|-RVA: 0x25A6A8C Offset: 0x25A6A8C VA: 0x25A6A8C
	|-Enumerable.WhereEnumerableIterator<bool>.Clone
	|
	|-RVA: 0x25A6F0C Offset: 0x25A6F0C VA: 0x25A6F0C
	|-Enumerable.WhereEnumerableIterator<byte>.Clone
	|
	|-RVA: 0x25A738C Offset: 0x25A738C VA: 0x25A738C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x25A7810 Offset: 0x25A7810 VA: 0x25A7810
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, short>>.Clone
	|
	|-RVA: 0x25A7C90 Offset: 0x25A7C90 VA: 0x25A7C90
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, int>>.Clone
	|
	|-RVA: 0x25A8110 Offset: 0x25A8110 VA: 0x25A8110
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, object>>.Clone
	|
	|-RVA: 0x25A8594 Offset: 0x25A8594 VA: 0x25A8594
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x25A8A18 Offset: 0x25A8A18 VA: 0x25A8A18
	|-Enumerable.WhereEnumerableIterator<double>.Clone
	|
	|-RVA: 0x25A8E98 Offset: 0x25A8E98 VA: 0x25A8E98
	|-Enumerable.WhereEnumerableIterator<short>.Clone
	|
	|-RVA: 0x25A9318 Offset: 0x25A9318 VA: 0x25A9318
	|-Enumerable.WhereEnumerableIterator<int>.Clone
	|
	|-RVA: 0x25A9798 Offset: 0x25A9798 VA: 0x25A9798
	|-Enumerable.WhereEnumerableIterator<Int32Enum>.Clone
	|
	|-RVA: 0x25A9C18 Offset: 0x25A9C18 VA: 0x25A9C18
	|-Enumerable.WhereEnumerableIterator<IntPtr>.Clone
	|
	|-RVA: 0x25AA098 Offset: 0x25AA098 VA: 0x25AA098
	|-Enumerable.WhereEnumerableIterator<object>.Clone
	|
	|-RVA: 0x25AA518 Offset: 0x25AA518 VA: 0x25AA518
	|-Enumerable.WhereEnumerableIterator<float>.Clone
	|
	|-RVA: 0x25AA998 Offset: 0x25AA998 VA: 0x25AA998
	|-Enumerable.WhereEnumerableIterator<Color>.Clone
	|
	|-RVA: 0x25AAE30 Offset: 0x25AAE30 VA: 0x25AAE30
	|-Enumerable.WhereEnumerableIterator<RaycastHit2D>.Clone
	|
	|-RVA: 0x25AB310 Offset: 0x25AB310 VA: 0x25AB310
	|-Enumerable.WhereEnumerableIterator<Vector3>.Clone
	|
	|-RVA: 0x25AB7A4 Offset: 0x25AB7A4 VA: 0x25AB7A4
	|-Enumerable.WhereEnumerableIterator<Vector4>.Clone
	|
	|-RVA: 0x25ABC3C Offset: 0x25ABC3C VA: 0x25ABC3C
	|-Enumerable.WhereEnumerableIterator<paragraph>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public override void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A61A4 Offset: 0x25A61A4 VA: 0x25A61A4
	|-Enumerable.WhereEnumerableIterator<ButtonInfo>.Dispose
	|
	|-RVA: 0x25A6628 Offset: 0x25A6628 VA: 0x25A6628
	|-Enumerable.WhereEnumerableIterator<CandleChartData.CandleValue>.Dispose
	|
	|-RVA: 0x25A6AFC Offset: 0x25A6AFC VA: 0x25A6AFC
	|-Enumerable.WhereEnumerableIterator<bool>.Dispose
	|
	|-RVA: 0x25A6F7C Offset: 0x25A6F7C VA: 0x25A6F7C
	|-Enumerable.WhereEnumerableIterator<byte>.Dispose
	|
	|-RVA: 0x25A73FC Offset: 0x25A73FC VA: 0x25A73FC
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x25A7880 Offset: 0x25A7880 VA: 0x25A7880
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, short>>.Dispose
	|
	|-RVA: 0x25A7D00 Offset: 0x25A7D00 VA: 0x25A7D00
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, int>>.Dispose
	|
	|-RVA: 0x25A8180 Offset: 0x25A8180 VA: 0x25A8180
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, object>>.Dispose
	|
	|-RVA: 0x25A8604 Offset: 0x25A8604 VA: 0x25A8604
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x25A8A88 Offset: 0x25A8A88 VA: 0x25A8A88
	|-Enumerable.WhereEnumerableIterator<double>.Dispose
	|
	|-RVA: 0x25A8F08 Offset: 0x25A8F08 VA: 0x25A8F08
	|-Enumerable.WhereEnumerableIterator<short>.Dispose
	|
	|-RVA: 0x25A9388 Offset: 0x25A9388 VA: 0x25A9388
	|-Enumerable.WhereEnumerableIterator<int>.Dispose
	|
	|-RVA: 0x25A9808 Offset: 0x25A9808 VA: 0x25A9808
	|-Enumerable.WhereEnumerableIterator<Int32Enum>.Dispose
	|
	|-RVA: 0x25A9C88 Offset: 0x25A9C88 VA: 0x25A9C88
	|-Enumerable.WhereEnumerableIterator<IntPtr>.Dispose
	|
	|-RVA: 0x25AA108 Offset: 0x25AA108 VA: 0x25AA108
	|-Enumerable.WhereEnumerableIterator<object>.Dispose
	|
	|-RVA: 0x25AA588 Offset: 0x25AA588 VA: 0x25AA588
	|-Enumerable.WhereEnumerableIterator<float>.Dispose
	|
	|-RVA: 0x25AAA08 Offset: 0x25AAA08 VA: 0x25AAA08
	|-Enumerable.WhereEnumerableIterator<Color>.Dispose
	|
	|-RVA: 0x25AAEA0 Offset: 0x25AAEA0 VA: 0x25AAEA0
	|-Enumerable.WhereEnumerableIterator<RaycastHit2D>.Dispose
	|
	|-RVA: 0x25AB380 Offset: 0x25AB380 VA: 0x25AB380
	|-Enumerable.WhereEnumerableIterator<Vector3>.Dispose
	|
	|-RVA: 0x25AB814 Offset: 0x25AB814 VA: 0x25AB814
	|-Enumerable.WhereEnumerableIterator<Vector4>.Dispose
	|
	|-RVA: 0x25ABCAC Offset: 0x25ABCAC VA: 0x25ABCAC
	|-Enumerable.WhereEnumerableIterator<paragraph>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A6288 Offset: 0x25A6288 VA: 0x25A6288
	|-Enumerable.WhereEnumerableIterator<ButtonInfo>.MoveNext
	|
	|-RVA: 0x25A670C Offset: 0x25A670C VA: 0x25A670C
	|-Enumerable.WhereEnumerableIterator<CandleChartData.CandleValue>.MoveNext
	|
	|-RVA: 0x25A6BE0 Offset: 0x25A6BE0 VA: 0x25A6BE0
	|-Enumerable.WhereEnumerableIterator<bool>.MoveNext
	|
	|-RVA: 0x25A7060 Offset: 0x25A7060 VA: 0x25A7060
	|-Enumerable.WhereEnumerableIterator<byte>.MoveNext
	|
	|-RVA: 0x25A74E0 Offset: 0x25A74E0 VA: 0x25A74E0
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x25A7964 Offset: 0x25A7964 VA: 0x25A7964
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, short>>.MoveNext
	|
	|-RVA: 0x25A7DE4 Offset: 0x25A7DE4 VA: 0x25A7DE4
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0x25A8264 Offset: 0x25A8264 VA: 0x25A8264
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x25A86E8 Offset: 0x25A86E8 VA: 0x25A86E8
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x25A8B6C Offset: 0x25A8B6C VA: 0x25A8B6C
	|-Enumerable.WhereEnumerableIterator<double>.MoveNext
	|
	|-RVA: 0x25A8FEC Offset: 0x25A8FEC VA: 0x25A8FEC
	|-Enumerable.WhereEnumerableIterator<short>.MoveNext
	|
	|-RVA: 0x25A946C Offset: 0x25A946C VA: 0x25A946C
	|-Enumerable.WhereEnumerableIterator<int>.MoveNext
	|
	|-RVA: 0x25A98EC Offset: 0x25A98EC VA: 0x25A98EC
	|-Enumerable.WhereEnumerableIterator<Int32Enum>.MoveNext
	|
	|-RVA: 0x25A9D6C Offset: 0x25A9D6C VA: 0x25A9D6C
	|-Enumerable.WhereEnumerableIterator<IntPtr>.MoveNext
	|
	|-RVA: 0x25AA1EC Offset: 0x25AA1EC VA: 0x25AA1EC
	|-Enumerable.WhereEnumerableIterator<object>.MoveNext
	|
	|-RVA: 0x25AA66C Offset: 0x25AA66C VA: 0x25AA66C
	|-Enumerable.WhereEnumerableIterator<float>.MoveNext
	|
	|-RVA: 0x25AAAEC Offset: 0x25AAAEC VA: 0x25AAAEC
	|-Enumerable.WhereEnumerableIterator<Color>.MoveNext
	|
	|-RVA: 0x25AAF84 Offset: 0x25AAF84 VA: 0x25AAF84
	|-Enumerable.WhereEnumerableIterator<RaycastHit2D>.MoveNext
	|
	|-RVA: 0x25AB464 Offset: 0x25AB464 VA: 0x25AB464
	|-Enumerable.WhereEnumerableIterator<Vector3>.MoveNext
	|
	|-RVA: 0x25AB8F8 Offset: 0x25AB8F8 VA: 0x25AB8F8
	|-Enumerable.WhereEnumerableIterator<Vector4>.MoveNext
	|
	|-RVA: 0x25ABD90 Offset: 0x25ABD90 VA: 0x25ABD90
	|-Enumerable.WhereEnumerableIterator<paragraph>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18E9128 Offset: 0x18E9128 VA: 0x18E9128
	|-Enumerable.WhereEnumerableIterator<ButtonInfo>.Select<ButtonInfo>
	|
	|-RVA: 0x18E91A0 Offset: 0x18E91A0 VA: 0x18E91A0
	|-Enumerable.WhereEnumerableIterator<bool>.Select<object>
	|
	|-RVA: 0x18E9218 Offset: 0x18E9218 VA: 0x18E9218
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, int>>.Select<int>
	|
	|-RVA: 0x18E9290 Offset: 0x18E9290 VA: 0x18E9290
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, object>>.Select<int>
	|
	|-RVA: 0x18E9308 Offset: 0x18E9308 VA: 0x18E9308
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E9380 Offset: 0x18E9380 VA: 0x18E9380
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E93F8 Offset: 0x18E93F8 VA: 0x18E93F8
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E9470 Offset: 0x18E9470 VA: 0x18E9470
	|-Enumerable.WhereEnumerableIterator<double>.Select<double>
	|
	|-RVA: 0x18E94E8 Offset: 0x18E94E8 VA: 0x18E94E8
	|-Enumerable.WhereEnumerableIterator<double>.Select<float>
	|
	|-RVA: 0x18E9560 Offset: 0x18E9560 VA: 0x18E9560
	|-Enumerable.WhereEnumerableIterator<int>.Select<int>
	|
	|-RVA: 0x18E95D8 Offset: 0x18E95D8 VA: 0x18E95D8
	|-Enumerable.WhereEnumerableIterator<int>.Select<object>
	|
	|-RVA: 0x18E9650 Offset: 0x18E9650 VA: 0x18E9650
	|-Enumerable.WhereEnumerableIterator<int>.Select<float>
	|
	|-RVA: 0x18E96C8 Offset: 0x18E96C8 VA: 0x18E96C8
	|-Enumerable.WhereEnumerableIterator<IntPtr>.Select<object>
	|
	|-RVA: 0x18E9740 Offset: 0x18E9740 VA: 0x18E9740
	|-Enumerable.WhereEnumerableIterator<object>.Select<byte>
	|
	|-RVA: 0x18E97B8 Offset: 0x18E97B8 VA: 0x18E97B8
	|-Enumerable.WhereEnumerableIterator<object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E9830 Offset: 0x18E9830 VA: 0x18E9830
	|-Enumerable.WhereEnumerableIterator<object>.Select<short>
	|
	|-RVA: 0x18E98A8 Offset: 0x18E98A8 VA: 0x18E98A8
	|-Enumerable.WhereEnumerableIterator<object>.Select<int>
	|
	|-RVA: 0x18E9920 Offset: 0x18E9920 VA: 0x18E9920
	|-Enumerable.WhereEnumerableIterator<object>.Select<Int32Enum>
	|
	|-RVA: 0x18E9998 Offset: 0x18E9998 VA: 0x18E9998
	|-Enumerable.WhereEnumerableIterator<object>.Select<IntPtr>
	|
	|-RVA: 0x18E9A10 Offset: 0x18E9A10 VA: 0x18E9A10
	|-Enumerable.WhereEnumerableIterator<object>.Select<object>
	|
	|-RVA: 0x18E9A88 Offset: 0x18E9A88 VA: 0x18E9A88
	|-Enumerable.WhereEnumerableIterator<object>.Select<float>
	|
	|-RVA: 0x18E9B00 Offset: 0x18E9B00 VA: 0x18E9B00
	|-Enumerable.WhereEnumerableIterator<object>.Select<Vector3>
	|
	|-RVA: 0x18E9B78 Offset: 0x18E9B78 VA: 0x18E9B78
	|-Enumerable.WhereEnumerableIterator<float>.Select<double>
	|
	|-RVA: 0x18E9BF0 Offset: 0x18E9BF0 VA: 0x18E9BF0
	|-Enumerable.WhereEnumerableIterator<float>.Select<int>
	|
	|-RVA: 0x18E9C68 Offset: 0x18E9C68 VA: 0x18E9C68
	|-Enumerable.WhereEnumerableIterator<Vector3>.Select<Vector4>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A64E0 Offset: 0x25A64E0 VA: 0x25A64E0
	|-Enumerable.WhereEnumerableIterator<ButtonInfo>.Where
	|
	|-RVA: 0x25A69B4 Offset: 0x25A69B4 VA: 0x25A69B4
	|-Enumerable.WhereEnumerableIterator<CandleChartData.CandleValue>.Where
	|
	|-RVA: 0x25A6E34 Offset: 0x25A6E34 VA: 0x25A6E34
	|-Enumerable.WhereEnumerableIterator<bool>.Where
	|
	|-RVA: 0x25A72B4 Offset: 0x25A72B4 VA: 0x25A72B4
	|-Enumerable.WhereEnumerableIterator<byte>.Where
	|
	|-RVA: 0x25A7738 Offset: 0x25A7738 VA: 0x25A7738
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x25A7BB8 Offset: 0x25A7BB8 VA: 0x25A7BB8
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, short>>.Where
	|
	|-RVA: 0x25A8038 Offset: 0x25A8038 VA: 0x25A8038
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, int>>.Where
	|
	|-RVA: 0x25A84BC Offset: 0x25A84BC VA: 0x25A84BC
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<int, object>>.Where
	|
	|-RVA: 0x25A8940 Offset: 0x25A8940 VA: 0x25A8940
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x25A8DC0 Offset: 0x25A8DC0 VA: 0x25A8DC0
	|-Enumerable.WhereEnumerableIterator<double>.Where
	|
	|-RVA: 0x25A9240 Offset: 0x25A9240 VA: 0x25A9240
	|-Enumerable.WhereEnumerableIterator<short>.Where
	|
	|-RVA: 0x25A96C0 Offset: 0x25A96C0 VA: 0x25A96C0
	|-Enumerable.WhereEnumerableIterator<int>.Where
	|
	|-RVA: 0x25A9B40 Offset: 0x25A9B40 VA: 0x25A9B40
	|-Enumerable.WhereEnumerableIterator<Int32Enum>.Where
	|
	|-RVA: 0x25A9FC0 Offset: 0x25A9FC0 VA: 0x25A9FC0
	|-Enumerable.WhereEnumerableIterator<IntPtr>.Where
	|
	|-RVA: 0x25AA440 Offset: 0x25AA440 VA: 0x25AA440
	|-Enumerable.WhereEnumerableIterator<object>.Where
	|
	|-RVA: 0x25AA8C0 Offset: 0x25AA8C0 VA: 0x25AA8C0
	|-Enumerable.WhereEnumerableIterator<float>.Where
	|
	|-RVA: 0x25AAD58 Offset: 0x25AAD58 VA: 0x25AAD58
	|-Enumerable.WhereEnumerableIterator<Color>.Where
	|
	|-RVA: 0x25AB238 Offset: 0x25AB238 VA: 0x25AB238
	|-Enumerable.WhereEnumerableIterator<RaycastHit2D>.Where
	|
	|-RVA: 0x25AB6CC Offset: 0x25AB6CC VA: 0x25AB6CC
	|-Enumerable.WhereEnumerableIterator<Vector3>.Where
	|
	|-RVA: 0x25ABB64 Offset: 0x25ABB64 VA: 0x25ABB64
	|-Enumerable.WhereEnumerableIterator<Vector4>.Where
	|
	|-RVA: 0x25AC030 Offset: 0x25AC030 VA: 0x25AC030
	|-Enumerable.WhereEnumerableIterator<paragraph>.Where
	*/
}

// Namespace: 
