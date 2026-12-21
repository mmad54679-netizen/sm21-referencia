// namespace: (global)
// kind: class
// source: dump.cs lines 231114-231762

private abstract class Enumerable.Iterator<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 3090
{
	// Fields
	private int threadId; // 0x0
	internal int state; // 0x0
	internal TSource current; // 0x0

	// Properties
	public TSource Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A174C Offset: 0x25A174C VA: 0x25A174C
	|-Enumerable.Iterator<ButtonInfo>..ctor
	|
	|-RVA: 0x25A1908 Offset: 0x25A1908 VA: 0x25A1908
	|-Enumerable.Iterator<CandleChartData.CandleValue>..ctor
	|
	|-RVA: 0x25A1AEC Offset: 0x25A1AEC VA: 0x25A1AEC
	|-Enumerable.Iterator<DoubleVector3>..ctor
	|
	|-RVA: 0x25A1CB0 Offset: 0x25A1CB0 VA: 0x25A1CB0
	|-Enumerable.Iterator<bool>..ctor
	|
	|-RVA: 0x25A1E64 Offset: 0x25A1E64 VA: 0x25A1E64
	|-Enumerable.Iterator<byte>..ctor
	|
	|-RVA: 0x25A2014 Offset: 0x25A2014 VA: 0x25A2014
	|-Enumerable.Iterator<DictionaryEntry>..ctor
	|
	|-RVA: 0x25A21D0 Offset: 0x25A21D0 VA: 0x25A21D0
	|-Enumerable.Iterator<KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x25A238C Offset: 0x25A238C VA: 0x25A238C
	|-Enumerable.Iterator<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x25A253C Offset: 0x25A253C VA: 0x25A253C
	|-Enumerable.Iterator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x25A26EC Offset: 0x25A26EC VA: 0x25A26EC
	|-Enumerable.Iterator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x25A289C Offset: 0x25A289C VA: 0x25A289C
	|-Enumerable.Iterator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x25A2A58 Offset: 0x25A2A58 VA: 0x25A2A58
	|-Enumerable.Iterator<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x25A2C08 Offset: 0x25A2C08 VA: 0x25A2C08
	|-Enumerable.Iterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x25A2DC4 Offset: 0x25A2DC4 VA: 0x25A2DC4
	|-Enumerable.Iterator<double>..ctor
	|
	|-RVA: 0x25A2F74 Offset: 0x25A2F74 VA: 0x25A2F74
	|-Enumerable.Iterator<short>..ctor
	|
	|-RVA: 0x25A3124 Offset: 0x25A3124 VA: 0x25A3124
	|-Enumerable.Iterator<int>..ctor
	|
	|-RVA: 0x25A32D0 Offset: 0x25A32D0 VA: 0x25A32D0
	|-Enumerable.Iterator<Int32Enum>..ctor
	|
	|-RVA: 0x25A347C Offset: 0x25A347C VA: 0x25A347C
	|-Enumerable.Iterator<IntPtr>..ctor
	|
	|-RVA: 0x25A362C Offset: 0x25A362C VA: 0x25A362C
	|-Enumerable.Iterator<object>..ctor
	|
	|-RVA: 0x25A379C Offset: 0x25A379C VA: 0x25A379C
	|-Enumerable.Iterator<float>..ctor
	|
	|-RVA: 0x25A3948 Offset: 0x25A3948 VA: 0x25A3948
	|-Enumerable.Iterator<Color>..ctor
	|
	|-RVA: 0x25A3B08 Offset: 0x25A3B08 VA: 0x25A3B08
	|-Enumerable.Iterator<ContourVertex>..ctor
	|
	|-RVA: 0x25A3CE0 Offset: 0x25A3CE0 VA: 0x25A3CE0
	|-Enumerable.Iterator<RaycastHit2D>..ctor
	|
	|-RVA: 0x25A3EC8 Offset: 0x25A3EC8 VA: 0x25A3EC8
	|-Enumerable.Iterator<Vector2>..ctor
	|
	|-RVA: 0x25A4078 Offset: 0x25A4078 VA: 0x25A4078
	|-Enumerable.Iterator<Vector3>..ctor
	|
	|-RVA: 0x25A423C Offset: 0x25A423C VA: 0x25A423C
	|-Enumerable.Iterator<Vector4>..ctor
	|
	|-RVA: 0x25A43FC Offset: 0x25A43FC VA: 0x25A43FC
	|-Enumerable.Iterator<paragraph>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public TSource get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A1790 Offset: 0x25A1790 VA: 0x25A1790
	|-Enumerable.Iterator<ButtonInfo>.get_Current
	|
	|-RVA: 0x25A194C Offset: 0x25A194C VA: 0x25A194C
	|-Enumerable.Iterator<CandleChartData.CandleValue>.get_Current
	|
	|-RVA: 0x25A1B30 Offset: 0x25A1B30 VA: 0x25A1B30
	|-Enumerable.Iterator<DoubleVector3>.get_Current
	|
	|-RVA: 0x25A1CF4 Offset: 0x25A1CF4 VA: 0x25A1CF4
	|-Enumerable.Iterator<bool>.get_Current
	|
	|-RVA: 0x25A1EA8 Offset: 0x25A1EA8 VA: 0x25A1EA8
	|-Enumerable.Iterator<byte>.get_Current
	|
	|-RVA: 0x25A2058 Offset: 0x25A2058 VA: 0x25A2058
	|-Enumerable.Iterator<DictionaryEntry>.get_Current
	|
	|-RVA: 0x25A2214 Offset: 0x25A2214 VA: 0x25A2214
	|-Enumerable.Iterator<KeyValuePair<short, object>>.get_Current
	|
	|-RVA: 0x25A23D0 Offset: 0x25A23D0 VA: 0x25A23D0
	|-Enumerable.Iterator<KeyValuePair<int, byte>>.get_Current
	|
	|-RVA: 0x25A2580 Offset: 0x25A2580 VA: 0x25A2580
	|-Enumerable.Iterator<KeyValuePair<int, short>>.get_Current
	|
	|-RVA: 0x25A2730 Offset: 0x25A2730 VA: 0x25A2730
	|-Enumerable.Iterator<KeyValuePair<int, int>>.get_Current
	|
	|-RVA: 0x25A28E0 Offset: 0x25A28E0 VA: 0x25A28E0
	|-Enumerable.Iterator<KeyValuePair<int, object>>.get_Current
	|
	|-RVA: 0x25A2A9C Offset: 0x25A2A9C VA: 0x25A2A9C
	|-Enumerable.Iterator<KeyValuePair<int, float>>.get_Current
	|
	|-RVA: 0x25A2C4C Offset: 0x25A2C4C VA: 0x25A2C4C
	|-Enumerable.Iterator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0x25A2E08 Offset: 0x25A2E08 VA: 0x25A2E08
	|-Enumerable.Iterator<double>.get_Current
	|
	|-RVA: 0x25A2FB8 Offset: 0x25A2FB8 VA: 0x25A2FB8
	|-Enumerable.Iterator<short>.get_Current
	|
	|-RVA: 0x25A3168 Offset: 0x25A3168 VA: 0x25A3168
	|-Enumerable.Iterator<int>.get_Current
	|
	|-RVA: 0x25A3314 Offset: 0x25A3314 VA: 0x25A3314
	|-Enumerable.Iterator<Int32Enum>.get_Current
	|
	|-RVA: 0x25A34C0 Offset: 0x25A34C0 VA: 0x25A34C0
	|-Enumerable.Iterator<IntPtr>.get_Current
	|
	|-RVA: 0x25A3670 Offset: 0x25A3670 VA: 0x25A3670
	|-Enumerable.Iterator<object>.get_Current
	|
	|-RVA: 0x25A37E0 Offset: 0x25A37E0 VA: 0x25A37E0
	|-Enumerable.Iterator<float>.get_Current
	|
	|-RVA: 0x25A398C Offset: 0x25A398C VA: 0x25A398C
	|-Enumerable.Iterator<Color>.get_Current
	|
	|-RVA: 0x25A3B4C Offset: 0x25A3B4C VA: 0x25A3B4C
	|-Enumerable.Iterator<ContourVertex>.get_Current
	|
	|-RVA: 0x25A3D24 Offset: 0x25A3D24 VA: 0x25A3D24
	|-Enumerable.Iterator<RaycastHit2D>.get_Current
	|
	|-RVA: 0x25A3F0C Offset: 0x25A3F0C VA: 0x25A3F0C
	|-Enumerable.Iterator<Vector2>.get_Current
	|
	|-RVA: 0x25A40BC Offset: 0x25A40BC VA: 0x25A40BC
	|-Enumerable.Iterator<Vector3>.get_Current
	|
	|-RVA: 0x25A4280 Offset: 0x25A4280 VA: 0x25A4280
	|-Enumerable.Iterator<Vector4>.get_Current
	|
	|-RVA: 0x25A4440 Offset: 0x25A4440 VA: 0x25A4440
	|-Enumerable.Iterator<paragraph>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public abstract Enumerable.Iterator<TSource> Clone();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-Enumerable.Iterator<object>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A179C Offset: 0x25A179C VA: 0x25A179C
	|-Enumerable.Iterator<ButtonInfo>.Dispose
	|
	|-RVA: 0x25A1964 Offset: 0x25A1964 VA: 0x25A1964
	|-Enumerable.Iterator<CandleChartData.CandleValue>.Dispose
	|
	|-RVA: 0x25A1B3C Offset: 0x25A1B3C VA: 0x25A1B3C
	|-Enumerable.Iterator<DoubleVector3>.Dispose
	|
	|-RVA: 0x25A1CFC Offset: 0x25A1CFC VA: 0x25A1CFC
	|-Enumerable.Iterator<bool>.Dispose
	|
	|-RVA: 0x25A1EB0 Offset: 0x25A1EB0 VA: 0x25A1EB0
	|-Enumerable.Iterator<byte>.Dispose
	|
	|-RVA: 0x25A2064 Offset: 0x25A2064 VA: 0x25A2064
	|-Enumerable.Iterator<DictionaryEntry>.Dispose
	|
	|-RVA: 0x25A2220 Offset: 0x25A2220 VA: 0x25A2220
	|-Enumerable.Iterator<KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x25A23D8 Offset: 0x25A23D8 VA: 0x25A23D8
	|-Enumerable.Iterator<KeyValuePair<int, byte>>.Dispose
	|
	|-RVA: 0x25A2588 Offset: 0x25A2588 VA: 0x25A2588
	|-Enumerable.Iterator<KeyValuePair<int, short>>.Dispose
	|
	|-RVA: 0x25A2738 Offset: 0x25A2738 VA: 0x25A2738
	|-Enumerable.Iterator<KeyValuePair<int, int>>.Dispose
	|
	|-RVA: 0x25A28EC Offset: 0x25A28EC VA: 0x25A28EC
	|-Enumerable.Iterator<KeyValuePair<int, object>>.Dispose
	|
	|-RVA: 0x25A2AA4 Offset: 0x25A2AA4 VA: 0x25A2AA4
	|-Enumerable.Iterator<KeyValuePair<int, float>>.Dispose
	|
	|-RVA: 0x25A2C58 Offset: 0x25A2C58 VA: 0x25A2C58
	|-Enumerable.Iterator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x25A2E10 Offset: 0x25A2E10 VA: 0x25A2E10
	|-Enumerable.Iterator<double>.Dispose
	|
	|-RVA: 0x25A2FC0 Offset: 0x25A2FC0 VA: 0x25A2FC0
	|-Enumerable.Iterator<short>.Dispose
	|
	|-RVA: 0x25A3170 Offset: 0x25A3170 VA: 0x25A3170
	|-Enumerable.Iterator<int>.Dispose
	|
	|-RVA: 0x25A331C Offset: 0x25A331C VA: 0x25A331C
	|-Enumerable.Iterator<Int32Enum>.Dispose
	|
	|-RVA: 0x25A34C8 Offset: 0x25A34C8 VA: 0x25A34C8
	|-Enumerable.Iterator<IntPtr>.Dispose
	|
	|-RVA: 0x25A3678 Offset: 0x25A3678 VA: 0x25A3678
	|-Enumerable.Iterator<object>.Dispose
	|
	|-RVA: 0x25A37E8 Offset: 0x25A37E8 VA: 0x25A37E8
	|-Enumerable.Iterator<float>.Dispose
	|
	|-RVA: 0x25A3998 Offset: 0x25A3998 VA: 0x25A3998
	|-Enumerable.Iterator<Color>.Dispose
	|
	|-RVA: 0x25A3B60 Offset: 0x25A3B60 VA: 0x25A3B60
	|-Enumerable.Iterator<ContourVertex>.Dispose
	|
	|-RVA: 0x25A3D3C Offset: 0x25A3D3C VA: 0x25A3D3C
	|-Enumerable.Iterator<RaycastHit2D>.Dispose
	|
	|-RVA: 0x25A3F14 Offset: 0x25A3F14 VA: 0x25A3F14
	|-Enumerable.Iterator<Vector2>.Dispose
	|
	|-RVA: 0x25A40C8 Offset: 0x25A40C8 VA: 0x25A40C8
	|-Enumerable.Iterator<Vector3>.Dispose
	|
	|-RVA: 0x25A428C Offset: 0x25A428C VA: 0x25A428C
	|-Enumerable.Iterator<Vector4>.Dispose
	|
	|-RVA: 0x25A4454 Offset: 0x25A4454 VA: 0x25A4454
	|-Enumerable.Iterator<paragraph>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator<TSource> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A17AC Offset: 0x25A17AC VA: 0x25A17AC
	|-Enumerable.Iterator<ButtonInfo>.GetEnumerator
	|
	|-RVA: 0x25A1980 Offset: 0x25A1980 VA: 0x25A1980
	|-Enumerable.Iterator<CandleChartData.CandleValue>.GetEnumerator
	|
	|-RVA: 0x25A1B50 Offset: 0x25A1B50 VA: 0x25A1B50
	|-Enumerable.Iterator<DoubleVector3>.GetEnumerator
	|
	|-RVA: 0x25A1D0C Offset: 0x25A1D0C VA: 0x25A1D0C
	|-Enumerable.Iterator<bool>.GetEnumerator
	|
	|-RVA: 0x25A1EC0 Offset: 0x25A1EC0 VA: 0x25A1EC0
	|-Enumerable.Iterator<byte>.GetEnumerator
	|
	|-RVA: 0x25A2074 Offset: 0x25A2074 VA: 0x25A2074
	|-Enumerable.Iterator<DictionaryEntry>.GetEnumerator
	|
	|-RVA: 0x25A2230 Offset: 0x25A2230 VA: 0x25A2230
	|-Enumerable.Iterator<KeyValuePair<short, object>>.GetEnumerator
	|
	|-RVA: 0x25A23E8 Offset: 0x25A23E8 VA: 0x25A23E8
	|-Enumerable.Iterator<KeyValuePair<int, byte>>.GetEnumerator
	|
	|-RVA: 0x25A2598 Offset: 0x25A2598 VA: 0x25A2598
	|-Enumerable.Iterator<KeyValuePair<int, short>>.GetEnumerator
	|
	|-RVA: 0x25A2748 Offset: 0x25A2748 VA: 0x25A2748
	|-Enumerable.Iterator<KeyValuePair<int, int>>.GetEnumerator
	|
	|-RVA: 0x25A28FC Offset: 0x25A28FC VA: 0x25A28FC
	|-Enumerable.Iterator<KeyValuePair<int, object>>.GetEnumerator
	|
	|-RVA: 0x25A2AB4 Offset: 0x25A2AB4 VA: 0x25A2AB4
	|-Enumerable.Iterator<KeyValuePair<int, float>>.GetEnumerator
	|
	|-RVA: 0x25A2C68 Offset: 0x25A2C68 VA: 0x25A2C68
	|-Enumerable.Iterator<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x25A2E20 Offset: 0x25A2E20 VA: 0x25A2E20
	|-Enumerable.Iterator<double>.GetEnumerator
	|
	|-RVA: 0x25A2FD0 Offset: 0x25A2FD0 VA: 0x25A2FD0
	|-Enumerable.Iterator<short>.GetEnumerator
	|
	|-RVA: 0x25A317C Offset: 0x25A317C VA: 0x25A317C
	|-Enumerable.Iterator<int>.GetEnumerator
	|
	|-RVA: 0x25A3328 Offset: 0x25A3328 VA: 0x25A3328
	|-Enumerable.Iterator<Int32Enum>.GetEnumerator
	|
	|-RVA: 0x25A34D8 Offset: 0x25A34D8 VA: 0x25A34D8
	|-Enumerable.Iterator<IntPtr>.GetEnumerator
	|
	|-RVA: 0x25A3688 Offset: 0x25A3688 VA: 0x25A3688
	|-Enumerable.Iterator<object>.GetEnumerator
	|
	|-RVA: 0x25A37F4 Offset: 0x25A37F4 VA: 0x25A37F4
	|-Enumerable.Iterator<float>.GetEnumerator
	|
	|-RVA: 0x25A39A8 Offset: 0x25A39A8 VA: 0x25A39A8
	|-Enumerable.Iterator<Color>.GetEnumerator
	|
	|-RVA: 0x25A3B74 Offset: 0x25A3B74 VA: 0x25A3B74
	|-Enumerable.Iterator<ContourVertex>.GetEnumerator
	|
	|-RVA: 0x25A3D58 Offset: 0x25A3D58 VA: 0x25A3D58
	|-Enumerable.Iterator<RaycastHit2D>.GetEnumerator
	|
	|-RVA: 0x25A3F24 Offset: 0x25A3F24 VA: 0x25A3F24
	|-Enumerable.Iterator<Vector2>.GetEnumerator
	|
	|-RVA: 0x25A40DC Offset: 0x25A40DC VA: 0x25A40DC
	|-Enumerable.Iterator<Vector3>.GetEnumerator
	|
	|-RVA: 0x25A429C Offset: 0x25A429C VA: 0x25A429C
	|-Enumerable.Iterator<Vector4>.GetEnumerator
	|
	|-RVA: 0x25A4468 Offset: 0x25A4468 VA: 0x25A4468
	|-Enumerable.Iterator<paragraph>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public abstract bool MoveNext();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-Enumerable.Iterator<object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public abstract IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-Enumerable.Iterator<object>.Select<object>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public abstract IEnumerable<TSource> Where(Func<TSource, bool> predicate);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-Enumerable.Iterator<object>.Where
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A1818 Offset: 0x25A1818 VA: 0x25A1818
	|-Enumerable.Iterator<ButtonInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A19EC Offset: 0x25A19EC VA: 0x25A19EC
	|-Enumerable.Iterator<CandleChartData.CandleValue>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A1BBC Offset: 0x25A1BBC VA: 0x25A1BBC
	|-Enumerable.Iterator<DoubleVector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A1D78 Offset: 0x25A1D78 VA: 0x25A1D78
	|-Enumerable.Iterator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A1F2C Offset: 0x25A1F2C VA: 0x25A1F2C
	|-Enumerable.Iterator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A20E0 Offset: 0x25A20E0 VA: 0x25A20E0
	|-Enumerable.Iterator<DictionaryEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A229C Offset: 0x25A229C VA: 0x25A229C
	|-Enumerable.Iterator<KeyValuePair<short, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A2454 Offset: 0x25A2454 VA: 0x25A2454
	|-Enumerable.Iterator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A2604 Offset: 0x25A2604 VA: 0x25A2604
	|-Enumerable.Iterator<KeyValuePair<int, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A27B4 Offset: 0x25A27B4 VA: 0x25A27B4
	|-Enumerable.Iterator<KeyValuePair<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A2968 Offset: 0x25A2968 VA: 0x25A2968
	|-Enumerable.Iterator<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A2B20 Offset: 0x25A2B20 VA: 0x25A2B20
	|-Enumerable.Iterator<KeyValuePair<int, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A2CD4 Offset: 0x25A2CD4 VA: 0x25A2CD4
	|-Enumerable.Iterator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A2E8C Offset: 0x25A2E8C VA: 0x25A2E8C
	|-Enumerable.Iterator<double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A303C Offset: 0x25A303C VA: 0x25A303C
	|-Enumerable.Iterator<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A31E8 Offset: 0x25A31E8 VA: 0x25A31E8
	|-Enumerable.Iterator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A3394 Offset: 0x25A3394 VA: 0x25A3394
	|-Enumerable.Iterator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A3544 Offset: 0x25A3544 VA: 0x25A3544
	|-Enumerable.Iterator<IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A36F4 Offset: 0x25A36F4 VA: 0x25A36F4
	|-Enumerable.Iterator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A3860 Offset: 0x25A3860 VA: 0x25A3860
	|-Enumerable.Iterator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A3A14 Offset: 0x25A3A14 VA: 0x25A3A14
	|-Enumerable.Iterator<Color>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A3BE0 Offset: 0x25A3BE0 VA: 0x25A3BE0
	|-Enumerable.Iterator<ContourVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A3DC4 Offset: 0x25A3DC4 VA: 0x25A3DC4
	|-Enumerable.Iterator<RaycastHit2D>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A3F90 Offset: 0x25A3F90 VA: 0x25A3F90
	|-Enumerable.Iterator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A4148 Offset: 0x25A4148 VA: 0x25A4148
	|-Enumerable.Iterator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A4308 Offset: 0x25A4308 VA: 0x25A4308
	|-Enumerable.Iterator<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x25A44D4 Offset: 0x25A44D4 VA: 0x25A44D4
	|-Enumerable.Iterator<paragraph>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A1884 Offset: 0x25A1884 VA: 0x25A1884
	|-Enumerable.Iterator<ButtonInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A1A68 Offset: 0x25A1A68 VA: 0x25A1A68
	|-Enumerable.Iterator<CandleChartData.CandleValue>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A1C2C Offset: 0x25A1C2C VA: 0x25A1C2C
	|-Enumerable.Iterator<DoubleVector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A1DE0 Offset: 0x25A1DE0 VA: 0x25A1DE0
	|-Enumerable.Iterator<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A1F90 Offset: 0x25A1F90 VA: 0x25A1F90
	|-Enumerable.Iterator<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A214C Offset: 0x25A214C VA: 0x25A214C
	|-Enumerable.Iterator<DictionaryEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A2308 Offset: 0x25A2308 VA: 0x25A2308
	|-Enumerable.Iterator<KeyValuePair<short, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A24B8 Offset: 0x25A24B8 VA: 0x25A24B8
	|-Enumerable.Iterator<KeyValuePair<int, byte>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A2668 Offset: 0x25A2668 VA: 0x25A2668
	|-Enumerable.Iterator<KeyValuePair<int, short>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A2818 Offset: 0x25A2818 VA: 0x25A2818
	|-Enumerable.Iterator<KeyValuePair<int, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A29D4 Offset: 0x25A29D4 VA: 0x25A29D4
	|-Enumerable.Iterator<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A2B84 Offset: 0x25A2B84 VA: 0x25A2B84
	|-Enumerable.Iterator<KeyValuePair<int, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A2D40 Offset: 0x25A2D40 VA: 0x25A2D40
	|-Enumerable.Iterator<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A2EF0 Offset: 0x25A2EF0 VA: 0x25A2EF0
	|-Enumerable.Iterator<double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A30A0 Offset: 0x25A30A0 VA: 0x25A30A0
	|-Enumerable.Iterator<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A324C Offset: 0x25A324C VA: 0x25A324C
	|-Enumerable.Iterator<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A33F8 Offset: 0x25A33F8 VA: 0x25A33F8
	|-Enumerable.Iterator<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A35A8 Offset: 0x25A35A8 VA: 0x25A35A8
	|-Enumerable.Iterator<IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A3718 Offset: 0x25A3718 VA: 0x25A3718
	|-Enumerable.Iterator<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A38C4 Offset: 0x25A38C4 VA: 0x25A38C4
	|-Enumerable.Iterator<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A3A84 Offset: 0x25A3A84 VA: 0x25A3A84
	|-Enumerable.Iterator<Color>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A3C5C Offset: 0x25A3C5C VA: 0x25A3C5C
	|-Enumerable.Iterator<ContourVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A3E44 Offset: 0x25A3E44 VA: 0x25A3E44
	|-Enumerable.Iterator<RaycastHit2D>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A3FF4 Offset: 0x25A3FF4 VA: 0x25A3FF4
	|-Enumerable.Iterator<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A41B8 Offset: 0x25A41B8 VA: 0x25A41B8
	|-Enumerable.Iterator<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A4378 Offset: 0x25A4378 VA: 0x25A4378
	|-Enumerable.Iterator<Vector4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x25A4550 Offset: 0x25A4550 VA: 0x25A4550
	|-Enumerable.Iterator<paragraph>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25A18A8 Offset: 0x25A18A8 VA: 0x25A18A8
	|-Enumerable.Iterator<ButtonInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A1A8C Offset: 0x25A1A8C VA: 0x25A1A8C
	|-Enumerable.Iterator<CandleChartData.CandleValue>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A1C50 Offset: 0x25A1C50 VA: 0x25A1C50
	|-Enumerable.Iterator<DoubleVector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A1E04 Offset: 0x25A1E04 VA: 0x25A1E04
	|-Enumerable.Iterator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A1FB4 Offset: 0x25A1FB4 VA: 0x25A1FB4
	|-Enumerable.Iterator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A2170 Offset: 0x25A2170 VA: 0x25A2170
	|-Enumerable.Iterator<DictionaryEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A232C Offset: 0x25A232C VA: 0x25A232C
	|-Enumerable.Iterator<KeyValuePair<short, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A24DC Offset: 0x25A24DC VA: 0x25A24DC
	|-Enumerable.Iterator<KeyValuePair<int, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A268C Offset: 0x25A268C VA: 0x25A268C
	|-Enumerable.Iterator<KeyValuePair<int, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A283C Offset: 0x25A283C VA: 0x25A283C
	|-Enumerable.Iterator<KeyValuePair<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A29F8 Offset: 0x25A29F8 VA: 0x25A29F8
	|-Enumerable.Iterator<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A2BA8 Offset: 0x25A2BA8 VA: 0x25A2BA8
	|-Enumerable.Iterator<KeyValuePair<int, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A2D64 Offset: 0x25A2D64 VA: 0x25A2D64
	|-Enumerable.Iterator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A2F14 Offset: 0x25A2F14 VA: 0x25A2F14
	|-Enumerable.Iterator<double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A30C4 Offset: 0x25A30C4 VA: 0x25A30C4
	|-Enumerable.Iterator<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A3270 Offset: 0x25A3270 VA: 0x25A3270
	|-Enumerable.Iterator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A341C Offset: 0x25A341C VA: 0x25A341C
	|-Enumerable.Iterator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A35CC Offset: 0x25A35CC VA: 0x25A35CC
	|-Enumerable.Iterator<IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A373C Offset: 0x25A373C VA: 0x25A373C
	|-Enumerable.Iterator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A38E8 Offset: 0x25A38E8 VA: 0x25A38E8
	|-Enumerable.Iterator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A3AA8 Offset: 0x25A3AA8 VA: 0x25A3AA8
	|-Enumerable.Iterator<Color>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A3C80 Offset: 0x25A3C80 VA: 0x25A3C80
	|-Enumerable.Iterator<ContourVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A3E68 Offset: 0x25A3E68 VA: 0x25A3E68
	|-Enumerable.Iterator<RaycastHit2D>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A4018 Offset: 0x25A4018 VA: 0x25A4018
	|-Enumerable.Iterator<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A41DC Offset: 0x25A41DC VA: 0x25A41DC
	|-Enumerable.Iterator<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A439C Offset: 0x25A439C VA: 0x25A439C
	|-Enumerable.Iterator<Vector4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x25A4574 Offset: 0x25A4574 VA: 0x25A4574
	|-Enumerable.Iterator<paragraph>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: 
