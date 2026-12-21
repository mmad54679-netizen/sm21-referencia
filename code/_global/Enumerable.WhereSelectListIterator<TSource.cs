// namespace: (global)
// kind: class
// source: dump.cs lines 235510-236792

private class Enumerable.WhereSelectListIterator<TSource, TResult> : Enumerable.Iterator<TResult> // TypeDefIndex: 3096
{
	// Fields
	private List<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private Func<TSource, TResult> selector; // 0x0
	private List.Enumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(List<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x250DDC8 Offset: 0x250DDC8 VA: 0x250DDC8
	|-Enumerable.WhereSelectListIterator<ButtonInfo, ButtonInfo>..ctor
	|
	|-RVA: 0x250E028 Offset: 0x250E028 VA: 0x250E028
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector3>..ctor
	|
	|-RVA: 0x250E2AC Offset: 0x250E2AC VA: 0x250E2AC
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector4>..ctor
	|
	|-RVA: 0x250E530 Offset: 0x250E530 VA: 0x250E530
	|-Enumerable.WhereSelectListIterator<bool, byte>..ctor
	|
	|-RVA: 0x250E790 Offset: 0x250E790 VA: 0x250E790
	|-Enumerable.WhereSelectListIterator<bool, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x250E9F0 Offset: 0x250E9F0 VA: 0x250E9F0
	|-Enumerable.WhereSelectListIterator<bool, short>..ctor
	|
	|-RVA: 0x250EC50 Offset: 0x250EC50 VA: 0x250EC50
	|-Enumerable.WhereSelectListIterator<bool, int>..ctor
	|
	|-RVA: 0x250EEB0 Offset: 0x250EEB0 VA: 0x250EEB0
	|-Enumerable.WhereSelectListIterator<bool, Int32Enum>..ctor
	|
	|-RVA: 0x250F110 Offset: 0x250F110 VA: 0x250F110
	|-Enumerable.WhereSelectListIterator<bool, IntPtr>..ctor
	|
	|-RVA: 0x250F370 Offset: 0x250F370 VA: 0x250F370
	|-Enumerable.WhereSelectListIterator<bool, object>..ctor
	|
	|-RVA: 0x250F5D0 Offset: 0x250F5D0 VA: 0x250F5D0
	|-Enumerable.WhereSelectListIterator<bool, float>..ctor
	|
	|-RVA: 0x250F830 Offset: 0x250F830 VA: 0x250F830
	|-Enumerable.WhereSelectListIterator<bool, Vector3>..ctor
	|
	|-RVA: 0x250FA94 Offset: 0x250FA94 VA: 0x250FA94
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x250FCF4 Offset: 0x250FCF4 VA: 0x250FCF4
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, int>..ctor
	|
	|-RVA: 0x250FF58 Offset: 0x250FF58 VA: 0x250FF58
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, object>..ctor
	|
	|-RVA: 0x25101BC Offset: 0x25101BC VA: 0x25101BC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, byte>..ctor
	|
	|-RVA: 0x2510414 Offset: 0x2510414 VA: 0x2510414
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, int>..ctor
	|
	|-RVA: 0x251066C Offset: 0x251066C VA: 0x251066C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, object>..ctor
	|
	|-RVA: 0x25108C4 Offset: 0x25108C4 VA: 0x25108C4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, float>..ctor
	|
	|-RVA: 0x2510B1C Offset: 0x2510B1C VA: 0x2510B1C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, int>..ctor
	|
	|-RVA: 0x2510D74 Offset: 0x2510D74 VA: 0x2510D74
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, object>..ctor
	|
	|-RVA: 0x2510FCC Offset: 0x2510FCC VA: 0x2510FCC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, float>..ctor
	|
	|-RVA: 0x2511224 Offset: 0x2511224 VA: 0x2511224
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, int>..ctor
	|
	|-RVA: 0x2511488 Offset: 0x2511488 VA: 0x2511488
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, object>..ctor
	|
	|-RVA: 0x25116EC Offset: 0x25116EC VA: 0x25116EC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, float>..ctor
	|
	|-RVA: 0x2511950 Offset: 0x2511950 VA: 0x2511950
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, int>..ctor
	|
	|-RVA: 0x2511BA8 Offset: 0x2511BA8 VA: 0x2511BA8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, object>..ctor
	|
	|-RVA: 0x2511E00 Offset: 0x2511E00 VA: 0x2511E00
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, float>..ctor
	|
	|-RVA: 0x2512058 Offset: 0x2512058 VA: 0x2512058
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>..ctor
	|
	|-RVA: 0x25122BC Offset: 0x25122BC VA: 0x25122BC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x251251C Offset: 0x251251C VA: 0x251251C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x251277C Offset: 0x251277C VA: 0x251277C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, short>..ctor
	|
	|-RVA: 0x25129E0 Offset: 0x25129E0 VA: 0x25129E0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>..ctor
	|
	|-RVA: 0x2512C44 Offset: 0x2512C44 VA: 0x2512C44
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Int32Enum>..ctor
	|
	|-RVA: 0x2512EA8 Offset: 0x2512EA8 VA: 0x2512EA8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, IntPtr>..ctor
	|
	|-RVA: 0x251310C Offset: 0x251310C VA: 0x251310C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x2513370 Offset: 0x2513370 VA: 0x2513370
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>..ctor
	|
	|-RVA: 0x25135D4 Offset: 0x25135D4 VA: 0x25135D4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Vector3>..ctor
	|
	|-RVA: 0x2513838 Offset: 0x2513838 VA: 0x2513838
	|-Enumerable.WhereSelectListIterator<double, double>..ctor
	|
	|-RVA: 0x2513A98 Offset: 0x2513A98 VA: 0x2513A98
	|-Enumerable.WhereSelectListIterator<double, int>..ctor
	|
	|-RVA: 0x2513CF8 Offset: 0x2513CF8 VA: 0x2513CF8
	|-Enumerable.WhereSelectListIterator<double, float>..ctor
	|
	|-RVA: 0x2513F58 Offset: 0x2513F58 VA: 0x2513F58
	|-Enumerable.WhereSelectListIterator<int, byte>..ctor
	|
	|-RVA: 0x25141B0 Offset: 0x25141B0 VA: 0x25141B0
	|-Enumerable.WhereSelectListIterator<int, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2514408 Offset: 0x2514408 VA: 0x2514408
	|-Enumerable.WhereSelectListIterator<int, double>..ctor
	|
	|-RVA: 0x2514660 Offset: 0x2514660 VA: 0x2514660
	|-Enumerable.WhereSelectListIterator<int, short>..ctor
	|
	|-RVA: 0x25148B8 Offset: 0x25148B8 VA: 0x25148B8
	|-Enumerable.WhereSelectListIterator<int, int>..ctor
	|
	|-RVA: 0x2514B10 Offset: 0x2514B10 VA: 0x2514B10
	|-Enumerable.WhereSelectListIterator<int, Int32Enum>..ctor
	|
	|-RVA: 0x2514D68 Offset: 0x2514D68 VA: 0x2514D68
	|-Enumerable.WhereSelectListIterator<int, IntPtr>..ctor
	|
	|-RVA: 0x2514FC0 Offset: 0x2514FC0 VA: 0x2514FC0
	|-Enumerable.WhereSelectListIterator<int, object>..ctor
	|
	|-RVA: 0x2515218 Offset: 0x2515218 VA: 0x2515218
	|-Enumerable.WhereSelectListIterator<int, float>..ctor
	|
	|-RVA: 0x2515470 Offset: 0x2515470 VA: 0x2515470
	|-Enumerable.WhereSelectListIterator<int, Vector3>..ctor
	|
	|-RVA: 0x25156CC Offset: 0x25156CC VA: 0x25156CC
	|-Enumerable.WhereSelectListIterator<IntPtr, byte>..ctor
	|
	|-RVA: 0x2515924 Offset: 0x2515924 VA: 0x2515924
	|-Enumerable.WhereSelectListIterator<IntPtr, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2515B7C Offset: 0x2515B7C VA: 0x2515B7C
	|-Enumerable.WhereSelectListIterator<IntPtr, short>..ctor
	|
	|-RVA: 0x2515DD4 Offset: 0x2515DD4 VA: 0x2515DD4
	|-Enumerable.WhereSelectListIterator<IntPtr, int>..ctor
	|
	|-RVA: 0x251602C Offset: 0x251602C VA: 0x251602C
	|-Enumerable.WhereSelectListIterator<IntPtr, Int32Enum>..ctor
	|
	|-RVA: 0x22DB6F0 Offset: 0x22DB6F0 VA: 0x22DB6F0
	|-Enumerable.WhereSelectListIterator<IntPtr, IntPtr>..ctor
	|
	|-RVA: 0x22DB948 Offset: 0x22DB948 VA: 0x22DB948
	|-Enumerable.WhereSelectListIterator<IntPtr, object>..ctor
	|
	|-RVA: 0x22DBBA0 Offset: 0x22DBBA0 VA: 0x22DBBA0
	|-Enumerable.WhereSelectListIterator<IntPtr, float>..ctor
	|
	|-RVA: 0x22DBDF8 Offset: 0x22DBDF8 VA: 0x22DBDF8
	|-Enumerable.WhereSelectListIterator<IntPtr, Vector3>..ctor
	|
	|-RVA: 0x22DC054 Offset: 0x22DC054 VA: 0x22DC054
	|-Enumerable.WhereSelectListIterator<object, byte>..ctor
	|
	|-RVA: 0x22DC2AC Offset: 0x22DC2AC VA: 0x22DC2AC
	|-Enumerable.WhereSelectListIterator<object, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x22DC504 Offset: 0x22DC504 VA: 0x22DC504
	|-Enumerable.WhereSelectListIterator<object, double>..ctor
	|
	|-RVA: 0x22DC75C Offset: 0x22DC75C VA: 0x22DC75C
	|-Enumerable.WhereSelectListIterator<object, short>..ctor
	|
	|-RVA: 0x22DC9B4 Offset: 0x22DC9B4 VA: 0x22DC9B4
	|-Enumerable.WhereSelectListIterator<object, int>..ctor
	|
	|-RVA: 0x22DCC0C Offset: 0x22DCC0C VA: 0x22DCC0C
	|-Enumerable.WhereSelectListIterator<object, Int32Enum>..ctor
	|
	|-RVA: 0x22DCE64 Offset: 0x22DCE64 VA: 0x22DCE64
	|-Enumerable.WhereSelectListIterator<object, IntPtr>..ctor
	|
	|-RVA: 0x22DD0BC Offset: 0x22DD0BC VA: 0x22DD0BC
	|-Enumerable.WhereSelectListIterator<object, object>..ctor
	|
	|-RVA: 0x22DD314 Offset: 0x22DD314 VA: 0x22DD314
	|-Enumerable.WhereSelectListIterator<object, float>..ctor
	|
	|-RVA: 0x22DD56C Offset: 0x22DD56C VA: 0x22DD56C
	|-Enumerable.WhereSelectListIterator<object, Vector3>..ctor
	|
	|-RVA: 0x22DD7C8 Offset: 0x22DD7C8 VA: 0x22DD7C8
	|-Enumerable.WhereSelectListIterator<object, Vector4>..ctor
	|
	|-RVA: 0x22DDA24 Offset: 0x22DDA24 VA: 0x22DDA24
	|-Enumerable.WhereSelectListIterator<float, double>..ctor
	|
	|-RVA: 0x22DDC84 Offset: 0x22DDC84 VA: 0x22DDC84
	|-Enumerable.WhereSelectListIterator<float, int>..ctor
	|
	|-RVA: 0x22DDEE4 Offset: 0x22DDEE4 VA: 0x22DDEE4
	|-Enumerable.WhereSelectListIterator<float, object>..ctor
	|
	|-RVA: 0x22DE144 Offset: 0x22DE144 VA: 0x22DE144
	|-Enumerable.WhereSelectListIterator<float, float>..ctor
	|
	|-RVA: 0x22DE3A4 Offset: 0x22DE3A4 VA: 0x22DE3A4
	|-Enumerable.WhereSelectListIterator<ContourVertex, Color>..ctor
	|
	|-RVA: 0x22DE650 Offset: 0x22DE650 VA: 0x22DE650
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector3>..ctor
	|
	|-RVA: 0x22DE8FC Offset: 0x22DE8FC VA: 0x22DE8FC
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector4>..ctor
	|
	|-RVA: 0x22DEBA8 Offset: 0x22DEBA8 VA: 0x22DEBA8
	|-Enumerable.WhereSelectListIterator<Vector2, Vector3>..ctor
	|
	|-RVA: 0x22DEE14 Offset: 0x22DEE14 VA: 0x22DEE14
	|-Enumerable.WhereSelectListIterator<Vector2, Vector4>..ctor
	|
	|-RVA: 0x22DF080 Offset: 0x22DF080 VA: 0x22DF080
	|-Enumerable.WhereSelectListIterator<Vector3, Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TResult> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x250DE1C Offset: 0x250DE1C VA: 0x250DE1C
	|-Enumerable.WhereSelectListIterator<ButtonInfo, ButtonInfo>.Clone
	|
	|-RVA: 0x250E07C Offset: 0x250E07C VA: 0x250E07C
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector3>.Clone
	|
	|-RVA: 0x250E300 Offset: 0x250E300 VA: 0x250E300
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector4>.Clone
	|
	|-RVA: 0x250E584 Offset: 0x250E584 VA: 0x250E584
	|-Enumerable.WhereSelectListIterator<bool, byte>.Clone
	|
	|-RVA: 0x250E7E4 Offset: 0x250E7E4 VA: 0x250E7E4
	|-Enumerable.WhereSelectListIterator<bool, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x250EA44 Offset: 0x250EA44 VA: 0x250EA44
	|-Enumerable.WhereSelectListIterator<bool, short>.Clone
	|
	|-RVA: 0x250ECA4 Offset: 0x250ECA4 VA: 0x250ECA4
	|-Enumerable.WhereSelectListIterator<bool, int>.Clone
	|
	|-RVA: 0x250EF04 Offset: 0x250EF04 VA: 0x250EF04
	|-Enumerable.WhereSelectListIterator<bool, Int32Enum>.Clone
	|
	|-RVA: 0x250F164 Offset: 0x250F164 VA: 0x250F164
	|-Enumerable.WhereSelectListIterator<bool, IntPtr>.Clone
	|
	|-RVA: 0x250F3C4 Offset: 0x250F3C4 VA: 0x250F3C4
	|-Enumerable.WhereSelectListIterator<bool, object>.Clone
	|
	|-RVA: 0x250F624 Offset: 0x250F624 VA: 0x250F624
	|-Enumerable.WhereSelectListIterator<bool, float>.Clone
	|
	|-RVA: 0x250F884 Offset: 0x250F884 VA: 0x250F884
	|-Enumerable.WhereSelectListIterator<bool, Vector3>.Clone
	|
	|-RVA: 0x250FAE8 Offset: 0x250FAE8 VA: 0x250FAE8
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x250FD48 Offset: 0x250FD48 VA: 0x250FD48
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, int>.Clone
	|
	|-RVA: 0x250FFAC Offset: 0x250FFAC VA: 0x250FFAC
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, object>.Clone
	|
	|-RVA: 0x2510210 Offset: 0x2510210 VA: 0x2510210
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, byte>.Clone
	|
	|-RVA: 0x2510468 Offset: 0x2510468 VA: 0x2510468
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, int>.Clone
	|
	|-RVA: 0x25106C0 Offset: 0x25106C0 VA: 0x25106C0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, object>.Clone
	|
	|-RVA: 0x2510918 Offset: 0x2510918 VA: 0x2510918
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, float>.Clone
	|
	|-RVA: 0x2510B70 Offset: 0x2510B70 VA: 0x2510B70
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, int>.Clone
	|
	|-RVA: 0x2510DC8 Offset: 0x2510DC8 VA: 0x2510DC8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, object>.Clone
	|
	|-RVA: 0x2511020 Offset: 0x2511020 VA: 0x2511020
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, float>.Clone
	|
	|-RVA: 0x2511278 Offset: 0x2511278 VA: 0x2511278
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, int>.Clone
	|
	|-RVA: 0x25114DC Offset: 0x25114DC VA: 0x25114DC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, object>.Clone
	|
	|-RVA: 0x2511740 Offset: 0x2511740 VA: 0x2511740
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, float>.Clone
	|
	|-RVA: 0x25119A4 Offset: 0x25119A4 VA: 0x25119A4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, int>.Clone
	|
	|-RVA: 0x2511BFC Offset: 0x2511BFC VA: 0x2511BFC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, object>.Clone
	|
	|-RVA: 0x2511E54 Offset: 0x2511E54 VA: 0x2511E54
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, float>.Clone
	|
	|-RVA: 0x25120AC Offset: 0x25120AC VA: 0x25120AC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>.Clone
	|
	|-RVA: 0x2512310 Offset: 0x2512310 VA: 0x2512310
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x2512570 Offset: 0x2512570 VA: 0x2512570
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x25127D0 Offset: 0x25127D0 VA: 0x25127D0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, short>.Clone
	|
	|-RVA: 0x2512A34 Offset: 0x2512A34 VA: 0x2512A34
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.Clone
	|
	|-RVA: 0x2512C98 Offset: 0x2512C98 VA: 0x2512C98
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Int32Enum>.Clone
	|
	|-RVA: 0x2512EFC Offset: 0x2512EFC VA: 0x2512EFC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, IntPtr>.Clone
	|
	|-RVA: 0x2513160 Offset: 0x2513160 VA: 0x2513160
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Clone
	|
	|-RVA: 0x25133C4 Offset: 0x25133C4 VA: 0x25133C4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>.Clone
	|
	|-RVA: 0x2513628 Offset: 0x2513628 VA: 0x2513628
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Vector3>.Clone
	|
	|-RVA: 0x251388C Offset: 0x251388C VA: 0x251388C
	|-Enumerable.WhereSelectListIterator<double, double>.Clone
	|
	|-RVA: 0x2513AEC Offset: 0x2513AEC VA: 0x2513AEC
	|-Enumerable.WhereSelectListIterator<double, int>.Clone
	|
	|-RVA: 0x2513D4C Offset: 0x2513D4C VA: 0x2513D4C
	|-Enumerable.WhereSelectListIterator<double, float>.Clone
	|
	|-RVA: 0x2513FAC Offset: 0x2513FAC VA: 0x2513FAC
	|-Enumerable.WhereSelectListIterator<int, byte>.Clone
	|
	|-RVA: 0x2514204 Offset: 0x2514204 VA: 0x2514204
	|-Enumerable.WhereSelectListIterator<int, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x251445C Offset: 0x251445C VA: 0x251445C
	|-Enumerable.WhereSelectListIterator<int, double>.Clone
	|
	|-RVA: 0x25146B4 Offset: 0x25146B4 VA: 0x25146B4
	|-Enumerable.WhereSelectListIterator<int, short>.Clone
	|
	|-RVA: 0x251490C Offset: 0x251490C VA: 0x251490C
	|-Enumerable.WhereSelectListIterator<int, int>.Clone
	|
	|-RVA: 0x2514B64 Offset: 0x2514B64 VA: 0x2514B64
	|-Enumerable.WhereSelectListIterator<int, Int32Enum>.Clone
	|
	|-RVA: 0x2514DBC Offset: 0x2514DBC VA: 0x2514DBC
	|-Enumerable.WhereSelectListIterator<int, IntPtr>.Clone
	|
	|-RVA: 0x2515014 Offset: 0x2515014 VA: 0x2515014
	|-Enumerable.WhereSelectListIterator<int, object>.Clone
	|
	|-RVA: 0x251526C Offset: 0x251526C VA: 0x251526C
	|-Enumerable.WhereSelectListIterator<int, float>.Clone
	|
	|-RVA: 0x25154C4 Offset: 0x25154C4 VA: 0x25154C4
	|-Enumerable.WhereSelectListIterator<int, Vector3>.Clone
	|
	|-RVA: 0x2515720 Offset: 0x2515720 VA: 0x2515720
	|-Enumerable.WhereSelectListIterator<IntPtr, byte>.Clone
	|
	|-RVA: 0x2515978 Offset: 0x2515978 VA: 0x2515978
	|-Enumerable.WhereSelectListIterator<IntPtr, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x2515BD0 Offset: 0x2515BD0 VA: 0x2515BD0
	|-Enumerable.WhereSelectListIterator<IntPtr, short>.Clone
	|
	|-RVA: 0x2515E28 Offset: 0x2515E28 VA: 0x2515E28
	|-Enumerable.WhereSelectListIterator<IntPtr, int>.Clone
	|
	|-RVA: 0x2516080 Offset: 0x2516080 VA: 0x2516080
	|-Enumerable.WhereSelectListIterator<IntPtr, Int32Enum>.Clone
	|
	|-RVA: 0x22DB744 Offset: 0x22DB744 VA: 0x22DB744
	|-Enumerable.WhereSelectListIterator<IntPtr, IntPtr>.Clone
	|
	|-RVA: 0x22DB99C Offset: 0x22DB99C VA: 0x22DB99C
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Clone
	|
	|-RVA: 0x22DBBF4 Offset: 0x22DBBF4 VA: 0x22DBBF4
	|-Enumerable.WhereSelectListIterator<IntPtr, float>.Clone
	|
	|-RVA: 0x22DBE4C Offset: 0x22DBE4C VA: 0x22DBE4C
	|-Enumerable.WhereSelectListIterator<IntPtr, Vector3>.Clone
	|
	|-RVA: 0x22DC0A8 Offset: 0x22DC0A8 VA: 0x22DC0A8
	|-Enumerable.WhereSelectListIterator<object, byte>.Clone
	|
	|-RVA: 0x22DC300 Offset: 0x22DC300 VA: 0x22DC300
	|-Enumerable.WhereSelectListIterator<object, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x22DC558 Offset: 0x22DC558 VA: 0x22DC558
	|-Enumerable.WhereSelectListIterator<object, double>.Clone
	|
	|-RVA: 0x22DC7B0 Offset: 0x22DC7B0 VA: 0x22DC7B0
	|-Enumerable.WhereSelectListIterator<object, short>.Clone
	|
	|-RVA: 0x22DCA08 Offset: 0x22DCA08 VA: 0x22DCA08
	|-Enumerable.WhereSelectListIterator<object, int>.Clone
	|
	|-RVA: 0x22DCC60 Offset: 0x22DCC60 VA: 0x22DCC60
	|-Enumerable.WhereSelectListIterator<object, Int32Enum>.Clone
	|
	|-RVA: 0x22DCEB8 Offset: 0x22DCEB8 VA: 0x22DCEB8
	|-Enumerable.WhereSelectListIterator<object, IntPtr>.Clone
	|
	|-RVA: 0x22DD110 Offset: 0x22DD110 VA: 0x22DD110
	|-Enumerable.WhereSelectListIterator<object, object>.Clone
	|
	|-RVA: 0x22DD368 Offset: 0x22DD368 VA: 0x22DD368
	|-Enumerable.WhereSelectListIterator<object, float>.Clone
	|
	|-RVA: 0x22DD5C0 Offset: 0x22DD5C0 VA: 0x22DD5C0
	|-Enumerable.WhereSelectListIterator<object, Vector3>.Clone
	|
	|-RVA: 0x22DD81C Offset: 0x22DD81C VA: 0x22DD81C
	|-Enumerable.WhereSelectListIterator<object, Vector4>.Clone
	|
	|-RVA: 0x22DDA78 Offset: 0x22DDA78 VA: 0x22DDA78
	|-Enumerable.WhereSelectListIterator<float, double>.Clone
	|
	|-RVA: 0x22DDCD8 Offset: 0x22DDCD8 VA: 0x22DDCD8
	|-Enumerable.WhereSelectListIterator<float, int>.Clone
	|
	|-RVA: 0x22DDF38 Offset: 0x22DDF38 VA: 0x22DDF38
	|-Enumerable.WhereSelectListIterator<float, object>.Clone
	|
	|-RVA: 0x22DE198 Offset: 0x22DE198 VA: 0x22DE198
	|-Enumerable.WhereSelectListIterator<float, float>.Clone
	|
	|-RVA: 0x22DE3F8 Offset: 0x22DE3F8 VA: 0x22DE3F8
	|-Enumerable.WhereSelectListIterator<ContourVertex, Color>.Clone
	|
	|-RVA: 0x22DE6A4 Offset: 0x22DE6A4 VA: 0x22DE6A4
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector3>.Clone
	|
	|-RVA: 0x22DE950 Offset: 0x22DE950 VA: 0x22DE950
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector4>.Clone
	|
	|-RVA: 0x22DEBFC Offset: 0x22DEBFC VA: 0x22DEBFC
	|-Enumerable.WhereSelectListIterator<Vector2, Vector3>.Clone
	|
	|-RVA: 0x22DEE68 Offset: 0x22DEE68 VA: 0x22DEE68
	|-Enumerable.WhereSelectListIterator<Vector2, Vector4>.Clone
	|
	|-RVA: 0x22DF0D4 Offset: 0x22DF0D4 VA: 0x22DF0D4
	|-Enumerable.WhereSelectListIterator<Vector3, Vector4>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x250DE9C Offset: 0x250DE9C VA: 0x250DE9C
	|-Enumerable.WhereSelectListIterator<ButtonInfo, ButtonInfo>.MoveNext
	|
	|-RVA: 0x250E0FC Offset: 0x250E0FC VA: 0x250E0FC
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector3>.MoveNext
	|
	|-RVA: 0x250E380 Offset: 0x250E380 VA: 0x250E380
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector4>.MoveNext
	|
	|-RVA: 0x250E604 Offset: 0x250E604 VA: 0x250E604
	|-Enumerable.WhereSelectListIterator<bool, byte>.MoveNext
	|
	|-RVA: 0x250E864 Offset: 0x250E864 VA: 0x250E864
	|-Enumerable.WhereSelectListIterator<bool, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x250EAC4 Offset: 0x250EAC4 VA: 0x250EAC4
	|-Enumerable.WhereSelectListIterator<bool, short>.MoveNext
	|
	|-RVA: 0x250ED24 Offset: 0x250ED24 VA: 0x250ED24
	|-Enumerable.WhereSelectListIterator<bool, int>.MoveNext
	|
	|-RVA: 0x250EF84 Offset: 0x250EF84 VA: 0x250EF84
	|-Enumerable.WhereSelectListIterator<bool, Int32Enum>.MoveNext
	|
	|-RVA: 0x250F1E4 Offset: 0x250F1E4 VA: 0x250F1E4
	|-Enumerable.WhereSelectListIterator<bool, IntPtr>.MoveNext
	|
	|-RVA: 0x250F444 Offset: 0x250F444 VA: 0x250F444
	|-Enumerable.WhereSelectListIterator<bool, object>.MoveNext
	|
	|-RVA: 0x250F6A4 Offset: 0x250F6A4 VA: 0x250F6A4
	|-Enumerable.WhereSelectListIterator<bool, float>.MoveNext
	|
	|-RVA: 0x250F904 Offset: 0x250F904 VA: 0x250F904
	|-Enumerable.WhereSelectListIterator<bool, Vector3>.MoveNext
	|
	|-RVA: 0x250FB68 Offset: 0x250FB68 VA: 0x250FB68
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x250FDC8 Offset: 0x250FDC8 VA: 0x250FDC8
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, int>.MoveNext
	|
	|-RVA: 0x251002C Offset: 0x251002C VA: 0x251002C
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, object>.MoveNext
	|
	|-RVA: 0x2510290 Offset: 0x2510290 VA: 0x2510290
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, byte>.MoveNext
	|
	|-RVA: 0x25104E8 Offset: 0x25104E8 VA: 0x25104E8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, int>.MoveNext
	|
	|-RVA: 0x2510740 Offset: 0x2510740 VA: 0x2510740
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, object>.MoveNext
	|
	|-RVA: 0x2510998 Offset: 0x2510998 VA: 0x2510998
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, float>.MoveNext
	|
	|-RVA: 0x2510BF0 Offset: 0x2510BF0 VA: 0x2510BF0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, int>.MoveNext
	|
	|-RVA: 0x2510E48 Offset: 0x2510E48 VA: 0x2510E48
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, object>.MoveNext
	|
	|-RVA: 0x25110A0 Offset: 0x25110A0 VA: 0x25110A0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, float>.MoveNext
	|
	|-RVA: 0x25112F8 Offset: 0x25112F8 VA: 0x25112F8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, int>.MoveNext
	|
	|-RVA: 0x251155C Offset: 0x251155C VA: 0x251155C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, object>.MoveNext
	|
	|-RVA: 0x25117C0 Offset: 0x25117C0 VA: 0x25117C0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, float>.MoveNext
	|
	|-RVA: 0x2511A24 Offset: 0x2511A24 VA: 0x2511A24
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, int>.MoveNext
	|
	|-RVA: 0x2511C7C Offset: 0x2511C7C VA: 0x2511C7C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, object>.MoveNext
	|
	|-RVA: 0x2511ED4 Offset: 0x2511ED4 VA: 0x2511ED4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, float>.MoveNext
	|
	|-RVA: 0x251212C Offset: 0x251212C VA: 0x251212C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>.MoveNext
	|
	|-RVA: 0x2512390 Offset: 0x2512390 VA: 0x2512390
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x25125F0 Offset: 0x25125F0 VA: 0x25125F0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x2512850 Offset: 0x2512850 VA: 0x2512850
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, short>.MoveNext
	|
	|-RVA: 0x2512AB4 Offset: 0x2512AB4 VA: 0x2512AB4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.MoveNext
	|
	|-RVA: 0x2512D18 Offset: 0x2512D18 VA: 0x2512D18
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Int32Enum>.MoveNext
	|
	|-RVA: 0x2512F7C Offset: 0x2512F7C VA: 0x2512F7C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, IntPtr>.MoveNext
	|
	|-RVA: 0x25131E0 Offset: 0x25131E0 VA: 0x25131E0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0x2513444 Offset: 0x2513444 VA: 0x2513444
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>.MoveNext
	|
	|-RVA: 0x25136A8 Offset: 0x25136A8 VA: 0x25136A8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Vector3>.MoveNext
	|
	|-RVA: 0x251390C Offset: 0x251390C VA: 0x251390C
	|-Enumerable.WhereSelectListIterator<double, double>.MoveNext
	|
	|-RVA: 0x2513B6C Offset: 0x2513B6C VA: 0x2513B6C
	|-Enumerable.WhereSelectListIterator<double, int>.MoveNext
	|
	|-RVA: 0x2513DCC Offset: 0x2513DCC VA: 0x2513DCC
	|-Enumerable.WhereSelectListIterator<double, float>.MoveNext
	|
	|-RVA: 0x251402C Offset: 0x251402C VA: 0x251402C
	|-Enumerable.WhereSelectListIterator<int, byte>.MoveNext
	|
	|-RVA: 0x2514284 Offset: 0x2514284 VA: 0x2514284
	|-Enumerable.WhereSelectListIterator<int, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x25144DC Offset: 0x25144DC VA: 0x25144DC
	|-Enumerable.WhereSelectListIterator<int, double>.MoveNext
	|
	|-RVA: 0x2514734 Offset: 0x2514734 VA: 0x2514734
	|-Enumerable.WhereSelectListIterator<int, short>.MoveNext
	|
	|-RVA: 0x251498C Offset: 0x251498C VA: 0x251498C
	|-Enumerable.WhereSelectListIterator<int, int>.MoveNext
	|
	|-RVA: 0x2514BE4 Offset: 0x2514BE4 VA: 0x2514BE4
	|-Enumerable.WhereSelectListIterator<int, Int32Enum>.MoveNext
	|
	|-RVA: 0x2514E3C Offset: 0x2514E3C VA: 0x2514E3C
	|-Enumerable.WhereSelectListIterator<int, IntPtr>.MoveNext
	|
	|-RVA: 0x2515094 Offset: 0x2515094 VA: 0x2515094
	|-Enumerable.WhereSelectListIterator<int, object>.MoveNext
	|
	|-RVA: 0x25152EC Offset: 0x25152EC VA: 0x25152EC
	|-Enumerable.WhereSelectListIterator<int, float>.MoveNext
	|
	|-RVA: 0x2515544 Offset: 0x2515544 VA: 0x2515544
	|-Enumerable.WhereSelectListIterator<int, Vector3>.MoveNext
	|
	|-RVA: 0x25157A0 Offset: 0x25157A0 VA: 0x25157A0
	|-Enumerable.WhereSelectListIterator<IntPtr, byte>.MoveNext
	|
	|-RVA: 0x25159F8 Offset: 0x25159F8 VA: 0x25159F8
	|-Enumerable.WhereSelectListIterator<IntPtr, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2515C50 Offset: 0x2515C50 VA: 0x2515C50
	|-Enumerable.WhereSelectListIterator<IntPtr, short>.MoveNext
	|
	|-RVA: 0x2515EA8 Offset: 0x2515EA8 VA: 0x2515EA8
	|-Enumerable.WhereSelectListIterator<IntPtr, int>.MoveNext
	|
	|-RVA: 0x2516100 Offset: 0x2516100 VA: 0x2516100
	|-Enumerable.WhereSelectListIterator<IntPtr, Int32Enum>.MoveNext
	|
	|-RVA: 0x22DB7C4 Offset: 0x22DB7C4 VA: 0x22DB7C4
	|-Enumerable.WhereSelectListIterator<IntPtr, IntPtr>.MoveNext
	|
	|-RVA: 0x22DBA1C Offset: 0x22DBA1C VA: 0x22DBA1C
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.MoveNext
	|
	|-RVA: 0x22DBC74 Offset: 0x22DBC74 VA: 0x22DBC74
	|-Enumerable.WhereSelectListIterator<IntPtr, float>.MoveNext
	|
	|-RVA: 0x22DBECC Offset: 0x22DBECC VA: 0x22DBECC
	|-Enumerable.WhereSelectListIterator<IntPtr, Vector3>.MoveNext
	|
	|-RVA: 0x22DC128 Offset: 0x22DC128 VA: 0x22DC128
	|-Enumerable.WhereSelectListIterator<object, byte>.MoveNext
	|
	|-RVA: 0x22DC380 Offset: 0x22DC380 VA: 0x22DC380
	|-Enumerable.WhereSelectListIterator<object, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x22DC5D8 Offset: 0x22DC5D8 VA: 0x22DC5D8
	|-Enumerable.WhereSelectListIterator<object, double>.MoveNext
	|
	|-RVA: 0x22DC830 Offset: 0x22DC830 VA: 0x22DC830
	|-Enumerable.WhereSelectListIterator<object, short>.MoveNext
	|
	|-RVA: 0x22DCA88 Offset: 0x22DCA88 VA: 0x22DCA88
	|-Enumerable.WhereSelectListIterator<object, int>.MoveNext
	|
	|-RVA: 0x22DCCE0 Offset: 0x22DCCE0 VA: 0x22DCCE0
	|-Enumerable.WhereSelectListIterator<object, Int32Enum>.MoveNext
	|
	|-RVA: 0x22DCF38 Offset: 0x22DCF38 VA: 0x22DCF38
	|-Enumerable.WhereSelectListIterator<object, IntPtr>.MoveNext
	|
	|-RVA: 0x22DD190 Offset: 0x22DD190 VA: 0x22DD190
	|-Enumerable.WhereSelectListIterator<object, object>.MoveNext
	|
	|-RVA: 0x22DD3E8 Offset: 0x22DD3E8 VA: 0x22DD3E8
	|-Enumerable.WhereSelectListIterator<object, float>.MoveNext
	|
	|-RVA: 0x22DD640 Offset: 0x22DD640 VA: 0x22DD640
	|-Enumerable.WhereSelectListIterator<object, Vector3>.MoveNext
	|
	|-RVA: 0x22DD89C Offset: 0x22DD89C VA: 0x22DD89C
	|-Enumerable.WhereSelectListIterator<object, Vector4>.MoveNext
	|
	|-RVA: 0x22DDAF8 Offset: 0x22DDAF8 VA: 0x22DDAF8
	|-Enumerable.WhereSelectListIterator<float, double>.MoveNext
	|
	|-RVA: 0x22DDD58 Offset: 0x22DDD58 VA: 0x22DDD58
	|-Enumerable.WhereSelectListIterator<float, int>.MoveNext
	|
	|-RVA: 0x22DDFB8 Offset: 0x22DDFB8 VA: 0x22DDFB8
	|-Enumerable.WhereSelectListIterator<float, object>.MoveNext
	|
	|-RVA: 0x22DE218 Offset: 0x22DE218 VA: 0x22DE218
	|-Enumerable.WhereSelectListIterator<float, float>.MoveNext
	|
	|-RVA: 0x22DE478 Offset: 0x22DE478 VA: 0x22DE478
	|-Enumerable.WhereSelectListIterator<ContourVertex, Color>.MoveNext
	|
	|-RVA: 0x22DE724 Offset: 0x22DE724 VA: 0x22DE724
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector3>.MoveNext
	|
	|-RVA: 0x22DE9D0 Offset: 0x22DE9D0 VA: 0x22DE9D0
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector4>.MoveNext
	|
	|-RVA: 0x22DEC7C Offset: 0x22DEC7C VA: 0x22DEC7C
	|-Enumerable.WhereSelectListIterator<Vector2, Vector3>.MoveNext
	|
	|-RVA: 0x22DEEE8 Offset: 0x22DEEE8 VA: 0x22DEEE8
	|-Enumerable.WhereSelectListIterator<Vector2, Vector4>.MoveNext
	|
	|-RVA: 0x22DF154 Offset: 0x22DF154 VA: 0x22DF154
	|-Enumerable.WhereSelectListIterator<Vector3, Vector4>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18E5604 Offset: 0x18E5604 VA: 0x18E5604
	|-Enumerable.WhereSelectListIterator<ButtonInfo, ButtonInfo>.Select<ButtonInfo>
	|
	|-RVA: 0x18E5690 Offset: 0x18E5690 VA: 0x18E5690
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E571C Offset: 0x18E571C VA: 0x18E571C
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<byte>
	|
	|-RVA: 0x18E57A8 Offset: 0x18E57A8 VA: 0x18E57A8
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E5834 Offset: 0x18E5834 VA: 0x18E5834
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<short>
	|
	|-RVA: 0x18E58C0 Offset: 0x18E58C0 VA: 0x18E58C0
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<int>
	|
	|-RVA: 0x18E594C Offset: 0x18E594C VA: 0x18E594C
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E59D8 Offset: 0x18E59D8 VA: 0x18E59D8
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<IntPtr>
	|
	|-RVA: 0x18E5A64 Offset: 0x18E5A64 VA: 0x18E5A64
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<object>
	|
	|-RVA: 0x18E5AF0 Offset: 0x18E5AF0 VA: 0x18E5AF0
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<float>
	|
	|-RVA: 0x18E5B7C Offset: 0x18E5B7C VA: 0x18E5B7C
	|-Enumerable.WhereSelectListIterator<bool, object>.Select<Vector3>
	|
	|-RVA: 0x18E5C08 Offset: 0x18E5C08 VA: 0x18E5C08
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E5C94 Offset: 0x18E5C94 VA: 0x18E5C94
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E5D20 Offset: 0x18E5D20 VA: 0x18E5D20
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E5DAC Offset: 0x18E5DAC VA: 0x18E5DAC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, int>.Select<int>
	|
	|-RVA: 0x18E5E38 Offset: 0x18E5E38 VA: 0x18E5E38
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, int>.Select<object>
	|
	|-RVA: 0x18E5EC4 Offset: 0x18E5EC4 VA: 0x18E5EC4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, int>.Select<float>
	|
	|-RVA: 0x18E5F50 Offset: 0x18E5F50 VA: 0x18E5F50
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, int>.Select<int>
	|
	|-RVA: 0x18E5FDC Offset: 0x18E5FDC VA: 0x18E5FDC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, int>.Select<object>
	|
	|-RVA: 0x18E6068 Offset: 0x18E6068 VA: 0x18E6068
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, int>.Select<float>
	|
	|-RVA: 0x18E60F4 Offset: 0x18E60F4 VA: 0x18E60F4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, int>.Select<int>
	|
	|-RVA: 0x18E6180 Offset: 0x18E6180 VA: 0x18E6180
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, int>.Select<object>
	|
	|-RVA: 0x18E620C Offset: 0x18E620C VA: 0x18E620C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, int>.Select<float>
	|
	|-RVA: 0x18E6298 Offset: 0x18E6298 VA: 0x18E6298
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, int>.Select<int>
	|
	|-RVA: 0x18E6324 Offset: 0x18E6324 VA: 0x18E6324
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, int>.Select<object>
	|
	|-RVA: 0x18E63B0 Offset: 0x18E63B0 VA: 0x18E63B0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, int>.Select<float>
	|
	|-RVA: 0x18E643C Offset: 0x18E643C VA: 0x18E643C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E64C8 Offset: 0x18E64C8 VA: 0x18E64C8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E6554 Offset: 0x18E6554 VA: 0x18E6554
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E65E0 Offset: 0x18E65E0 VA: 0x18E65E0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.Select<int>
	|
	|-RVA: 0x18E666C Offset: 0x18E666C VA: 0x18E666C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.Select<object>
	|
	|-RVA: 0x18E66F8 Offset: 0x18E66F8 VA: 0x18E66F8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.Select<float>
	|
	|-RVA: 0x18E6784 Offset: 0x18E6784 VA: 0x18E6784
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<byte>
	|
	|-RVA: 0x18E6810 Offset: 0x18E6810 VA: 0x18E6810
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E689C Offset: 0x18E689C VA: 0x18E689C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<short>
	|
	|-RVA: 0x18E6928 Offset: 0x18E6928 VA: 0x18E6928
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<int>
	|
	|-RVA: 0x18E69B4 Offset: 0x18E69B4 VA: 0x18E69B4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E6A40 Offset: 0x18E6A40 VA: 0x18E6A40
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<IntPtr>
	|
	|-RVA: 0x18E6ACC Offset: 0x18E6ACC VA: 0x18E6ACC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<object>
	|
	|-RVA: 0x18E6B58 Offset: 0x18E6B58 VA: 0x18E6B58
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<float>
	|
	|-RVA: 0x18E6BE4 Offset: 0x18E6BE4 VA: 0x18E6BE4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<Vector3>
	|
	|-RVA: 0x18E6C70 Offset: 0x18E6C70 VA: 0x18E6C70
	|-Enumerable.WhereSelectListIterator<double, double>.Select<double>
	|
	|-RVA: 0x18E6CFC Offset: 0x18E6CFC VA: 0x18E6CFC
	|-Enumerable.WhereSelectListIterator<double, double>.Select<float>
	|
	|-RVA: 0x18E6D88 Offset: 0x18E6D88 VA: 0x18E6D88
	|-Enumerable.WhereSelectListIterator<double, float>.Select<double>
	|
	|-RVA: 0x18E6E14 Offset: 0x18E6E14 VA: 0x18E6E14
	|-Enumerable.WhereSelectListIterator<double, float>.Select<int>
	|
	|-RVA: 0x18E6EA0 Offset: 0x18E6EA0 VA: 0x18E6EA0
	|-Enumerable.WhereSelectListIterator<int, int>.Select<int>
	|
	|-RVA: 0x18E6F2C Offset: 0x18E6F2C VA: 0x18E6F2C
	|-Enumerable.WhereSelectListIterator<int, int>.Select<object>
	|
	|-RVA: 0x18E6FB8 Offset: 0x18E6FB8 VA: 0x18E6FB8
	|-Enumerable.WhereSelectListIterator<int, int>.Select<float>
	|
	|-RVA: 0x18E7044 Offset: 0x18E7044 VA: 0x18E7044
	|-Enumerable.WhereSelectListIterator<int, object>.Select<byte>
	|
	|-RVA: 0x18E70D0 Offset: 0x18E70D0 VA: 0x18E70D0
	|-Enumerable.WhereSelectListIterator<int, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E715C Offset: 0x18E715C VA: 0x18E715C
	|-Enumerable.WhereSelectListIterator<int, object>.Select<short>
	|
	|-RVA: 0x18E71E8 Offset: 0x18E71E8 VA: 0x18E71E8
	|-Enumerable.WhereSelectListIterator<int, object>.Select<int>
	|
	|-RVA: 0x18E7274 Offset: 0x18E7274 VA: 0x18E7274
	|-Enumerable.WhereSelectListIterator<int, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E7300 Offset: 0x18E7300 VA: 0x18E7300
	|-Enumerable.WhereSelectListIterator<int, object>.Select<IntPtr>
	|
	|-RVA: 0x18E738C Offset: 0x18E738C VA: 0x18E738C
	|-Enumerable.WhereSelectListIterator<int, object>.Select<object>
	|
	|-RVA: 0x18E7418 Offset: 0x18E7418 VA: 0x18E7418
	|-Enumerable.WhereSelectListIterator<int, object>.Select<float>
	|
	|-RVA: 0x18E74A4 Offset: 0x18E74A4 VA: 0x18E74A4
	|-Enumerable.WhereSelectListIterator<int, object>.Select<Vector3>
	|
	|-RVA: 0x18E7530 Offset: 0x18E7530 VA: 0x18E7530
	|-Enumerable.WhereSelectListIterator<int, float>.Select<double>
	|
	|-RVA: 0x18E75BC Offset: 0x18E75BC VA: 0x18E75BC
	|-Enumerable.WhereSelectListIterator<int, float>.Select<int>
	|
	|-RVA: 0x18E7648 Offset: 0x18E7648 VA: 0x18E7648
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<byte>
	|
	|-RVA: 0x18E76D4 Offset: 0x18E76D4 VA: 0x18E76D4
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E7760 Offset: 0x18E7760 VA: 0x18E7760
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<short>
	|
	|-RVA: 0x18E77EC Offset: 0x18E77EC VA: 0x18E77EC
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<int>
	|
	|-RVA: 0x18E7878 Offset: 0x18E7878 VA: 0x18E7878
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E7904 Offset: 0x18E7904 VA: 0x18E7904
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<IntPtr>
	|
	|-RVA: 0x18E7990 Offset: 0x18E7990 VA: 0x18E7990
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<object>
	|
	|-RVA: 0x18E7A1C Offset: 0x18E7A1C VA: 0x18E7A1C
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<float>
	|
	|-RVA: 0x18E7AA8 Offset: 0x18E7AA8 VA: 0x18E7AA8
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Select<Vector3>
	|
	|-RVA: 0x18E7B34 Offset: 0x18E7B34 VA: 0x18E7B34
	|-Enumerable.WhereSelectListIterator<object, int>.Select<int>
	|
	|-RVA: 0x18E7BC0 Offset: 0x18E7BC0 VA: 0x18E7BC0
	|-Enumerable.WhereSelectListIterator<object, int>.Select<object>
	|
	|-RVA: 0x18E7C4C Offset: 0x18E7C4C VA: 0x18E7C4C
	|-Enumerable.WhereSelectListIterator<object, int>.Select<float>
	|
	|-RVA: 0x18E7CD8 Offset: 0x18E7CD8 VA: 0x18E7CD8
	|-Enumerable.WhereSelectListIterator<object, IntPtr>.Select<object>
	|
	|-RVA: 0x18E7D64 Offset: 0x18E7D64 VA: 0x18E7D64
	|-Enumerable.WhereSelectListIterator<object, object>.Select<byte>
	|
	|-RVA: 0x18E7DF0 Offset: 0x18E7DF0 VA: 0x18E7DF0
	|-Enumerable.WhereSelectListIterator<object, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E7E7C Offset: 0x18E7E7C VA: 0x18E7E7C
	|-Enumerable.WhereSelectListIterator<object, object>.Select<short>
	|
	|-RVA: 0x18E7F08 Offset: 0x18E7F08 VA: 0x18E7F08
	|-Enumerable.WhereSelectListIterator<object, object>.Select<int>
	|
	|-RVA: 0x18E7F94 Offset: 0x18E7F94 VA: 0x18E7F94
	|-Enumerable.WhereSelectListIterator<object, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E8020 Offset: 0x18E8020 VA: 0x18E8020
	|-Enumerable.WhereSelectListIterator<object, object>.Select<IntPtr>
	|
	|-RVA: 0x18E80AC Offset: 0x18E80AC VA: 0x18E80AC
	|-Enumerable.WhereSelectListIterator<object, object>.Select<object>
	|
	|-RVA: 0x18E8138 Offset: 0x18E8138 VA: 0x18E8138
	|-Enumerable.WhereSelectListIterator<object, object>.Select<float>
	|
	|-RVA: 0x18E81C4 Offset: 0x18E81C4 VA: 0x18E81C4
	|-Enumerable.WhereSelectListIterator<object, object>.Select<Vector3>
	|
	|-RVA: 0x18E8250 Offset: 0x18E8250 VA: 0x18E8250
	|-Enumerable.WhereSelectListIterator<object, float>.Select<double>
	|
	|-RVA: 0x18E82DC Offset: 0x18E82DC VA: 0x18E82DC
	|-Enumerable.WhereSelectListIterator<object, float>.Select<int>
	|
	|-RVA: 0x18E8368 Offset: 0x18E8368 VA: 0x18E8368
	|-Enumerable.WhereSelectListIterator<object, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E83F4 Offset: 0x18E83F4 VA: 0x18E83F4
	|-Enumerable.WhereSelectListIterator<float, double>.Select<double>
	|
	|-RVA: 0x18E8480 Offset: 0x18E8480 VA: 0x18E8480
	|-Enumerable.WhereSelectListIterator<float, double>.Select<float>
	|
	|-RVA: 0x18E850C Offset: 0x18E850C VA: 0x18E850C
	|-Enumerable.WhereSelectListIterator<float, int>.Select<int>
	|
	|-RVA: 0x18E8598 Offset: 0x18E8598 VA: 0x18E8598
	|-Enumerable.WhereSelectListIterator<float, int>.Select<object>
	|
	|-RVA: 0x18E8624 Offset: 0x18E8624 VA: 0x18E8624
	|-Enumerable.WhereSelectListIterator<float, int>.Select<float>
	|
	|-RVA: 0x18E86B0 Offset: 0x18E86B0 VA: 0x18E86B0
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E873C Offset: 0x18E873C VA: 0x18E873C
	|-Enumerable.WhereSelectListIterator<Vector2, Vector3>.Select<Vector4>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x250DFB4 Offset: 0x250DFB4 VA: 0x250DFB4
	|-Enumerable.WhereSelectListIterator<ButtonInfo, ButtonInfo>.Where
	|
	|-RVA: 0x250E238 Offset: 0x250E238 VA: 0x250E238
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector3>.Where
	|
	|-RVA: 0x250E4BC Offset: 0x250E4BC VA: 0x250E4BC
	|-Enumerable.WhereSelectListIterator<DoubleVector3, Vector4>.Where
	|
	|-RVA: 0x250E71C Offset: 0x250E71C VA: 0x250E71C
	|-Enumerable.WhereSelectListIterator<bool, byte>.Where
	|
	|-RVA: 0x250E97C Offset: 0x250E97C VA: 0x250E97C
	|-Enumerable.WhereSelectListIterator<bool, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x250EBDC Offset: 0x250EBDC VA: 0x250EBDC
	|-Enumerable.WhereSelectListIterator<bool, short>.Where
	|
	|-RVA: 0x250EE3C Offset: 0x250EE3C VA: 0x250EE3C
	|-Enumerable.WhereSelectListIterator<bool, int>.Where
	|
	|-RVA: 0x250F09C Offset: 0x250F09C VA: 0x250F09C
	|-Enumerable.WhereSelectListIterator<bool, Int32Enum>.Where
	|
	|-RVA: 0x250F2FC Offset: 0x250F2FC VA: 0x250F2FC
	|-Enumerable.WhereSelectListIterator<bool, IntPtr>.Where
	|
	|-RVA: 0x250F55C Offset: 0x250F55C VA: 0x250F55C
	|-Enumerable.WhereSelectListIterator<bool, object>.Where
	|
	|-RVA: 0x250F7BC Offset: 0x250F7BC VA: 0x250F7BC
	|-Enumerable.WhereSelectListIterator<bool, float>.Where
	|
	|-RVA: 0x250FA20 Offset: 0x250FA20 VA: 0x250FA20
	|-Enumerable.WhereSelectListIterator<bool, Vector3>.Where
	|
	|-RVA: 0x250FC80 Offset: 0x250FC80 VA: 0x250FC80
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x250FEE4 Offset: 0x250FEE4 VA: 0x250FEE4
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, int>.Where
	|
	|-RVA: 0x2510148 Offset: 0x2510148 VA: 0x2510148
	|-Enumerable.WhereSelectListIterator<DictionaryEntry, object>.Where
	|
	|-RVA: 0x25103A0 Offset: 0x25103A0 VA: 0x25103A0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, byte>.Where
	|
	|-RVA: 0x25105F8 Offset: 0x25105F8 VA: 0x25105F8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, int>.Where
	|
	|-RVA: 0x2510850 Offset: 0x2510850 VA: 0x2510850
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, object>.Where
	|
	|-RVA: 0x2510AA8 Offset: 0x2510AA8 VA: 0x2510AA8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, byte>, float>.Where
	|
	|-RVA: 0x2510D00 Offset: 0x2510D00 VA: 0x2510D00
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, int>.Where
	|
	|-RVA: 0x2510F58 Offset: 0x2510F58 VA: 0x2510F58
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, object>.Where
	|
	|-RVA: 0x25111B0 Offset: 0x25111B0 VA: 0x25111B0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, int>, float>.Where
	|
	|-RVA: 0x2511414 Offset: 0x2511414 VA: 0x2511414
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, int>.Where
	|
	|-RVA: 0x2511678 Offset: 0x2511678 VA: 0x2511678
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, object>.Where
	|
	|-RVA: 0x25118DC Offset: 0x25118DC VA: 0x25118DC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, object>, float>.Where
	|
	|-RVA: 0x2511B34 Offset: 0x2511B34 VA: 0x2511B34
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, int>.Where
	|
	|-RVA: 0x2511D8C Offset: 0x2511D8C VA: 0x2511D8C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, object>.Where
	|
	|-RVA: 0x2511FE4 Offset: 0x2511FE4 VA: 0x2511FE4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<int, float>, float>.Where
	|
	|-RVA: 0x2512248 Offset: 0x2512248 VA: 0x2512248
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>.Where
	|
	|-RVA: 0x25124A8 Offset: 0x25124A8 VA: 0x25124A8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x2512708 Offset: 0x2512708 VA: 0x2512708
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x251296C Offset: 0x251296C VA: 0x251296C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, short>.Where
	|
	|-RVA: 0x2512BD0 Offset: 0x2512BD0 VA: 0x2512BD0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.Where
	|
	|-RVA: 0x2512E34 Offset: 0x2512E34 VA: 0x2512E34
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Int32Enum>.Where
	|
	|-RVA: 0x2513098 Offset: 0x2513098 VA: 0x2513098
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, IntPtr>.Where
	|
	|-RVA: 0x25132FC Offset: 0x25132FC VA: 0x25132FC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Where
	|
	|-RVA: 0x2513560 Offset: 0x2513560 VA: 0x2513560
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>.Where
	|
	|-RVA: 0x25137C4 Offset: 0x25137C4 VA: 0x25137C4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, Vector3>.Where
	|
	|-RVA: 0x2513A24 Offset: 0x2513A24 VA: 0x2513A24
	|-Enumerable.WhereSelectListIterator<double, double>.Where
	|
	|-RVA: 0x2513C84 Offset: 0x2513C84 VA: 0x2513C84
	|-Enumerable.WhereSelectListIterator<double, int>.Where
	|
	|-RVA: 0x2513EE4 Offset: 0x2513EE4 VA: 0x2513EE4
	|-Enumerable.WhereSelectListIterator<double, float>.Where
	|
	|-RVA: 0x251413C Offset: 0x251413C VA: 0x251413C
	|-Enumerable.WhereSelectListIterator<int, byte>.Where
	|
	|-RVA: 0x2514394 Offset: 0x2514394 VA: 0x2514394
	|-Enumerable.WhereSelectListIterator<int, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x25145EC Offset: 0x25145EC VA: 0x25145EC
	|-Enumerable.WhereSelectListIterator<int, double>.Where
	|
	|-RVA: 0x2514844 Offset: 0x2514844 VA: 0x2514844
	|-Enumerable.WhereSelectListIterator<int, short>.Where
	|
	|-RVA: 0x2514A9C Offset: 0x2514A9C VA: 0x2514A9C
	|-Enumerable.WhereSelectListIterator<int, int>.Where
	|
	|-RVA: 0x2514CF4 Offset: 0x2514CF4 VA: 0x2514CF4
	|-Enumerable.WhereSelectListIterator<int, Int32Enum>.Where
	|
	|-RVA: 0x2514F4C Offset: 0x2514F4C VA: 0x2514F4C
	|-Enumerable.WhereSelectListIterator<int, IntPtr>.Where
	|
	|-RVA: 0x25151A4 Offset: 0x25151A4 VA: 0x25151A4
	|-Enumerable.WhereSelectListIterator<int, object>.Where
	|
	|-RVA: 0x25153FC Offset: 0x25153FC VA: 0x25153FC
	|-Enumerable.WhereSelectListIterator<int, float>.Where
	|
	|-RVA: 0x2515658 Offset: 0x2515658 VA: 0x2515658
	|-Enumerable.WhereSelectListIterator<int, Vector3>.Where
	|
	|-RVA: 0x25158B0 Offset: 0x25158B0 VA: 0x25158B0
	|-Enumerable.WhereSelectListIterator<IntPtr, byte>.Where
	|
	|-RVA: 0x2515B08 Offset: 0x2515B08 VA: 0x2515B08
	|-Enumerable.WhereSelectListIterator<IntPtr, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x2515D60 Offset: 0x2515D60 VA: 0x2515D60
	|-Enumerable.WhereSelectListIterator<IntPtr, short>.Where
	|
	|-RVA: 0x2515FB8 Offset: 0x2515FB8 VA: 0x2515FB8
	|-Enumerable.WhereSelectListIterator<IntPtr, int>.Where
	|
	|-RVA: 0x2516210 Offset: 0x2516210 VA: 0x2516210
	|-Enumerable.WhereSelectListIterator<IntPtr, Int32Enum>.Where
	|
	|-RVA: 0x22DB8D4 Offset: 0x22DB8D4 VA: 0x22DB8D4
	|-Enumerable.WhereSelectListIterator<IntPtr, IntPtr>.Where
	|
	|-RVA: 0x22DBB2C Offset: 0x22DBB2C VA: 0x22DBB2C
	|-Enumerable.WhereSelectListIterator<IntPtr, object>.Where
	|
	|-RVA: 0x22DBD84 Offset: 0x22DBD84 VA: 0x22DBD84
	|-Enumerable.WhereSelectListIterator<IntPtr, float>.Where
	|
	|-RVA: 0x22DBFE0 Offset: 0x22DBFE0 VA: 0x22DBFE0
	|-Enumerable.WhereSelectListIterator<IntPtr, Vector3>.Where
	|
	|-RVA: 0x22DC238 Offset: 0x22DC238 VA: 0x22DC238
	|-Enumerable.WhereSelectListIterator<object, byte>.Where
	|
	|-RVA: 0x22DC490 Offset: 0x22DC490 VA: 0x22DC490
	|-Enumerable.WhereSelectListIterator<object, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x22DC6E8 Offset: 0x22DC6E8 VA: 0x22DC6E8
	|-Enumerable.WhereSelectListIterator<object, double>.Where
	|
	|-RVA: 0x22DC940 Offset: 0x22DC940 VA: 0x22DC940
	|-Enumerable.WhereSelectListIterator<object, short>.Where
	|
	|-RVA: 0x22DCB98 Offset: 0x22DCB98 VA: 0x22DCB98
	|-Enumerable.WhereSelectListIterator<object, int>.Where
	|
	|-RVA: 0x22DCDF0 Offset: 0x22DCDF0 VA: 0x22DCDF0
	|-Enumerable.WhereSelectListIterator<object, Int32Enum>.Where
	|
	|-RVA: 0x22DD048 Offset: 0x22DD048 VA: 0x22DD048
	|-Enumerable.WhereSelectListIterator<object, IntPtr>.Where
	|
	|-RVA: 0x22DD2A0 Offset: 0x22DD2A0 VA: 0x22DD2A0
	|-Enumerable.WhereSelectListIterator<object, object>.Where
	|
	|-RVA: 0x22DD4F8 Offset: 0x22DD4F8 VA: 0x22DD4F8
	|-Enumerable.WhereSelectListIterator<object, float>.Where
	|
	|-RVA: 0x22DD754 Offset: 0x22DD754 VA: 0x22DD754
	|-Enumerable.WhereSelectListIterator<object, Vector3>.Where
	|
	|-RVA: 0x22DD9B0 Offset: 0x22DD9B0 VA: 0x22DD9B0
	|-Enumerable.WhereSelectListIterator<object, Vector4>.Where
	|
	|-RVA: 0x22DDC10 Offset: 0x22DDC10 VA: 0x22DDC10
	|-Enumerable.WhereSelectListIterator<float, double>.Where
	|
	|-RVA: 0x22DDE70 Offset: 0x22DDE70 VA: 0x22DDE70
	|-Enumerable.WhereSelectListIterator<float, int>.Where
	|
	|-RVA: 0x22DE0D0 Offset: 0x22DE0D0 VA: 0x22DE0D0
	|-Enumerable.WhereSelectListIterator<float, object>.Where
	|
	|-RVA: 0x22DE330 Offset: 0x22DE330 VA: 0x22DE330
	|-Enumerable.WhereSelectListIterator<float, float>.Where
	|
	|-RVA: 0x22DE5DC Offset: 0x22DE5DC VA: 0x22DE5DC
	|-Enumerable.WhereSelectListIterator<ContourVertex, Color>.Where
	|
	|-RVA: 0x22DE888 Offset: 0x22DE888 VA: 0x22DE888
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector3>.Where
	|
	|-RVA: 0x22DEB34 Offset: 0x22DEB34 VA: 0x22DEB34
	|-Enumerable.WhereSelectListIterator<ContourVertex, Vector4>.Where
	|
	|-RVA: 0x22DEDA0 Offset: 0x22DEDA0 VA: 0x22DEDA0
	|-Enumerable.WhereSelectListIterator<Vector2, Vector3>.Where
	|
	|-RVA: 0x22DF00C Offset: 0x22DF00C VA: 0x22DF00C
	|-Enumerable.WhereSelectListIterator<Vector2, Vector4>.Where
	|
	|-RVA: 0x22DF284 Offset: 0x22DF284 VA: 0x22DF284
	|-Enumerable.WhereSelectListIterator<Vector3, Vector4>.Where
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA538C Offset: 0xDA538C VA: 0xDA538C
