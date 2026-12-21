// namespace: (global)
// kind: class
// source: dump.cs lines 234228-235509

private class Enumerable.WhereSelectArrayIterator<TSource, TResult> : Enumerable.Iterator<TResult> // TypeDefIndex: 3095
{
	// Fields
	private TSource[] source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private Func<TSource, TResult> selector; // 0x0
	private int index; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TSource[] source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232F7B0 Offset: 0x232F7B0 VA: 0x232F7B0
	|-Enumerable.WhereSelectArrayIterator<ButtonInfo, ButtonInfo>..ctor
	|
	|-RVA: 0x232F9D8 Offset: 0x232F9D8 VA: 0x232F9D8
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector3>..ctor
	|
	|-RVA: 0x232FC24 Offset: 0x232FC24 VA: 0x232FC24
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector4>..ctor
	|
	|-RVA: 0x232FE70 Offset: 0x232FE70 VA: 0x232FE70
	|-Enumerable.WhereSelectArrayIterator<bool, byte>..ctor
	|
	|-RVA: 0x2330098 Offset: 0x2330098 VA: 0x2330098
	|-Enumerable.WhereSelectArrayIterator<bool, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x23302C0 Offset: 0x23302C0 VA: 0x23302C0
	|-Enumerable.WhereSelectArrayIterator<bool, short>..ctor
	|
	|-RVA: 0x23304E8 Offset: 0x23304E8 VA: 0x23304E8
	|-Enumerable.WhereSelectArrayIterator<bool, int>..ctor
	|
	|-RVA: 0x2330710 Offset: 0x2330710 VA: 0x2330710
	|-Enumerable.WhereSelectArrayIterator<bool, Int32Enum>..ctor
	|
	|-RVA: 0x2330938 Offset: 0x2330938 VA: 0x2330938
	|-Enumerable.WhereSelectArrayIterator<bool, IntPtr>..ctor
	|
	|-RVA: 0x2330B60 Offset: 0x2330B60 VA: 0x2330B60
	|-Enumerable.WhereSelectArrayIterator<bool, object>..ctor
	|
	|-RVA: 0x2330D88 Offset: 0x2330D88 VA: 0x2330D88
	|-Enumerable.WhereSelectArrayIterator<bool, float>..ctor
	|
	|-RVA: 0x2330FB0 Offset: 0x2330FB0 VA: 0x2330FB0
	|-Enumerable.WhereSelectArrayIterator<bool, Vector3>..ctor
	|
	|-RVA: 0x23311DC Offset: 0x23311DC VA: 0x23311DC
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2331404 Offset: 0x2331404 VA: 0x2331404
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, int>..ctor
	|
	|-RVA: 0x233162C Offset: 0x233162C VA: 0x233162C
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, object>..ctor
	|
	|-RVA: 0x2331854 Offset: 0x2331854 VA: 0x2331854
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, byte>..ctor
	|
	|-RVA: 0x2331A74 Offset: 0x2331A74 VA: 0x2331A74
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, int>..ctor
	|
	|-RVA: 0x2331C94 Offset: 0x2331C94 VA: 0x2331C94
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, object>..ctor
	|
	|-RVA: 0x2331EB4 Offset: 0x2331EB4 VA: 0x2331EB4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, float>..ctor
	|
	|-RVA: 0x23320D4 Offset: 0x23320D4 VA: 0x23320D4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, int>..ctor
	|
	|-RVA: 0x23322F4 Offset: 0x23322F4 VA: 0x23322F4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, object>..ctor
	|
	|-RVA: 0x2332514 Offset: 0x2332514 VA: 0x2332514
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, float>..ctor
	|
	|-RVA: 0x2332734 Offset: 0x2332734 VA: 0x2332734
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, int>..ctor
	|
	|-RVA: 0x233295C Offset: 0x233295C VA: 0x233295C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, object>..ctor
	|
	|-RVA: 0x2332B84 Offset: 0x2332B84 VA: 0x2332B84
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, float>..ctor
	|
	|-RVA: 0x2332DAC Offset: 0x2332DAC VA: 0x2332DAC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, int>..ctor
	|
	|-RVA: 0x2332FCC Offset: 0x2332FCC VA: 0x2332FCC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, object>..ctor
	|
	|-RVA: 0x23331EC Offset: 0x23331EC VA: 0x23331EC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, float>..ctor
	|
	|-RVA: 0x233340C Offset: 0x233340C VA: 0x233340C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>..ctor
	|
	|-RVA: 0x2333634 Offset: 0x2333634 VA: 0x2333634
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x233385C Offset: 0x233385C VA: 0x233385C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2333A84 Offset: 0x2333A84 VA: 0x2333A84
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, short>..ctor
	|
	|-RVA: 0x2333CAC Offset: 0x2333CAC VA: 0x2333CAC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>..ctor
	|
	|-RVA: 0x2333ED4 Offset: 0x2333ED4 VA: 0x2333ED4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Int32Enum>..ctor
	|
	|-RVA: 0x23340FC Offset: 0x23340FC VA: 0x23340FC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, IntPtr>..ctor
	|
	|-RVA: 0x2334324 Offset: 0x2334324 VA: 0x2334324
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x233454C Offset: 0x233454C VA: 0x233454C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>..ctor
	|
	|-RVA: 0x2334774 Offset: 0x2334774 VA: 0x2334774
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Vector3>..ctor
	|
	|-RVA: 0x23349A0 Offset: 0x23349A0 VA: 0x23349A0
	|-Enumerable.WhereSelectArrayIterator<double, double>..ctor
	|
	|-RVA: 0x2334BC0 Offset: 0x2334BC0 VA: 0x2334BC0
	|-Enumerable.WhereSelectArrayIterator<double, int>..ctor
	|
	|-RVA: 0x2334DE0 Offset: 0x2334DE0 VA: 0x2334DE0
	|-Enumerable.WhereSelectArrayIterator<double, float>..ctor
	|
	|-RVA: 0x2335000 Offset: 0x2335000 VA: 0x2335000
	|-Enumerable.WhereSelectArrayIterator<int, byte>..ctor
	|
	|-RVA: 0x2335220 Offset: 0x2335220 VA: 0x2335220
	|-Enumerable.WhereSelectArrayIterator<int, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2335440 Offset: 0x2335440 VA: 0x2335440
	|-Enumerable.WhereSelectArrayIterator<int, double>..ctor
	|
	|-RVA: 0x2335660 Offset: 0x2335660 VA: 0x2335660
	|-Enumerable.WhereSelectArrayIterator<int, short>..ctor
	|
	|-RVA: 0x2335880 Offset: 0x2335880 VA: 0x2335880
	|-Enumerable.WhereSelectArrayIterator<int, int>..ctor
	|
	|-RVA: 0x2335AA0 Offset: 0x2335AA0 VA: 0x2335AA0
	|-Enumerable.WhereSelectArrayIterator<int, Int32Enum>..ctor
	|
	|-RVA: 0x2335CC0 Offset: 0x2335CC0 VA: 0x2335CC0
	|-Enumerable.WhereSelectArrayIterator<int, IntPtr>..ctor
	|
	|-RVA: 0x2335EE0 Offset: 0x2335EE0 VA: 0x2335EE0
	|-Enumerable.WhereSelectArrayIterator<int, object>..ctor
	|
	|-RVA: 0x2336100 Offset: 0x2336100 VA: 0x2336100
	|-Enumerable.WhereSelectArrayIterator<int, float>..ctor
	|
	|-RVA: 0x2336320 Offset: 0x2336320 VA: 0x2336320
	|-Enumerable.WhereSelectArrayIterator<int, Vector3>..ctor
	|
	|-RVA: 0x2336544 Offset: 0x2336544 VA: 0x2336544
	|-Enumerable.WhereSelectArrayIterator<IntPtr, byte>..ctor
	|
	|-RVA: 0x2336764 Offset: 0x2336764 VA: 0x2336764
	|-Enumerable.WhereSelectArrayIterator<IntPtr, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2336984 Offset: 0x2336984 VA: 0x2336984
	|-Enumerable.WhereSelectArrayIterator<IntPtr, short>..ctor
	|
	|-RVA: 0x2336BA4 Offset: 0x2336BA4 VA: 0x2336BA4
	|-Enumerable.WhereSelectArrayIterator<IntPtr, int>..ctor
	|
	|-RVA: 0x2336DC4 Offset: 0x2336DC4 VA: 0x2336DC4
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Int32Enum>..ctor
	|
	|-RVA: 0x2336FE4 Offset: 0x2336FE4 VA: 0x2336FE4
	|-Enumerable.WhereSelectArrayIterator<IntPtr, IntPtr>..ctor
	|
	|-RVA: 0x2337204 Offset: 0x2337204 VA: 0x2337204
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>..ctor
	|
	|-RVA: 0x2337424 Offset: 0x2337424 VA: 0x2337424
	|-Enumerable.WhereSelectArrayIterator<IntPtr, float>..ctor
	|
	|-RVA: 0x2337644 Offset: 0x2337644 VA: 0x2337644
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Vector3>..ctor
	|
	|-RVA: 0x2337868 Offset: 0x2337868 VA: 0x2337868
	|-Enumerable.WhereSelectArrayIterator<object, byte>..ctor
	|
	|-RVA: 0x2337A88 Offset: 0x2337A88 VA: 0x2337A88
	|-Enumerable.WhereSelectArrayIterator<object, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2337CA8 Offset: 0x2337CA8 VA: 0x2337CA8
	|-Enumerable.WhereSelectArrayIterator<object, double>..ctor
	|
	|-RVA: 0x2337EC8 Offset: 0x2337EC8 VA: 0x2337EC8
	|-Enumerable.WhereSelectArrayIterator<object, short>..ctor
	|
	|-RVA: 0x23380E8 Offset: 0x23380E8 VA: 0x23380E8
	|-Enumerable.WhereSelectArrayIterator<object, int>..ctor
	|
	|-RVA: 0x2338308 Offset: 0x2338308 VA: 0x2338308
	|-Enumerable.WhereSelectArrayIterator<object, Int32Enum>..ctor
	|
	|-RVA: 0x2338528 Offset: 0x2338528 VA: 0x2338528
	|-Enumerable.WhereSelectArrayIterator<object, IntPtr>..ctor
	|
	|-RVA: 0x2338748 Offset: 0x2338748 VA: 0x2338748
	|-Enumerable.WhereSelectArrayIterator<object, object>..ctor
	|
	|-RVA: 0x2338968 Offset: 0x2338968 VA: 0x2338968
	|-Enumerable.WhereSelectArrayIterator<object, float>..ctor
	|
	|-RVA: 0x2338B88 Offset: 0x2338B88 VA: 0x2338B88
	|-Enumerable.WhereSelectArrayIterator<object, Vector3>..ctor
	|
	|-RVA: 0x2338DAC Offset: 0x2338DAC VA: 0x2338DAC
	|-Enumerable.WhereSelectArrayIterator<object, Vector4>..ctor
	|
	|-RVA: 0x2338FD0 Offset: 0x2338FD0 VA: 0x2338FD0
	|-Enumerable.WhereSelectArrayIterator<float, double>..ctor
	|
	|-RVA: 0x23391F0 Offset: 0x23391F0 VA: 0x23391F0
	|-Enumerable.WhereSelectArrayIterator<float, int>..ctor
	|
	|-RVA: 0x2339410 Offset: 0x2339410 VA: 0x2339410
	|-Enumerable.WhereSelectArrayIterator<float, object>..ctor
	|
	|-RVA: 0x2339630 Offset: 0x2339630 VA: 0x2339630
	|-Enumerable.WhereSelectArrayIterator<float, float>..ctor
	|
	|-RVA: 0x2339850 Offset: 0x2339850 VA: 0x2339850
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Color>..ctor
	|
	|-RVA: 0x2339ACC Offset: 0x2339ACC VA: 0x2339ACC
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector3>..ctor
	|
	|-RVA: 0x2339D48 Offset: 0x2339D48 VA: 0x2339D48
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector4>..ctor
	|
	|-RVA: 0x2339FC4 Offset: 0x2339FC4 VA: 0x2339FC4
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector3>..ctor
	|
	|-RVA: 0x233A1F0 Offset: 0x233A1F0 VA: 0x233A1F0
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector4>..ctor
	|
	|-RVA: 0x233A41C Offset: 0x233A41C VA: 0x233A41C
	|-Enumerable.WhereSelectArrayIterator<Vector3, Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TResult> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232F804 Offset: 0x232F804 VA: 0x232F804
	|-Enumerable.WhereSelectArrayIterator<ButtonInfo, ButtonInfo>.Clone
	|
	|-RVA: 0x232FA2C Offset: 0x232FA2C VA: 0x232FA2C
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector3>.Clone
	|
	|-RVA: 0x232FC78 Offset: 0x232FC78 VA: 0x232FC78
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector4>.Clone
	|
	|-RVA: 0x232FEC4 Offset: 0x232FEC4 VA: 0x232FEC4
	|-Enumerable.WhereSelectArrayIterator<bool, byte>.Clone
	|
	|-RVA: 0x23300EC Offset: 0x23300EC VA: 0x23300EC
	|-Enumerable.WhereSelectArrayIterator<bool, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x2330314 Offset: 0x2330314 VA: 0x2330314
	|-Enumerable.WhereSelectArrayIterator<bool, short>.Clone
	|
	|-RVA: 0x233053C Offset: 0x233053C VA: 0x233053C
	|-Enumerable.WhereSelectArrayIterator<bool, int>.Clone
	|
	|-RVA: 0x2330764 Offset: 0x2330764 VA: 0x2330764
	|-Enumerable.WhereSelectArrayIterator<bool, Int32Enum>.Clone
	|
	|-RVA: 0x233098C Offset: 0x233098C VA: 0x233098C
	|-Enumerable.WhereSelectArrayIterator<bool, IntPtr>.Clone
	|
	|-RVA: 0x2330BB4 Offset: 0x2330BB4 VA: 0x2330BB4
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Clone
	|
	|-RVA: 0x2330DDC Offset: 0x2330DDC VA: 0x2330DDC
	|-Enumerable.WhereSelectArrayIterator<bool, float>.Clone
	|
	|-RVA: 0x2331004 Offset: 0x2331004 VA: 0x2331004
	|-Enumerable.WhereSelectArrayIterator<bool, Vector3>.Clone
	|
	|-RVA: 0x2331230 Offset: 0x2331230 VA: 0x2331230
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x2331458 Offset: 0x2331458 VA: 0x2331458
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, int>.Clone
	|
	|-RVA: 0x2331680 Offset: 0x2331680 VA: 0x2331680
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, object>.Clone
	|
	|-RVA: 0x23318A8 Offset: 0x23318A8 VA: 0x23318A8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, byte>.Clone
	|
	|-RVA: 0x2331AC8 Offset: 0x2331AC8 VA: 0x2331AC8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, int>.Clone
	|
	|-RVA: 0x2331CE8 Offset: 0x2331CE8 VA: 0x2331CE8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, object>.Clone
	|
	|-RVA: 0x2331F08 Offset: 0x2331F08 VA: 0x2331F08
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, float>.Clone
	|
	|-RVA: 0x2332128 Offset: 0x2332128 VA: 0x2332128
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, int>.Clone
	|
	|-RVA: 0x2332348 Offset: 0x2332348 VA: 0x2332348
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, object>.Clone
	|
	|-RVA: 0x2332568 Offset: 0x2332568 VA: 0x2332568
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, float>.Clone
	|
	|-RVA: 0x2332788 Offset: 0x2332788 VA: 0x2332788
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, int>.Clone
	|
	|-RVA: 0x23329B0 Offset: 0x23329B0 VA: 0x23329B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, object>.Clone
	|
	|-RVA: 0x2332BD8 Offset: 0x2332BD8 VA: 0x2332BD8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, float>.Clone
	|
	|-RVA: 0x2332E00 Offset: 0x2332E00 VA: 0x2332E00
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, int>.Clone
	|
	|-RVA: 0x2333020 Offset: 0x2333020 VA: 0x2333020
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, object>.Clone
	|
	|-RVA: 0x2333240 Offset: 0x2333240 VA: 0x2333240
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, float>.Clone
	|
	|-RVA: 0x2333460 Offset: 0x2333460 VA: 0x2333460
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>.Clone
	|
	|-RVA: 0x2333688 Offset: 0x2333688 VA: 0x2333688
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x23338B0 Offset: 0x23338B0 VA: 0x23338B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x2333AD8 Offset: 0x2333AD8 VA: 0x2333AD8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, short>.Clone
	|
	|-RVA: 0x2333D00 Offset: 0x2333D00 VA: 0x2333D00
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.Clone
	|
	|-RVA: 0x2333F28 Offset: 0x2333F28 VA: 0x2333F28
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Int32Enum>.Clone
	|
	|-RVA: 0x2334150 Offset: 0x2334150 VA: 0x2334150
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, IntPtr>.Clone
	|
	|-RVA: 0x2334378 Offset: 0x2334378 VA: 0x2334378
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Clone
	|
	|-RVA: 0x23345A0 Offset: 0x23345A0 VA: 0x23345A0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>.Clone
	|
	|-RVA: 0x23347C8 Offset: 0x23347C8 VA: 0x23347C8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Vector3>.Clone
	|
	|-RVA: 0x23349F4 Offset: 0x23349F4 VA: 0x23349F4
	|-Enumerable.WhereSelectArrayIterator<double, double>.Clone
	|
	|-RVA: 0x2334C14 Offset: 0x2334C14 VA: 0x2334C14
	|-Enumerable.WhereSelectArrayIterator<double, int>.Clone
	|
	|-RVA: 0x2334E34 Offset: 0x2334E34 VA: 0x2334E34
	|-Enumerable.WhereSelectArrayIterator<double, float>.Clone
	|
	|-RVA: 0x2335054 Offset: 0x2335054 VA: 0x2335054
	|-Enumerable.WhereSelectArrayIterator<int, byte>.Clone
	|
	|-RVA: 0x2335274 Offset: 0x2335274 VA: 0x2335274
	|-Enumerable.WhereSelectArrayIterator<int, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x2335494 Offset: 0x2335494 VA: 0x2335494
	|-Enumerable.WhereSelectArrayIterator<int, double>.Clone
	|
	|-RVA: 0x23356B4 Offset: 0x23356B4 VA: 0x23356B4
	|-Enumerable.WhereSelectArrayIterator<int, short>.Clone
	|
	|-RVA: 0x23358D4 Offset: 0x23358D4 VA: 0x23358D4
	|-Enumerable.WhereSelectArrayIterator<int, int>.Clone
	|
	|-RVA: 0x2335AF4 Offset: 0x2335AF4 VA: 0x2335AF4
	|-Enumerable.WhereSelectArrayIterator<int, Int32Enum>.Clone
	|
	|-RVA: 0x2335D14 Offset: 0x2335D14 VA: 0x2335D14
	|-Enumerable.WhereSelectArrayIterator<int, IntPtr>.Clone
	|
	|-RVA: 0x2335F34 Offset: 0x2335F34 VA: 0x2335F34
	|-Enumerable.WhereSelectArrayIterator<int, object>.Clone
	|
	|-RVA: 0x2336154 Offset: 0x2336154 VA: 0x2336154
	|-Enumerable.WhereSelectArrayIterator<int, float>.Clone
	|
	|-RVA: 0x2336374 Offset: 0x2336374 VA: 0x2336374
	|-Enumerable.WhereSelectArrayIterator<int, Vector3>.Clone
	|
	|-RVA: 0x2336598 Offset: 0x2336598 VA: 0x2336598
	|-Enumerable.WhereSelectArrayIterator<IntPtr, byte>.Clone
	|
	|-RVA: 0x23367B8 Offset: 0x23367B8 VA: 0x23367B8
	|-Enumerable.WhereSelectArrayIterator<IntPtr, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x23369D8 Offset: 0x23369D8 VA: 0x23369D8
	|-Enumerable.WhereSelectArrayIterator<IntPtr, short>.Clone
	|
	|-RVA: 0x2336BF8 Offset: 0x2336BF8 VA: 0x2336BF8
	|-Enumerable.WhereSelectArrayIterator<IntPtr, int>.Clone
	|
	|-RVA: 0x2336E18 Offset: 0x2336E18 VA: 0x2336E18
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Int32Enum>.Clone
	|
	|-RVA: 0x2337038 Offset: 0x2337038 VA: 0x2337038
	|-Enumerable.WhereSelectArrayIterator<IntPtr, IntPtr>.Clone
	|
	|-RVA: 0x2337258 Offset: 0x2337258 VA: 0x2337258
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Clone
	|
	|-RVA: 0x2337478 Offset: 0x2337478 VA: 0x2337478
	|-Enumerable.WhereSelectArrayIterator<IntPtr, float>.Clone
	|
	|-RVA: 0x2337698 Offset: 0x2337698 VA: 0x2337698
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Vector3>.Clone
	|
	|-RVA: 0x23378BC Offset: 0x23378BC VA: 0x23378BC
	|-Enumerable.WhereSelectArrayIterator<object, byte>.Clone
	|
	|-RVA: 0x2337ADC Offset: 0x2337ADC VA: 0x2337ADC
	|-Enumerable.WhereSelectArrayIterator<object, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x2337CFC Offset: 0x2337CFC VA: 0x2337CFC
	|-Enumerable.WhereSelectArrayIterator<object, double>.Clone
	|
	|-RVA: 0x2337F1C Offset: 0x2337F1C VA: 0x2337F1C
	|-Enumerable.WhereSelectArrayIterator<object, short>.Clone
	|
	|-RVA: 0x233813C Offset: 0x233813C VA: 0x233813C
	|-Enumerable.WhereSelectArrayIterator<object, int>.Clone
	|
	|-RVA: 0x233835C Offset: 0x233835C VA: 0x233835C
	|-Enumerable.WhereSelectArrayIterator<object, Int32Enum>.Clone
	|
	|-RVA: 0x233857C Offset: 0x233857C VA: 0x233857C
	|-Enumerable.WhereSelectArrayIterator<object, IntPtr>.Clone
	|
	|-RVA: 0x233879C Offset: 0x233879C VA: 0x233879C
	|-Enumerable.WhereSelectArrayIterator<object, object>.Clone
	|
	|-RVA: 0x23389BC Offset: 0x23389BC VA: 0x23389BC
	|-Enumerable.WhereSelectArrayIterator<object, float>.Clone
	|
	|-RVA: 0x2338BDC Offset: 0x2338BDC VA: 0x2338BDC
	|-Enumerable.WhereSelectArrayIterator<object, Vector3>.Clone
	|
	|-RVA: 0x2338E00 Offset: 0x2338E00 VA: 0x2338E00
	|-Enumerable.WhereSelectArrayIterator<object, Vector4>.Clone
	|
	|-RVA: 0x2339024 Offset: 0x2339024 VA: 0x2339024
	|-Enumerable.WhereSelectArrayIterator<float, double>.Clone
	|
	|-RVA: 0x2339244 Offset: 0x2339244 VA: 0x2339244
	|-Enumerable.WhereSelectArrayIterator<float, int>.Clone
	|
	|-RVA: 0x2339464 Offset: 0x2339464 VA: 0x2339464
	|-Enumerable.WhereSelectArrayIterator<float, object>.Clone
	|
	|-RVA: 0x2339684 Offset: 0x2339684 VA: 0x2339684
	|-Enumerable.WhereSelectArrayIterator<float, float>.Clone
	|
	|-RVA: 0x23398A4 Offset: 0x23398A4 VA: 0x23398A4
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Color>.Clone
	|
	|-RVA: 0x2339B20 Offset: 0x2339B20 VA: 0x2339B20
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector3>.Clone
	|
	|-RVA: 0x2339D9C Offset: 0x2339D9C VA: 0x2339D9C
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector4>.Clone
	|
	|-RVA: 0x233A018 Offset: 0x233A018 VA: 0x233A018
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector3>.Clone
	|
	|-RVA: 0x233A244 Offset: 0x233A244 VA: 0x233A244
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector4>.Clone
	|
	|-RVA: 0x233A470 Offset: 0x233A470 VA: 0x233A470
	|-Enumerable.WhereSelectArrayIterator<Vector3, Vector4>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232F884 Offset: 0x232F884 VA: 0x232F884
	|-Enumerable.WhereSelectArrayIterator<ButtonInfo, ButtonInfo>.MoveNext
	|
	|-RVA: 0x232FAAC Offset: 0x232FAAC VA: 0x232FAAC
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector3>.MoveNext
	|
	|-RVA: 0x232FCF8 Offset: 0x232FCF8 VA: 0x232FCF8
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector4>.MoveNext
	|
	|-RVA: 0x232FF44 Offset: 0x232FF44 VA: 0x232FF44
	|-Enumerable.WhereSelectArrayIterator<bool, byte>.MoveNext
	|
	|-RVA: 0x233016C Offset: 0x233016C VA: 0x233016C
	|-Enumerable.WhereSelectArrayIterator<bool, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2330394 Offset: 0x2330394 VA: 0x2330394
	|-Enumerable.WhereSelectArrayIterator<bool, short>.MoveNext
	|
	|-RVA: 0x23305BC Offset: 0x23305BC VA: 0x23305BC
	|-Enumerable.WhereSelectArrayIterator<bool, int>.MoveNext
	|
	|-RVA: 0x23307E4 Offset: 0x23307E4 VA: 0x23307E4
	|-Enumerable.WhereSelectArrayIterator<bool, Int32Enum>.MoveNext
	|
	|-RVA: 0x2330A0C Offset: 0x2330A0C VA: 0x2330A0C
	|-Enumerable.WhereSelectArrayIterator<bool, IntPtr>.MoveNext
	|
	|-RVA: 0x2330C34 Offset: 0x2330C34 VA: 0x2330C34
	|-Enumerable.WhereSelectArrayIterator<bool, object>.MoveNext
	|
	|-RVA: 0x2330E5C Offset: 0x2330E5C VA: 0x2330E5C
	|-Enumerable.WhereSelectArrayIterator<bool, float>.MoveNext
	|
	|-RVA: 0x2331084 Offset: 0x2331084 VA: 0x2331084
	|-Enumerable.WhereSelectArrayIterator<bool, Vector3>.MoveNext
	|
	|-RVA: 0x23312B0 Offset: 0x23312B0 VA: 0x23312B0
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x23314D8 Offset: 0x23314D8 VA: 0x23314D8
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, int>.MoveNext
	|
	|-RVA: 0x2331700 Offset: 0x2331700 VA: 0x2331700
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, object>.MoveNext
	|
	|-RVA: 0x2331928 Offset: 0x2331928 VA: 0x2331928
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, byte>.MoveNext
	|
	|-RVA: 0x2331B48 Offset: 0x2331B48 VA: 0x2331B48
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, int>.MoveNext
	|
	|-RVA: 0x2331D68 Offset: 0x2331D68 VA: 0x2331D68
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, object>.MoveNext
	|
	|-RVA: 0x2331F88 Offset: 0x2331F88 VA: 0x2331F88
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, float>.MoveNext
	|
	|-RVA: 0x23321A8 Offset: 0x23321A8 VA: 0x23321A8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, int>.MoveNext
	|
	|-RVA: 0x23323C8 Offset: 0x23323C8 VA: 0x23323C8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, object>.MoveNext
	|
	|-RVA: 0x23325E8 Offset: 0x23325E8 VA: 0x23325E8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, float>.MoveNext
	|
	|-RVA: 0x2332808 Offset: 0x2332808 VA: 0x2332808
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, int>.MoveNext
	|
	|-RVA: 0x2332A30 Offset: 0x2332A30 VA: 0x2332A30
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, object>.MoveNext
	|
	|-RVA: 0x2332C58 Offset: 0x2332C58 VA: 0x2332C58
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, float>.MoveNext
	|
	|-RVA: 0x2332E80 Offset: 0x2332E80 VA: 0x2332E80
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, int>.MoveNext
	|
	|-RVA: 0x23330A0 Offset: 0x23330A0 VA: 0x23330A0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, object>.MoveNext
	|
	|-RVA: 0x23332C0 Offset: 0x23332C0 VA: 0x23332C0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, float>.MoveNext
	|
	|-RVA: 0x23334E0 Offset: 0x23334E0 VA: 0x23334E0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>.MoveNext
	|
	|-RVA: 0x2333708 Offset: 0x2333708 VA: 0x2333708
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2333930 Offset: 0x2333930 VA: 0x2333930
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x2333B58 Offset: 0x2333B58 VA: 0x2333B58
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, short>.MoveNext
	|
	|-RVA: 0x2333D80 Offset: 0x2333D80 VA: 0x2333D80
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.MoveNext
	|
	|-RVA: 0x2333FA8 Offset: 0x2333FA8 VA: 0x2333FA8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Int32Enum>.MoveNext
	|
	|-RVA: 0x23341D0 Offset: 0x23341D0 VA: 0x23341D0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, IntPtr>.MoveNext
	|
	|-RVA: 0x23343F8 Offset: 0x23343F8 VA: 0x23343F8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0x2334620 Offset: 0x2334620 VA: 0x2334620
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>.MoveNext
	|
	|-RVA: 0x2334848 Offset: 0x2334848 VA: 0x2334848
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Vector3>.MoveNext
	|
	|-RVA: 0x2334A74 Offset: 0x2334A74 VA: 0x2334A74
	|-Enumerable.WhereSelectArrayIterator<double, double>.MoveNext
	|
	|-RVA: 0x2334C94 Offset: 0x2334C94 VA: 0x2334C94
	|-Enumerable.WhereSelectArrayIterator<double, int>.MoveNext
	|
	|-RVA: 0x2334EB4 Offset: 0x2334EB4 VA: 0x2334EB4
	|-Enumerable.WhereSelectArrayIterator<double, float>.MoveNext
	|
	|-RVA: 0x23350D4 Offset: 0x23350D4 VA: 0x23350D4
	|-Enumerable.WhereSelectArrayIterator<int, byte>.MoveNext
	|
	|-RVA: 0x23352F4 Offset: 0x23352F4 VA: 0x23352F4
	|-Enumerable.WhereSelectArrayIterator<int, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2335514 Offset: 0x2335514 VA: 0x2335514
	|-Enumerable.WhereSelectArrayIterator<int, double>.MoveNext
	|
	|-RVA: 0x2335734 Offset: 0x2335734 VA: 0x2335734
	|-Enumerable.WhereSelectArrayIterator<int, short>.MoveNext
	|
	|-RVA: 0x2335954 Offset: 0x2335954 VA: 0x2335954
	|-Enumerable.WhereSelectArrayIterator<int, int>.MoveNext
	|
	|-RVA: 0x2335B74 Offset: 0x2335B74 VA: 0x2335B74
	|-Enumerable.WhereSelectArrayIterator<int, Int32Enum>.MoveNext
	|
	|-RVA: 0x2335D94 Offset: 0x2335D94 VA: 0x2335D94
	|-Enumerable.WhereSelectArrayIterator<int, IntPtr>.MoveNext
	|
	|-RVA: 0x2335FB4 Offset: 0x2335FB4 VA: 0x2335FB4
	|-Enumerable.WhereSelectArrayIterator<int, object>.MoveNext
	|
	|-RVA: 0x23361D4 Offset: 0x23361D4 VA: 0x23361D4
	|-Enumerable.WhereSelectArrayIterator<int, float>.MoveNext
	|
	|-RVA: 0x23363F4 Offset: 0x23363F4 VA: 0x23363F4
	|-Enumerable.WhereSelectArrayIterator<int, Vector3>.MoveNext
	|
	|-RVA: 0x2336618 Offset: 0x2336618 VA: 0x2336618
	|-Enumerable.WhereSelectArrayIterator<IntPtr, byte>.MoveNext
	|
	|-RVA: 0x2336838 Offset: 0x2336838 VA: 0x2336838
	|-Enumerable.WhereSelectArrayIterator<IntPtr, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2336A58 Offset: 0x2336A58 VA: 0x2336A58
	|-Enumerable.WhereSelectArrayIterator<IntPtr, short>.MoveNext
	|
	|-RVA: 0x2336C78 Offset: 0x2336C78 VA: 0x2336C78
	|-Enumerable.WhereSelectArrayIterator<IntPtr, int>.MoveNext
	|
	|-RVA: 0x2336E98 Offset: 0x2336E98 VA: 0x2336E98
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Int32Enum>.MoveNext
	|
	|-RVA: 0x23370B8 Offset: 0x23370B8 VA: 0x23370B8
	|-Enumerable.WhereSelectArrayIterator<IntPtr, IntPtr>.MoveNext
	|
	|-RVA: 0x23372D8 Offset: 0x23372D8 VA: 0x23372D8
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.MoveNext
	|
	|-RVA: 0x23374F8 Offset: 0x23374F8 VA: 0x23374F8
	|-Enumerable.WhereSelectArrayIterator<IntPtr, float>.MoveNext
	|
	|-RVA: 0x2337718 Offset: 0x2337718 VA: 0x2337718
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Vector3>.MoveNext
	|
	|-RVA: 0x233793C Offset: 0x233793C VA: 0x233793C
	|-Enumerable.WhereSelectArrayIterator<object, byte>.MoveNext
	|
	|-RVA: 0x2337B5C Offset: 0x2337B5C VA: 0x2337B5C
	|-Enumerable.WhereSelectArrayIterator<object, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2337D7C Offset: 0x2337D7C VA: 0x2337D7C
	|-Enumerable.WhereSelectArrayIterator<object, double>.MoveNext
	|
	|-RVA: 0x2337F9C Offset: 0x2337F9C VA: 0x2337F9C
	|-Enumerable.WhereSelectArrayIterator<object, short>.MoveNext
	|
	|-RVA: 0x23381BC Offset: 0x23381BC VA: 0x23381BC
	|-Enumerable.WhereSelectArrayIterator<object, int>.MoveNext
	|
	|-RVA: 0x23383DC Offset: 0x23383DC VA: 0x23383DC
	|-Enumerable.WhereSelectArrayIterator<object, Int32Enum>.MoveNext
	|
	|-RVA: 0x23385FC Offset: 0x23385FC VA: 0x23385FC
	|-Enumerable.WhereSelectArrayIterator<object, IntPtr>.MoveNext
	|
	|-RVA: 0x233881C Offset: 0x233881C VA: 0x233881C
	|-Enumerable.WhereSelectArrayIterator<object, object>.MoveNext
	|
	|-RVA: 0x2338A3C Offset: 0x2338A3C VA: 0x2338A3C
	|-Enumerable.WhereSelectArrayIterator<object, float>.MoveNext
	|
	|-RVA: 0x2338C5C Offset: 0x2338C5C VA: 0x2338C5C
	|-Enumerable.WhereSelectArrayIterator<object, Vector3>.MoveNext
	|
	|-RVA: 0x2338E80 Offset: 0x2338E80 VA: 0x2338E80
	|-Enumerable.WhereSelectArrayIterator<object, Vector4>.MoveNext
	|
	|-RVA: 0x23390A4 Offset: 0x23390A4 VA: 0x23390A4
	|-Enumerable.WhereSelectArrayIterator<float, double>.MoveNext
	|
	|-RVA: 0x23392C4 Offset: 0x23392C4 VA: 0x23392C4
	|-Enumerable.WhereSelectArrayIterator<float, int>.MoveNext
	|
	|-RVA: 0x23394E4 Offset: 0x23394E4 VA: 0x23394E4
	|-Enumerable.WhereSelectArrayIterator<float, object>.MoveNext
	|
	|-RVA: 0x2339704 Offset: 0x2339704 VA: 0x2339704
	|-Enumerable.WhereSelectArrayIterator<float, float>.MoveNext
	|
	|-RVA: 0x2339924 Offset: 0x2339924 VA: 0x2339924
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Color>.MoveNext
	|
	|-RVA: 0x2339BA0 Offset: 0x2339BA0 VA: 0x2339BA0
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector3>.MoveNext
	|
	|-RVA: 0x2339E1C Offset: 0x2339E1C VA: 0x2339E1C
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector4>.MoveNext
	|
	|-RVA: 0x233A098 Offset: 0x233A098 VA: 0x233A098
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector3>.MoveNext
	|
	|-RVA: 0x233A2C4 Offset: 0x233A2C4 VA: 0x233A2C4
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector4>.MoveNext
	|
	|-RVA: 0x233A4F0 Offset: 0x233A4F0 VA: 0x233A4F0
	|-Enumerable.WhereSelectArrayIterator<Vector3, Vector4>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DF27C Offset: 0x18DF27C VA: 0x18DF27C
	|-Enumerable.WhereSelectArrayIterator<ButtonInfo, ButtonInfo>.Select<ButtonInfo>
	|
	|-RVA: 0x18DF308 Offset: 0x18DF308 VA: 0x18DF308
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18DF394 Offset: 0x18DF394 VA: 0x18DF394
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<byte>
	|
	|-RVA: 0x18DF420 Offset: 0x18DF420 VA: 0x18DF420
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18DF4AC Offset: 0x18DF4AC VA: 0x18DF4AC
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<short>
	|
	|-RVA: 0x18DF538 Offset: 0x18DF538 VA: 0x18DF538
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<int>
	|
	|-RVA: 0x18DF5C4 Offset: 0x18DF5C4 VA: 0x18DF5C4
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<Int32Enum>
	|
	|-RVA: 0x18DF650 Offset: 0x18DF650 VA: 0x18DF650
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<IntPtr>
	|
	|-RVA: 0x18DF6DC Offset: 0x18DF6DC VA: 0x18DF6DC
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<object>
	|
	|-RVA: 0x18DF768 Offset: 0x18DF768 VA: 0x18DF768
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<float>
	|
	|-RVA: 0x18DF7F4 Offset: 0x18DF7F4 VA: 0x18DF7F4
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Select<Vector3>
	|
	|-RVA: 0x18DF880 Offset: 0x18DF880 VA: 0x18DF880
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18DF90C Offset: 0x18DF90C VA: 0x18DF90C
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18DF998 Offset: 0x18DF998 VA: 0x18DF998
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18DFA24 Offset: 0x18DFA24 VA: 0x18DFA24
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, int>.Select<int>
	|
	|-RVA: 0x18DFAB0 Offset: 0x18DFAB0 VA: 0x18DFAB0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, int>.Select<object>
	|
	|-RVA: 0x18DFB3C Offset: 0x18DFB3C VA: 0x18DFB3C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, int>.Select<float>
	|
	|-RVA: 0x18DFBC8 Offset: 0x18DFBC8 VA: 0x18DFBC8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, int>.Select<int>
	|
	|-RVA: 0x18DFC54 Offset: 0x18DFC54 VA: 0x18DFC54
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, int>.Select<object>
	|
	|-RVA: 0x18DFCE0 Offset: 0x18DFCE0 VA: 0x18DFCE0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, int>.Select<float>
	|
	|-RVA: 0x18DFD6C Offset: 0x18DFD6C VA: 0x18DFD6C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, int>.Select<int>
	|
	|-RVA: 0x18DFDF8 Offset: 0x18DFDF8 VA: 0x18DFDF8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, int>.Select<object>
	|
	|-RVA: 0x18DFE84 Offset: 0x18DFE84 VA: 0x18DFE84
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, int>.Select<float>
	|
	|-RVA: 0x18DFF10 Offset: 0x18DFF10 VA: 0x18DFF10
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, int>.Select<int>
	|
	|-RVA: 0x18DFF9C Offset: 0x18DFF9C VA: 0x18DFF9C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, int>.Select<object>
	|
	|-RVA: 0x18E0028 Offset: 0x18E0028 VA: 0x18E0028
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, int>.Select<float>
	|
	|-RVA: 0x18E00B4 Offset: 0x18E00B4 VA: 0x18E00B4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E0140 Offset: 0x18E0140 VA: 0x18E0140
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E01CC Offset: 0x18E01CC VA: 0x18E01CC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E0258 Offset: 0x18E0258 VA: 0x18E0258
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.Select<int>
	|
	|-RVA: 0x18E02E4 Offset: 0x18E02E4 VA: 0x18E02E4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.Select<object>
	|
	|-RVA: 0x18E0370 Offset: 0x18E0370 VA: 0x18E0370
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.Select<float>
	|
	|-RVA: 0x18E03FC Offset: 0x18E03FC VA: 0x18E03FC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<byte>
	|
	|-RVA: 0x18E0488 Offset: 0x18E0488 VA: 0x18E0488
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E0514 Offset: 0x18E0514 VA: 0x18E0514
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<short>
	|
	|-RVA: 0x18E05A0 Offset: 0x18E05A0 VA: 0x18E05A0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<int>
	|
	|-RVA: 0x18E062C Offset: 0x18E062C VA: 0x18E062C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E06B8 Offset: 0x18E06B8 VA: 0x18E06B8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<IntPtr>
	|
	|-RVA: 0x18E0744 Offset: 0x18E0744 VA: 0x18E0744
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<object>
	|
	|-RVA: 0x18E07D0 Offset: 0x18E07D0 VA: 0x18E07D0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<float>
	|
	|-RVA: 0x18E085C Offset: 0x18E085C VA: 0x18E085C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<Vector3>
	|
	|-RVA: 0x18E08E8 Offset: 0x18E08E8 VA: 0x18E08E8
	|-Enumerable.WhereSelectArrayIterator<double, double>.Select<double>
	|
	|-RVA: 0x18E0974 Offset: 0x18E0974 VA: 0x18E0974
	|-Enumerable.WhereSelectArrayIterator<double, double>.Select<float>
	|
	|-RVA: 0x18E0A00 Offset: 0x18E0A00 VA: 0x18E0A00
	|-Enumerable.WhereSelectArrayIterator<double, float>.Select<double>
	|
	|-RVA: 0x18E0A8C Offset: 0x18E0A8C VA: 0x18E0A8C
	|-Enumerable.WhereSelectArrayIterator<double, float>.Select<int>
	|
	|-RVA: 0x18E0B18 Offset: 0x18E0B18 VA: 0x18E0B18
	|-Enumerable.WhereSelectArrayIterator<int, int>.Select<int>
	|
	|-RVA: 0x18E0BA4 Offset: 0x18E0BA4 VA: 0x18E0BA4
	|-Enumerable.WhereSelectArrayIterator<int, int>.Select<object>
	|
	|-RVA: 0x18E0C30 Offset: 0x18E0C30 VA: 0x18E0C30
	|-Enumerable.WhereSelectArrayIterator<int, int>.Select<float>
	|
	|-RVA: 0x18E0CBC Offset: 0x18E0CBC VA: 0x18E0CBC
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<byte>
	|
	|-RVA: 0x18E0D48 Offset: 0x18E0D48 VA: 0x18E0D48
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E0DD4 Offset: 0x18E0DD4 VA: 0x18E0DD4
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<short>
	|
	|-RVA: 0x18E0E60 Offset: 0x18E0E60 VA: 0x18E0E60
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<int>
	|
	|-RVA: 0x18E0EEC Offset: 0x18E0EEC VA: 0x18E0EEC
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E0F78 Offset: 0x18E0F78 VA: 0x18E0F78
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<IntPtr>
	|
	|-RVA: 0x18E1004 Offset: 0x18E1004 VA: 0x18E1004
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<object>
	|
	|-RVA: 0x18E1090 Offset: 0x18E1090 VA: 0x18E1090
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<float>
	|
	|-RVA: 0x18E111C Offset: 0x18E111C VA: 0x18E111C
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<Vector3>
	|
	|-RVA: 0x18E11A8 Offset: 0x18E11A8 VA: 0x18E11A8
	|-Enumerable.WhereSelectArrayIterator<int, float>.Select<double>
	|
	|-RVA: 0x18E1234 Offset: 0x18E1234 VA: 0x18E1234
	|-Enumerable.WhereSelectArrayIterator<int, float>.Select<int>
	|
	|-RVA: 0x18E12C0 Offset: 0x18E12C0 VA: 0x18E12C0
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<byte>
	|
	|-RVA: 0x18E134C Offset: 0x18E134C VA: 0x18E134C
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E13D8 Offset: 0x18E13D8 VA: 0x18E13D8
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<short>
	|
	|-RVA: 0x18E1464 Offset: 0x18E1464 VA: 0x18E1464
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<int>
	|
	|-RVA: 0x18E14F0 Offset: 0x18E14F0 VA: 0x18E14F0
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E157C Offset: 0x18E157C VA: 0x18E157C
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<IntPtr>
	|
	|-RVA: 0x18E1608 Offset: 0x18E1608 VA: 0x18E1608
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<object>
	|
	|-RVA: 0x18E1694 Offset: 0x18E1694 VA: 0x18E1694
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<float>
	|
	|-RVA: 0x18E1720 Offset: 0x18E1720 VA: 0x18E1720
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Select<Vector3>
	|
	|-RVA: 0x18E17AC Offset: 0x18E17AC VA: 0x18E17AC
	|-Enumerable.WhereSelectArrayIterator<object, int>.Select<int>
	|
	|-RVA: 0x18E1838 Offset: 0x18E1838 VA: 0x18E1838
	|-Enumerable.WhereSelectArrayIterator<object, int>.Select<object>
	|
	|-RVA: 0x18E18C4 Offset: 0x18E18C4 VA: 0x18E18C4
	|-Enumerable.WhereSelectArrayIterator<object, int>.Select<float>
	|
	|-RVA: 0x18E1950 Offset: 0x18E1950 VA: 0x18E1950
	|-Enumerable.WhereSelectArrayIterator<object, IntPtr>.Select<object>
	|
	|-RVA: 0x18E19DC Offset: 0x18E19DC VA: 0x18E19DC
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<byte>
	|
	|-RVA: 0x18E1A68 Offset: 0x18E1A68 VA: 0x18E1A68
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E1AF4 Offset: 0x18E1AF4 VA: 0x18E1AF4
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<short>
	|
	|-RVA: 0x18E1B80 Offset: 0x18E1B80 VA: 0x18E1B80
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<int>
	|
	|-RVA: 0x18E1C0C Offset: 0x18E1C0C VA: 0x18E1C0C
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E1C98 Offset: 0x18E1C98 VA: 0x18E1C98
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<IntPtr>
	|
	|-RVA: 0x18E1D24 Offset: 0x18E1D24 VA: 0x18E1D24
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<object>
	|
	|-RVA: 0x18E1DB0 Offset: 0x18E1DB0 VA: 0x18E1DB0
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<float>
	|
	|-RVA: 0x18E1E3C Offset: 0x18E1E3C VA: 0x18E1E3C
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<Vector3>
	|
	|-RVA: 0x18E1EC8 Offset: 0x18E1EC8 VA: 0x18E1EC8
	|-Enumerable.WhereSelectArrayIterator<object, float>.Select<double>
	|
	|-RVA: 0x18E1F54 Offset: 0x18E1F54 VA: 0x18E1F54
	|-Enumerable.WhereSelectArrayIterator<object, float>.Select<int>
	|
	|-RVA: 0x18E1FE0 Offset: 0x18E1FE0 VA: 0x18E1FE0
	|-Enumerable.WhereSelectArrayIterator<object, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E206C Offset: 0x18E206C VA: 0x18E206C
	|-Enumerable.WhereSelectArrayIterator<float, double>.Select<double>
	|
	|-RVA: 0x18E20F8 Offset: 0x18E20F8 VA: 0x18E20F8
	|-Enumerable.WhereSelectArrayIterator<float, double>.Select<float>
	|
	|-RVA: 0x18E2184 Offset: 0x18E2184 VA: 0x18E2184
	|-Enumerable.WhereSelectArrayIterator<float, int>.Select<int>
	|
	|-RVA: 0x18E2210 Offset: 0x18E2210 VA: 0x18E2210
	|-Enumerable.WhereSelectArrayIterator<float, int>.Select<object>
	|
	|-RVA: 0x18E229C Offset: 0x18E229C VA: 0x18E229C
	|-Enumerable.WhereSelectArrayIterator<float, int>.Select<float>
	|
	|-RVA: 0x18E2328 Offset: 0x18E2328 VA: 0x18E2328
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E23B4 Offset: 0x18E23B4 VA: 0x18E23B4
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector3>.Select<Vector4>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x232F964 Offset: 0x232F964 VA: 0x232F964
	|-Enumerable.WhereSelectArrayIterator<ButtonInfo, ButtonInfo>.Where
	|
	|-RVA: 0x232FBB0 Offset: 0x232FBB0 VA: 0x232FBB0
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector3>.Where
	|
	|-RVA: 0x232FDFC Offset: 0x232FDFC VA: 0x232FDFC
	|-Enumerable.WhereSelectArrayIterator<DoubleVector3, Vector4>.Where
	|
	|-RVA: 0x2330024 Offset: 0x2330024 VA: 0x2330024
	|-Enumerable.WhereSelectArrayIterator<bool, byte>.Where
	|
	|-RVA: 0x233024C Offset: 0x233024C VA: 0x233024C
	|-Enumerable.WhereSelectArrayIterator<bool, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x2330474 Offset: 0x2330474 VA: 0x2330474
	|-Enumerable.WhereSelectArrayIterator<bool, short>.Where
	|
	|-RVA: 0x233069C Offset: 0x233069C VA: 0x233069C
	|-Enumerable.WhereSelectArrayIterator<bool, int>.Where
	|
	|-RVA: 0x23308C4 Offset: 0x23308C4 VA: 0x23308C4
	|-Enumerable.WhereSelectArrayIterator<bool, Int32Enum>.Where
	|
	|-RVA: 0x2330AEC Offset: 0x2330AEC VA: 0x2330AEC
	|-Enumerable.WhereSelectArrayIterator<bool, IntPtr>.Where
	|
	|-RVA: 0x2330D14 Offset: 0x2330D14 VA: 0x2330D14
	|-Enumerable.WhereSelectArrayIterator<bool, object>.Where
	|
	|-RVA: 0x2330F3C Offset: 0x2330F3C VA: 0x2330F3C
	|-Enumerable.WhereSelectArrayIterator<bool, float>.Where
	|
	|-RVA: 0x2331168 Offset: 0x2331168 VA: 0x2331168
	|-Enumerable.WhereSelectArrayIterator<bool, Vector3>.Where
	|
	|-RVA: 0x2331390 Offset: 0x2331390 VA: 0x2331390
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x23315B8 Offset: 0x23315B8 VA: 0x23315B8
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, int>.Where
	|
	|-RVA: 0x23317E0 Offset: 0x23317E0 VA: 0x23317E0
	|-Enumerable.WhereSelectArrayIterator<DictionaryEntry, object>.Where
	|
	|-RVA: 0x2331A00 Offset: 0x2331A00 VA: 0x2331A00
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, byte>.Where
	|
	|-RVA: 0x2331C20 Offset: 0x2331C20 VA: 0x2331C20
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, int>.Where
	|
	|-RVA: 0x2331E40 Offset: 0x2331E40 VA: 0x2331E40
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, object>.Where
	|
	|-RVA: 0x2332060 Offset: 0x2332060 VA: 0x2332060
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, byte>, float>.Where
	|
	|-RVA: 0x2332280 Offset: 0x2332280 VA: 0x2332280
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, int>.Where
	|
	|-RVA: 0x23324A0 Offset: 0x23324A0 VA: 0x23324A0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, object>.Where
	|
	|-RVA: 0x23326C0 Offset: 0x23326C0 VA: 0x23326C0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, int>, float>.Where
	|
	|-RVA: 0x23328E8 Offset: 0x23328E8 VA: 0x23328E8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, int>.Where
	|
	|-RVA: 0x2332B10 Offset: 0x2332B10 VA: 0x2332B10
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, object>.Where
	|
	|-RVA: 0x2332D38 Offset: 0x2332D38 VA: 0x2332D38
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, object>, float>.Where
	|
	|-RVA: 0x2332F58 Offset: 0x2332F58 VA: 0x2332F58
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, int>.Where
	|
	|-RVA: 0x2333178 Offset: 0x2333178 VA: 0x2333178
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, object>.Where
	|
	|-RVA: 0x2333398 Offset: 0x2333398 VA: 0x2333398
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<int, float>, float>.Where
	|
	|-RVA: 0x23335C0 Offset: 0x23335C0 VA: 0x23335C0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>.Where
	|
	|-RVA: 0x23337E8 Offset: 0x23337E8 VA: 0x23337E8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x2333A10 Offset: 0x2333A10 VA: 0x2333A10
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x2333C38 Offset: 0x2333C38 VA: 0x2333C38
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, short>.Where
	|
	|-RVA: 0x2333E60 Offset: 0x2333E60 VA: 0x2333E60
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.Where
	|
	|-RVA: 0x2334088 Offset: 0x2334088 VA: 0x2334088
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Int32Enum>.Where
	|
	|-RVA: 0x23342B0 Offset: 0x23342B0 VA: 0x23342B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, IntPtr>.Where
	|
	|-RVA: 0x23344D8 Offset: 0x23344D8 VA: 0x23344D8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Where
	|
	|-RVA: 0x2334700 Offset: 0x2334700 VA: 0x2334700
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>.Where
	|
	|-RVA: 0x233492C Offset: 0x233492C VA: 0x233492C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, Vector3>.Where
	|
	|-RVA: 0x2334B4C Offset: 0x2334B4C VA: 0x2334B4C
	|-Enumerable.WhereSelectArrayIterator<double, double>.Where
	|
	|-RVA: 0x2334D6C Offset: 0x2334D6C VA: 0x2334D6C
	|-Enumerable.WhereSelectArrayIterator<double, int>.Where
	|
	|-RVA: 0x2334F8C Offset: 0x2334F8C VA: 0x2334F8C
	|-Enumerable.WhereSelectArrayIterator<double, float>.Where
	|
	|-RVA: 0x23351AC Offset: 0x23351AC VA: 0x23351AC
	|-Enumerable.WhereSelectArrayIterator<int, byte>.Where
	|
	|-RVA: 0x23353CC Offset: 0x23353CC VA: 0x23353CC
	|-Enumerable.WhereSelectArrayIterator<int, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x23355EC Offset: 0x23355EC VA: 0x23355EC
	|-Enumerable.WhereSelectArrayIterator<int, double>.Where
	|
	|-RVA: 0x233580C Offset: 0x233580C VA: 0x233580C
	|-Enumerable.WhereSelectArrayIterator<int, short>.Where
	|
	|-RVA: 0x2335A2C Offset: 0x2335A2C VA: 0x2335A2C
	|-Enumerable.WhereSelectArrayIterator<int, int>.Where
	|
	|-RVA: 0x2335C4C Offset: 0x2335C4C VA: 0x2335C4C
	|-Enumerable.WhereSelectArrayIterator<int, Int32Enum>.Where
	|
	|-RVA: 0x2335E6C Offset: 0x2335E6C VA: 0x2335E6C
	|-Enumerable.WhereSelectArrayIterator<int, IntPtr>.Where
	|
	|-RVA: 0x233608C Offset: 0x233608C VA: 0x233608C
	|-Enumerable.WhereSelectArrayIterator<int, object>.Where
	|
	|-RVA: 0x23362AC Offset: 0x23362AC VA: 0x23362AC
	|-Enumerable.WhereSelectArrayIterator<int, float>.Where
	|
	|-RVA: 0x23364D0 Offset: 0x23364D0 VA: 0x23364D0
	|-Enumerable.WhereSelectArrayIterator<int, Vector3>.Where
	|
	|-RVA: 0x23366F0 Offset: 0x23366F0 VA: 0x23366F0
	|-Enumerable.WhereSelectArrayIterator<IntPtr, byte>.Where
	|
	|-RVA: 0x2336910 Offset: 0x2336910 VA: 0x2336910
	|-Enumerable.WhereSelectArrayIterator<IntPtr, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x2336B30 Offset: 0x2336B30 VA: 0x2336B30
	|-Enumerable.WhereSelectArrayIterator<IntPtr, short>.Where
	|
	|-RVA: 0x2336D50 Offset: 0x2336D50 VA: 0x2336D50
	|-Enumerable.WhereSelectArrayIterator<IntPtr, int>.Where
	|
	|-RVA: 0x2336F70 Offset: 0x2336F70 VA: 0x2336F70
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Int32Enum>.Where
	|
	|-RVA: 0x2337190 Offset: 0x2337190 VA: 0x2337190
	|-Enumerable.WhereSelectArrayIterator<IntPtr, IntPtr>.Where
	|
	|-RVA: 0x23373B0 Offset: 0x23373B0 VA: 0x23373B0
	|-Enumerable.WhereSelectArrayIterator<IntPtr, object>.Where
	|
	|-RVA: 0x23375D0 Offset: 0x23375D0 VA: 0x23375D0
	|-Enumerable.WhereSelectArrayIterator<IntPtr, float>.Where
	|
	|-RVA: 0x23377F4 Offset: 0x23377F4 VA: 0x23377F4
	|-Enumerable.WhereSelectArrayIterator<IntPtr, Vector3>.Where
	|
	|-RVA: 0x2337A14 Offset: 0x2337A14 VA: 0x2337A14
	|-Enumerable.WhereSelectArrayIterator<object, byte>.Where
	|
	|-RVA: 0x2337C34 Offset: 0x2337C34 VA: 0x2337C34
	|-Enumerable.WhereSelectArrayIterator<object, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x2337E54 Offset: 0x2337E54 VA: 0x2337E54
	|-Enumerable.WhereSelectArrayIterator<object, double>.Where
	|
	|-RVA: 0x2338074 Offset: 0x2338074 VA: 0x2338074
	|-Enumerable.WhereSelectArrayIterator<object, short>.Where
	|
	|-RVA: 0x2338294 Offset: 0x2338294 VA: 0x2338294
	|-Enumerable.WhereSelectArrayIterator<object, int>.Where
	|
	|-RVA: 0x23384B4 Offset: 0x23384B4 VA: 0x23384B4
	|-Enumerable.WhereSelectArrayIterator<object, Int32Enum>.Where
	|
	|-RVA: 0x23386D4 Offset: 0x23386D4 VA: 0x23386D4
	|-Enumerable.WhereSelectArrayIterator<object, IntPtr>.Where
	|
	|-RVA: 0x23388F4 Offset: 0x23388F4 VA: 0x23388F4
	|-Enumerable.WhereSelectArrayIterator<object, object>.Where
	|
	|-RVA: 0x2338B14 Offset: 0x2338B14 VA: 0x2338B14
	|-Enumerable.WhereSelectArrayIterator<object, float>.Where
	|
	|-RVA: 0x2338D38 Offset: 0x2338D38 VA: 0x2338D38
	|-Enumerable.WhereSelectArrayIterator<object, Vector3>.Where
	|
	|-RVA: 0x2338F5C Offset: 0x2338F5C VA: 0x2338F5C
	|-Enumerable.WhereSelectArrayIterator<object, Vector4>.Where
	|
	|-RVA: 0x233917C Offset: 0x233917C VA: 0x233917C
	|-Enumerable.WhereSelectArrayIterator<float, double>.Where
	|
	|-RVA: 0x233939C Offset: 0x233939C VA: 0x233939C
	|-Enumerable.WhereSelectArrayIterator<float, int>.Where
	|
	|-RVA: 0x23395BC Offset: 0x23395BC VA: 0x23395BC
	|-Enumerable.WhereSelectArrayIterator<float, object>.Where
	|
	|-RVA: 0x23397DC Offset: 0x23397DC VA: 0x23397DC
	|-Enumerable.WhereSelectArrayIterator<float, float>.Where
	|
	|-RVA: 0x2339A58 Offset: 0x2339A58 VA: 0x2339A58
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Color>.Where
	|
	|-RVA: 0x2339CD4 Offset: 0x2339CD4 VA: 0x2339CD4
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector3>.Where
	|
	|-RVA: 0x2339F50 Offset: 0x2339F50 VA: 0x2339F50
	|-Enumerable.WhereSelectArrayIterator<ContourVertex, Vector4>.Where
	|
	|-RVA: 0x233A17C Offset: 0x233A17C VA: 0x233A17C
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector3>.Where
	|
	|-RVA: 0x233A3A8 Offset: 0x233A3A8 VA: 0x233A3A8
	|-Enumerable.WhereSelectArrayIterator<Vector2, Vector4>.Where
	|
	|-RVA: 0x233A5F4 Offset: 0x233A5F4 VA: 0x233A5F4
	|-Enumerable.WhereSelectArrayIterator<Vector3, Vector4>.Where
	*/
}

// Namespace: 
