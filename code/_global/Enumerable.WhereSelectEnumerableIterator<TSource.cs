// namespace: (global)
// kind: class
// source: dump.cs lines 232698-234227

private class Enumerable.WhereSelectEnumerableIterator<TSource, TResult> : Enumerable.Iterator<TResult> // TypeDefIndex: 3094
{
	// Fields
	private IEnumerable<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private Func<TSource, TResult> selector; // 0x0
	private IEnumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x233A668 Offset: 0x233A668 VA: 0x233A668
	|-Enumerable.WhereSelectEnumerableIterator<ButtonInfo, ButtonInfo>..ctor
	|
	|-RVA: 0x233AB10 Offset: 0x233AB10 VA: 0x233AB10
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector3>..ctor
	|
	|-RVA: 0x233AFD8 Offset: 0x233AFD8 VA: 0x233AFD8
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector4>..ctor
	|
	|-RVA: 0x233B4A0 Offset: 0x233B4A0 VA: 0x233B4A0
	|-Enumerable.WhereSelectEnumerableIterator<bool, byte>..ctor
	|
	|-RVA: 0x233B940 Offset: 0x233B940 VA: 0x233B940
	|-Enumerable.WhereSelectEnumerableIterator<bool, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x233BDE0 Offset: 0x233BDE0 VA: 0x233BDE0
	|-Enumerable.WhereSelectEnumerableIterator<bool, short>..ctor
	|
	|-RVA: 0x233C280 Offset: 0x233C280 VA: 0x233C280
	|-Enumerable.WhereSelectEnumerableIterator<bool, int>..ctor
	|
	|-RVA: 0x233C720 Offset: 0x233C720 VA: 0x233C720
	|-Enumerable.WhereSelectEnumerableIterator<bool, Int32Enum>..ctor
	|
	|-RVA: 0x233CBC0 Offset: 0x233CBC0 VA: 0x233CBC0
	|-Enumerable.WhereSelectEnumerableIterator<bool, IntPtr>..ctor
	|
	|-RVA: 0x233D060 Offset: 0x233D060 VA: 0x233D060
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>..ctor
	|
	|-RVA: 0x233D500 Offset: 0x233D500 VA: 0x233D500
	|-Enumerable.WhereSelectEnumerableIterator<bool, float>..ctor
	|
	|-RVA: 0x233D9A0 Offset: 0x233D9A0 VA: 0x233D9A0
	|-Enumerable.WhereSelectEnumerableIterator<bool, Vector3>..ctor
	|
	|-RVA: 0x233DE44 Offset: 0x233DE44 VA: 0x233DE44
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x233E2EC Offset: 0x233E2EC VA: 0x233E2EC
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, int>..ctor
	|
	|-RVA: 0x233E794 Offset: 0x233E794 VA: 0x233E794
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, object>..ctor
	|
	|-RVA: 0x233EC3C Offset: 0x233EC3C VA: 0x233EC3C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, byte>..ctor
	|
	|-RVA: 0x233F0DC Offset: 0x233F0DC VA: 0x233F0DC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>..ctor
	|
	|-RVA: 0x233F57C Offset: 0x233F57C VA: 0x233F57C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, object>..ctor
	|
	|-RVA: 0x233FA1C Offset: 0x233FA1C VA: 0x233FA1C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, float>..ctor
	|
	|-RVA: 0x233FEBC Offset: 0x233FEBC VA: 0x233FEBC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>..ctor
	|
	|-RVA: 0x234035C Offset: 0x234035C VA: 0x234035C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, object>..ctor
	|
	|-RVA: 0x23407FC Offset: 0x23407FC VA: 0x23407FC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, float>..ctor
	|
	|-RVA: 0x2340C9C Offset: 0x2340C9C VA: 0x2340C9C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>..ctor
	|
	|-RVA: 0x2341144 Offset: 0x2341144 VA: 0x2341144
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, object>..ctor
	|
	|-RVA: 0x23415EC Offset: 0x23415EC VA: 0x23415EC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, float>..ctor
	|
	|-RVA: 0x2341A94 Offset: 0x2341A94 VA: 0x2341A94
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>..ctor
	|
	|-RVA: 0x2341F34 Offset: 0x2341F34 VA: 0x2341F34
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, object>..ctor
	|
	|-RVA: 0x23423D4 Offset: 0x23423D4 VA: 0x23423D4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, float>..ctor
	|
	|-RVA: 0x24FE6D0 Offset: 0x24FE6D0 VA: 0x24FE6D0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>..ctor
	|
	|-RVA: 0x24FEB78 Offset: 0x24FEB78 VA: 0x24FEB78
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x24FF020 Offset: 0x24FF020 VA: 0x24FF020
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x24FF4C8 Offset: 0x24FF4C8 VA: 0x24FF4C8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, short>..ctor
	|
	|-RVA: 0x24FF970 Offset: 0x24FF970 VA: 0x24FF970
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>..ctor
	|
	|-RVA: 0x24FFE18 Offset: 0x24FFE18 VA: 0x24FFE18
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Int32Enum>..ctor
	|
	|-RVA: 0x25002C0 Offset: 0x25002C0 VA: 0x25002C0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, IntPtr>..ctor
	|
	|-RVA: 0x2500768 Offset: 0x2500768 VA: 0x2500768
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x2500C10 Offset: 0x2500C10 VA: 0x2500C10
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>..ctor
	|
	|-RVA: 0x25010B8 Offset: 0x25010B8 VA: 0x25010B8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Vector3>..ctor
	|
	|-RVA: 0x2501564 Offset: 0x2501564 VA: 0x2501564
	|-Enumerable.WhereSelectEnumerableIterator<double, double>..ctor
	|
	|-RVA: 0x2501A08 Offset: 0x2501A08 VA: 0x2501A08
	|-Enumerable.WhereSelectEnumerableIterator<double, int>..ctor
	|
	|-RVA: 0x2501EAC Offset: 0x2501EAC VA: 0x2501EAC
	|-Enumerable.WhereSelectEnumerableIterator<double, float>..ctor
	|
	|-RVA: 0x2502350 Offset: 0x2502350 VA: 0x2502350
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>..ctor
	|
	|-RVA: 0x25027F0 Offset: 0x25027F0 VA: 0x25027F0
	|-Enumerable.WhereSelectEnumerableIterator<int, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2502C90 Offset: 0x2502C90 VA: 0x2502C90
	|-Enumerable.WhereSelectEnumerableIterator<int, double>..ctor
	|
	|-RVA: 0x2503130 Offset: 0x2503130 VA: 0x2503130
	|-Enumerable.WhereSelectEnumerableIterator<int, short>..ctor
	|
	|-RVA: 0x25035D0 Offset: 0x25035D0 VA: 0x25035D0
	|-Enumerable.WhereSelectEnumerableIterator<int, int>..ctor
	|
	|-RVA: 0x2503A70 Offset: 0x2503A70 VA: 0x2503A70
	|-Enumerable.WhereSelectEnumerableIterator<int, Int32Enum>..ctor
	|
	|-RVA: 0x2503F10 Offset: 0x2503F10 VA: 0x2503F10
	|-Enumerable.WhereSelectEnumerableIterator<int, IntPtr>..ctor
	|
	|-RVA: 0x25043B0 Offset: 0x25043B0 VA: 0x25043B0
	|-Enumerable.WhereSelectEnumerableIterator<int, object>..ctor
	|
	|-RVA: 0x2504850 Offset: 0x2504850 VA: 0x2504850
	|-Enumerable.WhereSelectEnumerableIterator<int, float>..ctor
	|
	|-RVA: 0x2504CF0 Offset: 0x2504CF0 VA: 0x2504CF0
	|-Enumerable.WhereSelectEnumerableIterator<int, Vector3>..ctor
	|
	|-RVA: 0x2505194 Offset: 0x2505194 VA: 0x2505194
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, byte>..ctor
	|
	|-RVA: 0x2505634 Offset: 0x2505634 VA: 0x2505634
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2505AD4 Offset: 0x2505AD4 VA: 0x2505AD4
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, short>..ctor
	|
	|-RVA: 0x2505F74 Offset: 0x2505F74 VA: 0x2505F74
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, int>..ctor
	|
	|-RVA: 0x2506414 Offset: 0x2506414 VA: 0x2506414
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Int32Enum>..ctor
	|
	|-RVA: 0x25068B4 Offset: 0x25068B4 VA: 0x25068B4
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, IntPtr>..ctor
	|
	|-RVA: 0x2506D54 Offset: 0x2506D54 VA: 0x2506D54
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>..ctor
	|
	|-RVA: 0x25071F4 Offset: 0x25071F4 VA: 0x25071F4
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, float>..ctor
	|
	|-RVA: 0x2507694 Offset: 0x2507694 VA: 0x2507694
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Vector3>..ctor
	|
	|-RVA: 0x2507B38 Offset: 0x2507B38 VA: 0x2507B38
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>..ctor
	|
	|-RVA: 0x2507FD8 Offset: 0x2507FD8 VA: 0x2507FD8
	|-Enumerable.WhereSelectEnumerableIterator<object, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2508478 Offset: 0x2508478 VA: 0x2508478
	|-Enumerable.WhereSelectEnumerableIterator<object, double>..ctor
	|
	|-RVA: 0x2508918 Offset: 0x2508918 VA: 0x2508918
	|-Enumerable.WhereSelectEnumerableIterator<object, short>..ctor
	|
	|-RVA: 0x2508DB8 Offset: 0x2508DB8 VA: 0x2508DB8
	|-Enumerable.WhereSelectEnumerableIterator<object, int>..ctor
	|
	|-RVA: 0x2509258 Offset: 0x2509258 VA: 0x2509258
	|-Enumerable.WhereSelectEnumerableIterator<object, Int32Enum>..ctor
	|
	|-RVA: 0x25096F8 Offset: 0x25096F8 VA: 0x25096F8
	|-Enumerable.WhereSelectEnumerableIterator<object, IntPtr>..ctor
	|
	|-RVA: 0x2509B98 Offset: 0x2509B98 VA: 0x2509B98
	|-Enumerable.WhereSelectEnumerableIterator<object, object>..ctor
	|
	|-RVA: 0x250A038 Offset: 0x250A038 VA: 0x250A038
	|-Enumerable.WhereSelectEnumerableIterator<object, float>..ctor
	|
	|-RVA: 0x250A4D8 Offset: 0x250A4D8 VA: 0x250A4D8
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector3>..ctor
	|
	|-RVA: 0x250A97C Offset: 0x250A97C VA: 0x250A97C
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector4>..ctor
	|
	|-RVA: 0x250AE20 Offset: 0x250AE20 VA: 0x250AE20
	|-Enumerable.WhereSelectEnumerableIterator<float, double>..ctor
	|
	|-RVA: 0x250B2C4 Offset: 0x250B2C4 VA: 0x250B2C4
	|-Enumerable.WhereSelectEnumerableIterator<float, int>..ctor
	|
	|-RVA: 0x250B768 Offset: 0x250B768 VA: 0x250B768
	|-Enumerable.WhereSelectEnumerableIterator<float, object>..ctor
	|
	|-RVA: 0x250BC0C Offset: 0x250BC0C VA: 0x250BC0C
	|-Enumerable.WhereSelectEnumerableIterator<float, float>..ctor
	|
	|-RVA: 0x250C0B0 Offset: 0x250C0B0 VA: 0x250C0B0
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Color>..ctor
	|
	|-RVA: 0x250C5A8 Offset: 0x250C5A8 VA: 0x250C5A8
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector3>..ctor
	|
	|-RVA: 0x250CAA0 Offset: 0x250CAA0 VA: 0x250CAA0
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector4>..ctor
	|
	|-RVA: 0x250CF98 Offset: 0x250CF98 VA: 0x250CF98
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector3>..ctor
	|
	|-RVA: 0x250D44C Offset: 0x250D44C VA: 0x250D44C
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector4>..ctor
	|
	|-RVA: 0x250D900 Offset: 0x250D900 VA: 0x250D900
	|-Enumerable.WhereSelectEnumerableIterator<Vector3, Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TResult> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x233A6BC Offset: 0x233A6BC VA: 0x233A6BC
	|-Enumerable.WhereSelectEnumerableIterator<ButtonInfo, ButtonInfo>.Clone
	|
	|-RVA: 0x233AB64 Offset: 0x233AB64 VA: 0x233AB64
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector3>.Clone
	|
	|-RVA: 0x233B02C Offset: 0x233B02C VA: 0x233B02C
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector4>.Clone
	|
	|-RVA: 0x233B4F4 Offset: 0x233B4F4 VA: 0x233B4F4
	|-Enumerable.WhereSelectEnumerableIterator<bool, byte>.Clone
	|
	|-RVA: 0x233B994 Offset: 0x233B994 VA: 0x233B994
	|-Enumerable.WhereSelectEnumerableIterator<bool, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x233BE34 Offset: 0x233BE34 VA: 0x233BE34
	|-Enumerable.WhereSelectEnumerableIterator<bool, short>.Clone
	|
	|-RVA: 0x233C2D4 Offset: 0x233C2D4 VA: 0x233C2D4
	|-Enumerable.WhereSelectEnumerableIterator<bool, int>.Clone
	|
	|-RVA: 0x233C774 Offset: 0x233C774 VA: 0x233C774
	|-Enumerable.WhereSelectEnumerableIterator<bool, Int32Enum>.Clone
	|
	|-RVA: 0x233CC14 Offset: 0x233CC14 VA: 0x233CC14
	|-Enumerable.WhereSelectEnumerableIterator<bool, IntPtr>.Clone
	|
	|-RVA: 0x233D0B4 Offset: 0x233D0B4 VA: 0x233D0B4
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Clone
	|
	|-RVA: 0x233D554 Offset: 0x233D554 VA: 0x233D554
	|-Enumerable.WhereSelectEnumerableIterator<bool, float>.Clone
	|
	|-RVA: 0x233D9F4 Offset: 0x233D9F4 VA: 0x233D9F4
	|-Enumerable.WhereSelectEnumerableIterator<bool, Vector3>.Clone
	|
	|-RVA: 0x233DE98 Offset: 0x233DE98 VA: 0x233DE98
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x233E340 Offset: 0x233E340 VA: 0x233E340
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, int>.Clone
	|
	|-RVA: 0x233E7E8 Offset: 0x233E7E8 VA: 0x233E7E8
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, object>.Clone
	|
	|-RVA: 0x233EC90 Offset: 0x233EC90 VA: 0x233EC90
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, byte>.Clone
	|
	|-RVA: 0x233F130 Offset: 0x233F130 VA: 0x233F130
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>.Clone
	|
	|-RVA: 0x233F5D0 Offset: 0x233F5D0 VA: 0x233F5D0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, object>.Clone
	|
	|-RVA: 0x233FA70 Offset: 0x233FA70 VA: 0x233FA70
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, float>.Clone
	|
	|-RVA: 0x233FF10 Offset: 0x233FF10 VA: 0x233FF10
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>.Clone
	|
	|-RVA: 0x23403B0 Offset: 0x23403B0 VA: 0x23403B0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, object>.Clone
	|
	|-RVA: 0x2340850 Offset: 0x2340850 VA: 0x2340850
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, float>.Clone
	|
	|-RVA: 0x2340CF0 Offset: 0x2340CF0 VA: 0x2340CF0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>.Clone
	|
	|-RVA: 0x2341198 Offset: 0x2341198 VA: 0x2341198
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, object>.Clone
	|
	|-RVA: 0x2341640 Offset: 0x2341640 VA: 0x2341640
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, float>.Clone
	|
	|-RVA: 0x2341AE8 Offset: 0x2341AE8 VA: 0x2341AE8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>.Clone
	|
	|-RVA: 0x2341F88 Offset: 0x2341F88 VA: 0x2341F88
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, object>.Clone
	|
	|-RVA: 0x2342428 Offset: 0x2342428 VA: 0x2342428
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, float>.Clone
	|
	|-RVA: 0x24FE724 Offset: 0x24FE724 VA: 0x24FE724
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.Clone
	|
	|-RVA: 0x24FEBCC Offset: 0x24FEBCC VA: 0x24FEBCC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x24FF074 Offset: 0x24FF074 VA: 0x24FF074
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x24FF51C Offset: 0x24FF51C VA: 0x24FF51C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, short>.Clone
	|
	|-RVA: 0x24FF9C4 Offset: 0x24FF9C4 VA: 0x24FF9C4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Clone
	|
	|-RVA: 0x24FFE6C Offset: 0x24FFE6C VA: 0x24FFE6C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Int32Enum>.Clone
	|
	|-RVA: 0x2500314 Offset: 0x2500314 VA: 0x2500314
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, IntPtr>.Clone
	|
	|-RVA: 0x25007BC Offset: 0x25007BC VA: 0x25007BC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Clone
	|
	|-RVA: 0x2500C64 Offset: 0x2500C64 VA: 0x2500C64
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.Clone
	|
	|-RVA: 0x250110C Offset: 0x250110C VA: 0x250110C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Vector3>.Clone
	|
	|-RVA: 0x25015B8 Offset: 0x25015B8 VA: 0x25015B8
	|-Enumerable.WhereSelectEnumerableIterator<double, double>.Clone
	|
	|-RVA: 0x2501A5C Offset: 0x2501A5C VA: 0x2501A5C
	|-Enumerable.WhereSelectEnumerableIterator<double, int>.Clone
	|
	|-RVA: 0x2501F00 Offset: 0x2501F00 VA: 0x2501F00
	|-Enumerable.WhereSelectEnumerableIterator<double, float>.Clone
	|
	|-RVA: 0x25023A4 Offset: 0x25023A4 VA: 0x25023A4
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.Clone
	|
	|-RVA: 0x2502844 Offset: 0x2502844 VA: 0x2502844
	|-Enumerable.WhereSelectEnumerableIterator<int, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x2502CE4 Offset: 0x2502CE4 VA: 0x2502CE4
	|-Enumerable.WhereSelectEnumerableIterator<int, double>.Clone
	|
	|-RVA: 0x2503184 Offset: 0x2503184 VA: 0x2503184
	|-Enumerable.WhereSelectEnumerableIterator<int, short>.Clone
	|
	|-RVA: 0x2503624 Offset: 0x2503624 VA: 0x2503624
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Clone
	|
	|-RVA: 0x2503AC4 Offset: 0x2503AC4 VA: 0x2503AC4
	|-Enumerable.WhereSelectEnumerableIterator<int, Int32Enum>.Clone
	|
	|-RVA: 0x2503F64 Offset: 0x2503F64 VA: 0x2503F64
	|-Enumerable.WhereSelectEnumerableIterator<int, IntPtr>.Clone
	|
	|-RVA: 0x2504404 Offset: 0x2504404 VA: 0x2504404
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Clone
	|
	|-RVA: 0x25048A4 Offset: 0x25048A4 VA: 0x25048A4
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Clone
	|
	|-RVA: 0x2504D44 Offset: 0x2504D44 VA: 0x2504D44
	|-Enumerable.WhereSelectEnumerableIterator<int, Vector3>.Clone
	|
	|-RVA: 0x25051E8 Offset: 0x25051E8 VA: 0x25051E8
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, byte>.Clone
	|
	|-RVA: 0x2505688 Offset: 0x2505688 VA: 0x2505688
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x2505B28 Offset: 0x2505B28 VA: 0x2505B28
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, short>.Clone
	|
	|-RVA: 0x2505FC8 Offset: 0x2505FC8 VA: 0x2505FC8
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, int>.Clone
	|
	|-RVA: 0x2506468 Offset: 0x2506468 VA: 0x2506468
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Int32Enum>.Clone
	|
	|-RVA: 0x2506908 Offset: 0x2506908 VA: 0x2506908
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, IntPtr>.Clone
	|
	|-RVA: 0x2506DA8 Offset: 0x2506DA8 VA: 0x2506DA8
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Clone
	|
	|-RVA: 0x2507248 Offset: 0x2507248 VA: 0x2507248
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, float>.Clone
	|
	|-RVA: 0x25076E8 Offset: 0x25076E8 VA: 0x25076E8
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Vector3>.Clone
	|
	|-RVA: 0x2507B8C Offset: 0x2507B8C VA: 0x2507B8C
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.Clone
	|
	|-RVA: 0x250802C Offset: 0x250802C VA: 0x250802C
	|-Enumerable.WhereSelectEnumerableIterator<object, KeyValuePair<short, object>>.Clone
	|
	|-RVA: 0x25084CC Offset: 0x25084CC VA: 0x25084CC
	|-Enumerable.WhereSelectEnumerableIterator<object, double>.Clone
	|
	|-RVA: 0x250896C Offset: 0x250896C VA: 0x250896C
	|-Enumerable.WhereSelectEnumerableIterator<object, short>.Clone
	|
	|-RVA: 0x2508E0C Offset: 0x2508E0C VA: 0x2508E0C
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Clone
	|
	|-RVA: 0x25092AC Offset: 0x25092AC VA: 0x25092AC
	|-Enumerable.WhereSelectEnumerableIterator<object, Int32Enum>.Clone
	|
	|-RVA: 0x250974C Offset: 0x250974C VA: 0x250974C
	|-Enumerable.WhereSelectEnumerableIterator<object, IntPtr>.Clone
	|
	|-RVA: 0x2509BEC Offset: 0x2509BEC VA: 0x2509BEC
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Clone
	|
	|-RVA: 0x250A08C Offset: 0x250A08C VA: 0x250A08C
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Clone
	|
	|-RVA: 0x250A52C Offset: 0x250A52C VA: 0x250A52C
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector3>.Clone
	|
	|-RVA: 0x250A9D0 Offset: 0x250A9D0 VA: 0x250A9D0
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector4>.Clone
	|
	|-RVA: 0x250AE74 Offset: 0x250AE74 VA: 0x250AE74
	|-Enumerable.WhereSelectEnumerableIterator<float, double>.Clone
	|
	|-RVA: 0x250B318 Offset: 0x250B318 VA: 0x250B318
	|-Enumerable.WhereSelectEnumerableIterator<float, int>.Clone
	|
	|-RVA: 0x250B7BC Offset: 0x250B7BC VA: 0x250B7BC
	|-Enumerable.WhereSelectEnumerableIterator<float, object>.Clone
	|
	|-RVA: 0x250BC60 Offset: 0x250BC60 VA: 0x250BC60
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.Clone
	|
	|-RVA: 0x250C104 Offset: 0x250C104 VA: 0x250C104
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Color>.Clone
	|
	|-RVA: 0x250C5FC Offset: 0x250C5FC VA: 0x250C5FC
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector3>.Clone
	|
	|-RVA: 0x250CAF4 Offset: 0x250CAF4 VA: 0x250CAF4
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector4>.Clone
	|
	|-RVA: 0x250CFEC Offset: 0x250CFEC VA: 0x250CFEC
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector3>.Clone
	|
	|-RVA: 0x250D4A0 Offset: 0x250D4A0 VA: 0x250D4A0
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector4>.Clone
	|
	|-RVA: 0x250D954 Offset: 0x250D954 VA: 0x250D954
	|-Enumerable.WhereSelectEnumerableIterator<Vector3, Vector4>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public override void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x233A73C Offset: 0x233A73C VA: 0x233A73C
	|-Enumerable.WhereSelectEnumerableIterator<ButtonInfo, ButtonInfo>.Dispose
	|
	|-RVA: 0x233ABE4 Offset: 0x233ABE4 VA: 0x233ABE4
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector3>.Dispose
	|
	|-RVA: 0x233B0AC Offset: 0x233B0AC VA: 0x233B0AC
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector4>.Dispose
	|
	|-RVA: 0x233B574 Offset: 0x233B574 VA: 0x233B574
	|-Enumerable.WhereSelectEnumerableIterator<bool, byte>.Dispose
	|
	|-RVA: 0x233BA14 Offset: 0x233BA14 VA: 0x233BA14
	|-Enumerable.WhereSelectEnumerableIterator<bool, KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x233BEB4 Offset: 0x233BEB4 VA: 0x233BEB4
	|-Enumerable.WhereSelectEnumerableIterator<bool, short>.Dispose
	|
	|-RVA: 0x233C354 Offset: 0x233C354 VA: 0x233C354
	|-Enumerable.WhereSelectEnumerableIterator<bool, int>.Dispose
	|
	|-RVA: 0x233C7F4 Offset: 0x233C7F4 VA: 0x233C7F4
	|-Enumerable.WhereSelectEnumerableIterator<bool, Int32Enum>.Dispose
	|
	|-RVA: 0x233CC94 Offset: 0x233CC94 VA: 0x233CC94
	|-Enumerable.WhereSelectEnumerableIterator<bool, IntPtr>.Dispose
	|
	|-RVA: 0x233D134 Offset: 0x233D134 VA: 0x233D134
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Dispose
	|
	|-RVA: 0x233D5D4 Offset: 0x233D5D4 VA: 0x233D5D4
	|-Enumerable.WhereSelectEnumerableIterator<bool, float>.Dispose
	|
	|-RVA: 0x233DA74 Offset: 0x233DA74 VA: 0x233DA74
	|-Enumerable.WhereSelectEnumerableIterator<bool, Vector3>.Dispose
	|
	|-RVA: 0x233DF18 Offset: 0x233DF18 VA: 0x233DF18
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x233E3C0 Offset: 0x233E3C0 VA: 0x233E3C0
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, int>.Dispose
	|
	|-RVA: 0x233E868 Offset: 0x233E868 VA: 0x233E868
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, object>.Dispose
	|
	|-RVA: 0x233ED10 Offset: 0x233ED10 VA: 0x233ED10
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, byte>.Dispose
	|
	|-RVA: 0x233F1B0 Offset: 0x233F1B0 VA: 0x233F1B0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>.Dispose
	|
	|-RVA: 0x233F650 Offset: 0x233F650 VA: 0x233F650
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, object>.Dispose
	|
	|-RVA: 0x233FAF0 Offset: 0x233FAF0 VA: 0x233FAF0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, float>.Dispose
	|
	|-RVA: 0x233FF90 Offset: 0x233FF90 VA: 0x233FF90
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>.Dispose
	|
	|-RVA: 0x2340430 Offset: 0x2340430 VA: 0x2340430
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, object>.Dispose
	|
	|-RVA: 0x23408D0 Offset: 0x23408D0 VA: 0x23408D0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, float>.Dispose
	|
	|-RVA: 0x2340D70 Offset: 0x2340D70 VA: 0x2340D70
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>.Dispose
	|
	|-RVA: 0x2341218 Offset: 0x2341218 VA: 0x2341218
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, object>.Dispose
	|
	|-RVA: 0x23416C0 Offset: 0x23416C0 VA: 0x23416C0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, float>.Dispose
	|
	|-RVA: 0x2341B68 Offset: 0x2341B68 VA: 0x2341B68
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>.Dispose
	|
	|-RVA: 0x2342008 Offset: 0x2342008 VA: 0x2342008
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, object>.Dispose
	|
	|-RVA: 0x23424A8 Offset: 0x23424A8 VA: 0x23424A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, float>.Dispose
	|
	|-RVA: 0x24FE7A4 Offset: 0x24FE7A4 VA: 0x24FE7A4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.Dispose
	|
	|-RVA: 0x24FEC4C Offset: 0x24FEC4C VA: 0x24FEC4C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x24FF0F4 Offset: 0x24FF0F4 VA: 0x24FF0F4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x24FF59C Offset: 0x24FF59C VA: 0x24FF59C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, short>.Dispose
	|
	|-RVA: 0x24FFA44 Offset: 0x24FFA44 VA: 0x24FFA44
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Dispose
	|
	|-RVA: 0x24FFEEC Offset: 0x24FFEEC VA: 0x24FFEEC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Int32Enum>.Dispose
	|
	|-RVA: 0x2500394 Offset: 0x2500394 VA: 0x2500394
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, IntPtr>.Dispose
	|
	|-RVA: 0x250083C Offset: 0x250083C VA: 0x250083C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Dispose
	|
	|-RVA: 0x2500CE4 Offset: 0x2500CE4 VA: 0x2500CE4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.Dispose
	|
	|-RVA: 0x250118C Offset: 0x250118C VA: 0x250118C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Vector3>.Dispose
	|
	|-RVA: 0x2501638 Offset: 0x2501638 VA: 0x2501638
	|-Enumerable.WhereSelectEnumerableIterator<double, double>.Dispose
	|
	|-RVA: 0x2501ADC Offset: 0x2501ADC VA: 0x2501ADC
	|-Enumerable.WhereSelectEnumerableIterator<double, int>.Dispose
	|
	|-RVA: 0x2501F80 Offset: 0x2501F80 VA: 0x2501F80
	|-Enumerable.WhereSelectEnumerableIterator<double, float>.Dispose
	|
	|-RVA: 0x2502424 Offset: 0x2502424 VA: 0x2502424
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.Dispose
	|
	|-RVA: 0x25028C4 Offset: 0x25028C4 VA: 0x25028C4
	|-Enumerable.WhereSelectEnumerableIterator<int, KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x2502D64 Offset: 0x2502D64 VA: 0x2502D64
	|-Enumerable.WhereSelectEnumerableIterator<int, double>.Dispose
	|
	|-RVA: 0x2503204 Offset: 0x2503204 VA: 0x2503204
	|-Enumerable.WhereSelectEnumerableIterator<int, short>.Dispose
	|
	|-RVA: 0x25036A4 Offset: 0x25036A4 VA: 0x25036A4
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Dispose
	|
	|-RVA: 0x2503B44 Offset: 0x2503B44 VA: 0x2503B44
	|-Enumerable.WhereSelectEnumerableIterator<int, Int32Enum>.Dispose
	|
	|-RVA: 0x2503FE4 Offset: 0x2503FE4 VA: 0x2503FE4
	|-Enumerable.WhereSelectEnumerableIterator<int, IntPtr>.Dispose
	|
	|-RVA: 0x2504484 Offset: 0x2504484 VA: 0x2504484
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Dispose
	|
	|-RVA: 0x2504924 Offset: 0x2504924 VA: 0x2504924
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Dispose
	|
	|-RVA: 0x2504DC4 Offset: 0x2504DC4 VA: 0x2504DC4
	|-Enumerable.WhereSelectEnumerableIterator<int, Vector3>.Dispose
	|
	|-RVA: 0x2505268 Offset: 0x2505268 VA: 0x2505268
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, byte>.Dispose
	|
	|-RVA: 0x2505708 Offset: 0x2505708 VA: 0x2505708
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x2505BA8 Offset: 0x2505BA8 VA: 0x2505BA8
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, short>.Dispose
	|
	|-RVA: 0x2506048 Offset: 0x2506048 VA: 0x2506048
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, int>.Dispose
	|
	|-RVA: 0x25064E8 Offset: 0x25064E8 VA: 0x25064E8
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Int32Enum>.Dispose
	|
	|-RVA: 0x2506988 Offset: 0x2506988 VA: 0x2506988
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, IntPtr>.Dispose
	|
	|-RVA: 0x2506E28 Offset: 0x2506E28 VA: 0x2506E28
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Dispose
	|
	|-RVA: 0x25072C8 Offset: 0x25072C8 VA: 0x25072C8
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, float>.Dispose
	|
	|-RVA: 0x2507768 Offset: 0x2507768 VA: 0x2507768
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Vector3>.Dispose
	|
	|-RVA: 0x2507C0C Offset: 0x2507C0C VA: 0x2507C0C
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.Dispose
	|
	|-RVA: 0x25080AC Offset: 0x25080AC VA: 0x25080AC
	|-Enumerable.WhereSelectEnumerableIterator<object, KeyValuePair<short, object>>.Dispose
	|
	|-RVA: 0x250854C Offset: 0x250854C VA: 0x250854C
	|-Enumerable.WhereSelectEnumerableIterator<object, double>.Dispose
	|
	|-RVA: 0x25089EC Offset: 0x25089EC VA: 0x25089EC
	|-Enumerable.WhereSelectEnumerableIterator<object, short>.Dispose
	|
	|-RVA: 0x2508E8C Offset: 0x2508E8C VA: 0x2508E8C
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Dispose
	|
	|-RVA: 0x250932C Offset: 0x250932C VA: 0x250932C
	|-Enumerable.WhereSelectEnumerableIterator<object, Int32Enum>.Dispose
	|
	|-RVA: 0x25097CC Offset: 0x25097CC VA: 0x25097CC
	|-Enumerable.WhereSelectEnumerableIterator<object, IntPtr>.Dispose
	|
	|-RVA: 0x2509C6C Offset: 0x2509C6C VA: 0x2509C6C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Dispose
	|
	|-RVA: 0x250A10C Offset: 0x250A10C VA: 0x250A10C
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Dispose
	|
	|-RVA: 0x250A5AC Offset: 0x250A5AC VA: 0x250A5AC
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector3>.Dispose
	|
	|-RVA: 0x250AA50 Offset: 0x250AA50 VA: 0x250AA50
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector4>.Dispose
	|
	|-RVA: 0x250AEF4 Offset: 0x250AEF4 VA: 0x250AEF4
	|-Enumerable.WhereSelectEnumerableIterator<float, double>.Dispose
	|
	|-RVA: 0x250B398 Offset: 0x250B398 VA: 0x250B398
	|-Enumerable.WhereSelectEnumerableIterator<float, int>.Dispose
	|
	|-RVA: 0x250B83C Offset: 0x250B83C VA: 0x250B83C
	|-Enumerable.WhereSelectEnumerableIterator<float, object>.Dispose
	|
	|-RVA: 0x250BCE0 Offset: 0x250BCE0 VA: 0x250BCE0
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.Dispose
	|
	|-RVA: 0x250C184 Offset: 0x250C184 VA: 0x250C184
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Color>.Dispose
	|
	|-RVA: 0x250C67C Offset: 0x250C67C VA: 0x250C67C
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector3>.Dispose
	|
	|-RVA: 0x250CB74 Offset: 0x250CB74 VA: 0x250CB74
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector4>.Dispose
	|
	|-RVA: 0x250D06C Offset: 0x250D06C VA: 0x250D06C
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector3>.Dispose
	|
	|-RVA: 0x250D520 Offset: 0x250D520 VA: 0x250D520
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector4>.Dispose
	|
	|-RVA: 0x250D9D4 Offset: 0x250D9D4 VA: 0x250D9D4
	|-Enumerable.WhereSelectEnumerableIterator<Vector3, Vector4>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x233A820 Offset: 0x233A820 VA: 0x233A820
	|-Enumerable.WhereSelectEnumerableIterator<ButtonInfo, ButtonInfo>.MoveNext
	|
	|-RVA: 0x233ACC8 Offset: 0x233ACC8 VA: 0x233ACC8
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector3>.MoveNext
	|
	|-RVA: 0x233B190 Offset: 0x233B190 VA: 0x233B190
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector4>.MoveNext
	|
	|-RVA: 0x233B658 Offset: 0x233B658 VA: 0x233B658
	|-Enumerable.WhereSelectEnumerableIterator<bool, byte>.MoveNext
	|
	|-RVA: 0x233BAF8 Offset: 0x233BAF8 VA: 0x233BAF8
	|-Enumerable.WhereSelectEnumerableIterator<bool, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x233BF98 Offset: 0x233BF98 VA: 0x233BF98
	|-Enumerable.WhereSelectEnumerableIterator<bool, short>.MoveNext
	|
	|-RVA: 0x233C438 Offset: 0x233C438 VA: 0x233C438
	|-Enumerable.WhereSelectEnumerableIterator<bool, int>.MoveNext
	|
	|-RVA: 0x233C8D8 Offset: 0x233C8D8 VA: 0x233C8D8
	|-Enumerable.WhereSelectEnumerableIterator<bool, Int32Enum>.MoveNext
	|
	|-RVA: 0x233CD78 Offset: 0x233CD78 VA: 0x233CD78
	|-Enumerable.WhereSelectEnumerableIterator<bool, IntPtr>.MoveNext
	|
	|-RVA: 0x233D218 Offset: 0x233D218 VA: 0x233D218
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.MoveNext
	|
	|-RVA: 0x233D6B8 Offset: 0x233D6B8 VA: 0x233D6B8
	|-Enumerable.WhereSelectEnumerableIterator<bool, float>.MoveNext
	|
	|-RVA: 0x233DB58 Offset: 0x233DB58 VA: 0x233DB58
	|-Enumerable.WhereSelectEnumerableIterator<bool, Vector3>.MoveNext
	|
	|-RVA: 0x233DFFC Offset: 0x233DFFC VA: 0x233DFFC
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x233E4A4 Offset: 0x233E4A4 VA: 0x233E4A4
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, int>.MoveNext
	|
	|-RVA: 0x233E94C Offset: 0x233E94C VA: 0x233E94C
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, object>.MoveNext
	|
	|-RVA: 0x233EDF4 Offset: 0x233EDF4 VA: 0x233EDF4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, byte>.MoveNext
	|
	|-RVA: 0x233F294 Offset: 0x233F294 VA: 0x233F294
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>.MoveNext
	|
	|-RVA: 0x233F734 Offset: 0x233F734 VA: 0x233F734
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, object>.MoveNext
	|
	|-RVA: 0x233FBD4 Offset: 0x233FBD4 VA: 0x233FBD4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, float>.MoveNext
	|
	|-RVA: 0x2340074 Offset: 0x2340074 VA: 0x2340074
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>.MoveNext
	|
	|-RVA: 0x2340514 Offset: 0x2340514 VA: 0x2340514
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, object>.MoveNext
	|
	|-RVA: 0x23409B4 Offset: 0x23409B4 VA: 0x23409B4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, float>.MoveNext
	|
	|-RVA: 0x2340E54 Offset: 0x2340E54 VA: 0x2340E54
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>.MoveNext
	|
	|-RVA: 0x23412FC Offset: 0x23412FC VA: 0x23412FC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, object>.MoveNext
	|
	|-RVA: 0x23417A4 Offset: 0x23417A4 VA: 0x23417A4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, float>.MoveNext
	|
	|-RVA: 0x2341C4C Offset: 0x2341C4C VA: 0x2341C4C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>.MoveNext
	|
	|-RVA: 0x23420EC Offset: 0x23420EC VA: 0x23420EC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, object>.MoveNext
	|
	|-RVA: 0x234258C Offset: 0x234258C VA: 0x234258C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, float>.MoveNext
	|
	|-RVA: 0x24FE888 Offset: 0x24FE888 VA: 0x24FE888
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.MoveNext
	|
	|-RVA: 0x24FED30 Offset: 0x24FED30 VA: 0x24FED30
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x24FF1D8 Offset: 0x24FF1D8 VA: 0x24FF1D8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x24FF680 Offset: 0x24FF680 VA: 0x24FF680
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, short>.MoveNext
	|
	|-RVA: 0x24FFB28 Offset: 0x24FFB28 VA: 0x24FFB28
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.MoveNext
	|
	|-RVA: 0x24FFFD0 Offset: 0x24FFFD0 VA: 0x24FFFD0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Int32Enum>.MoveNext
	|
	|-RVA: 0x2500478 Offset: 0x2500478 VA: 0x2500478
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, IntPtr>.MoveNext
	|
	|-RVA: 0x2500920 Offset: 0x2500920 VA: 0x2500920
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0x2500DC8 Offset: 0x2500DC8 VA: 0x2500DC8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.MoveNext
	|
	|-RVA: 0x2501270 Offset: 0x2501270 VA: 0x2501270
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Vector3>.MoveNext
	|
	|-RVA: 0x250171C Offset: 0x250171C VA: 0x250171C
	|-Enumerable.WhereSelectEnumerableIterator<double, double>.MoveNext
	|
	|-RVA: 0x2501BC0 Offset: 0x2501BC0 VA: 0x2501BC0
	|-Enumerable.WhereSelectEnumerableIterator<double, int>.MoveNext
	|
	|-RVA: 0x2502064 Offset: 0x2502064 VA: 0x2502064
	|-Enumerable.WhereSelectEnumerableIterator<double, float>.MoveNext
	|
	|-RVA: 0x2502508 Offset: 0x2502508 VA: 0x2502508
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.MoveNext
	|
	|-RVA: 0x25029A8 Offset: 0x25029A8 VA: 0x25029A8
	|-Enumerable.WhereSelectEnumerableIterator<int, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2502E48 Offset: 0x2502E48 VA: 0x2502E48
	|-Enumerable.WhereSelectEnumerableIterator<int, double>.MoveNext
	|
	|-RVA: 0x25032E8 Offset: 0x25032E8 VA: 0x25032E8
	|-Enumerable.WhereSelectEnumerableIterator<int, short>.MoveNext
	|
	|-RVA: 0x2503788 Offset: 0x2503788 VA: 0x2503788
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.MoveNext
	|
	|-RVA: 0x2503C28 Offset: 0x2503C28 VA: 0x2503C28
	|-Enumerable.WhereSelectEnumerableIterator<int, Int32Enum>.MoveNext
	|
	|-RVA: 0x25040C8 Offset: 0x25040C8 VA: 0x25040C8
	|-Enumerable.WhereSelectEnumerableIterator<int, IntPtr>.MoveNext
	|
	|-RVA: 0x2504568 Offset: 0x2504568 VA: 0x2504568
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.MoveNext
	|
	|-RVA: 0x2504A08 Offset: 0x2504A08 VA: 0x2504A08
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.MoveNext
	|
	|-RVA: 0x2504EA8 Offset: 0x2504EA8 VA: 0x2504EA8
	|-Enumerable.WhereSelectEnumerableIterator<int, Vector3>.MoveNext
	|
	|-RVA: 0x250534C Offset: 0x250534C VA: 0x250534C
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, byte>.MoveNext
	|
	|-RVA: 0x25057EC Offset: 0x25057EC VA: 0x25057EC
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2505C8C Offset: 0x2505C8C VA: 0x2505C8C
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, short>.MoveNext
	|
	|-RVA: 0x250612C Offset: 0x250612C VA: 0x250612C
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, int>.MoveNext
	|
	|-RVA: 0x25065CC Offset: 0x25065CC VA: 0x25065CC
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Int32Enum>.MoveNext
	|
	|-RVA: 0x2506A6C Offset: 0x2506A6C VA: 0x2506A6C
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, IntPtr>.MoveNext
	|
	|-RVA: 0x2506F0C Offset: 0x2506F0C VA: 0x2506F0C
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.MoveNext
	|
	|-RVA: 0x25073AC Offset: 0x25073AC VA: 0x25073AC
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, float>.MoveNext
	|
	|-RVA: 0x250784C Offset: 0x250784C VA: 0x250784C
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Vector3>.MoveNext
	|
	|-RVA: 0x2507CF0 Offset: 0x2507CF0 VA: 0x2507CF0
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.MoveNext
	|
	|-RVA: 0x2508190 Offset: 0x2508190 VA: 0x2508190
	|-Enumerable.WhereSelectEnumerableIterator<object, KeyValuePair<short, object>>.MoveNext
	|
	|-RVA: 0x2508630 Offset: 0x2508630 VA: 0x2508630
	|-Enumerable.WhereSelectEnumerableIterator<object, double>.MoveNext
	|
	|-RVA: 0x2508AD0 Offset: 0x2508AD0 VA: 0x2508AD0
	|-Enumerable.WhereSelectEnumerableIterator<object, short>.MoveNext
	|
	|-RVA: 0x2508F70 Offset: 0x2508F70 VA: 0x2508F70
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.MoveNext
	|
	|-RVA: 0x2509410 Offset: 0x2509410 VA: 0x2509410
	|-Enumerable.WhereSelectEnumerableIterator<object, Int32Enum>.MoveNext
	|
	|-RVA: 0x25098B0 Offset: 0x25098B0 VA: 0x25098B0
	|-Enumerable.WhereSelectEnumerableIterator<object, IntPtr>.MoveNext
	|
	|-RVA: 0x2509D50 Offset: 0x2509D50 VA: 0x2509D50
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.MoveNext
	|
	|-RVA: 0x250A1F0 Offset: 0x250A1F0 VA: 0x250A1F0
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.MoveNext
	|
	|-RVA: 0x250A690 Offset: 0x250A690 VA: 0x250A690
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector3>.MoveNext
	|
	|-RVA: 0x250AB34 Offset: 0x250AB34 VA: 0x250AB34
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector4>.MoveNext
	|
	|-RVA: 0x250AFD8 Offset: 0x250AFD8 VA: 0x250AFD8
	|-Enumerable.WhereSelectEnumerableIterator<float, double>.MoveNext
	|
	|-RVA: 0x250B47C Offset: 0x250B47C VA: 0x250B47C
	|-Enumerable.WhereSelectEnumerableIterator<float, int>.MoveNext
	|
	|-RVA: 0x250B920 Offset: 0x250B920 VA: 0x250B920
	|-Enumerable.WhereSelectEnumerableIterator<float, object>.MoveNext
	|
	|-RVA: 0x250BDC4 Offset: 0x250BDC4 VA: 0x250BDC4
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.MoveNext
	|
	|-RVA: 0x250C268 Offset: 0x250C268 VA: 0x250C268
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Color>.MoveNext
	|
	|-RVA: 0x250C760 Offset: 0x250C760 VA: 0x250C760
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector3>.MoveNext
	|
	|-RVA: 0x250CC58 Offset: 0x250CC58 VA: 0x250CC58
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector4>.MoveNext
	|
	|-RVA: 0x250D150 Offset: 0x250D150 VA: 0x250D150
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector3>.MoveNext
	|
	|-RVA: 0x250D604 Offset: 0x250D604 VA: 0x250D604
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector4>.MoveNext
	|
	|-RVA: 0x250DAB8 Offset: 0x250DAB8 VA: 0x250DAB8
	|-Enumerable.WhereSelectEnumerableIterator<Vector3, Vector4>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18E2440 Offset: 0x18E2440 VA: 0x18E2440
	|-Enumerable.WhereSelectEnumerableIterator<ButtonInfo, ButtonInfo>.Select<ButtonInfo>
	|
	|-RVA: 0x18E24CC Offset: 0x18E24CC VA: 0x18E24CC
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E2558 Offset: 0x18E2558 VA: 0x18E2558
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<byte>
	|
	|-RVA: 0x18E25E4 Offset: 0x18E25E4 VA: 0x18E25E4
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E2670 Offset: 0x18E2670 VA: 0x18E2670
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<short>
	|
	|-RVA: 0x18E26FC Offset: 0x18E26FC VA: 0x18E26FC
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<int>
	|
	|-RVA: 0x18E2788 Offset: 0x18E2788 VA: 0x18E2788
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E2814 Offset: 0x18E2814 VA: 0x18E2814
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<IntPtr>
	|
	|-RVA: 0x18E28A0 Offset: 0x18E28A0 VA: 0x18E28A0
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<object>
	|
	|-RVA: 0x18E292C Offset: 0x18E292C VA: 0x18E292C
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<float>
	|
	|-RVA: 0x18E29B8 Offset: 0x18E29B8 VA: 0x18E29B8
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Select<Vector3>
	|
	|-RVA: 0x18E2A44 Offset: 0x18E2A44 VA: 0x18E2A44
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E2AD0 Offset: 0x18E2AD0 VA: 0x18E2AD0
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E2B5C Offset: 0x18E2B5C VA: 0x18E2B5C
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E2BE8 Offset: 0x18E2BE8 VA: 0x18E2BE8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>.Select<int>
	|
	|-RVA: 0x18E2C74 Offset: 0x18E2C74 VA: 0x18E2C74
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>.Select<object>
	|
	|-RVA: 0x18E2D00 Offset: 0x18E2D00 VA: 0x18E2D00
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>.Select<float>
	|
	|-RVA: 0x18E2D8C Offset: 0x18E2D8C VA: 0x18E2D8C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>.Select<int>
	|
	|-RVA: 0x18E2E18 Offset: 0x18E2E18 VA: 0x18E2E18
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>.Select<object>
	|
	|-RVA: 0x18E2EA4 Offset: 0x18E2EA4 VA: 0x18E2EA4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>.Select<float>
	|
	|-RVA: 0x18E2F30 Offset: 0x18E2F30 VA: 0x18E2F30
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>.Select<int>
	|
	|-RVA: 0x18E2FBC Offset: 0x18E2FBC VA: 0x18E2FBC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>.Select<object>
	|
	|-RVA: 0x18E3048 Offset: 0x18E3048 VA: 0x18E3048
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>.Select<float>
	|
	|-RVA: 0x18E30D4 Offset: 0x18E30D4 VA: 0x18E30D4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>.Select<int>
	|
	|-RVA: 0x18E3160 Offset: 0x18E3160 VA: 0x18E3160
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>.Select<object>
	|
	|-RVA: 0x18E31EC Offset: 0x18E31EC VA: 0x18E31EC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>.Select<float>
	|
	|-RVA: 0x18E3278 Offset: 0x18E3278 VA: 0x18E3278
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<KeyValuePair<object, object>>
	|
	|-RVA: 0x18E3304 Offset: 0x18E3304 VA: 0x18E3304
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<int>
	|
	|-RVA: 0x18E3390 Offset: 0x18E3390 VA: 0x18E3390
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x18E341C Offset: 0x18E341C VA: 0x18E341C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Select<int>
	|
	|-RVA: 0x18E34A8 Offset: 0x18E34A8 VA: 0x18E34A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Select<object>
	|
	|-RVA: 0x18E3534 Offset: 0x18E3534 VA: 0x18E3534
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Select<float>
	|
	|-RVA: 0x18E35C0 Offset: 0x18E35C0 VA: 0x18E35C0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<byte>
	|
	|-RVA: 0x18E364C Offset: 0x18E364C VA: 0x18E364C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E36D8 Offset: 0x18E36D8 VA: 0x18E36D8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<short>
	|
	|-RVA: 0x18E3764 Offset: 0x18E3764 VA: 0x18E3764
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<int>
	|
	|-RVA: 0x18E37F0 Offset: 0x18E37F0 VA: 0x18E37F0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E387C Offset: 0x18E387C VA: 0x18E387C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<IntPtr>
	|
	|-RVA: 0x18E3908 Offset: 0x18E3908 VA: 0x18E3908
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<object>
	|
	|-RVA: 0x18E3994 Offset: 0x18E3994 VA: 0x18E3994
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<float>
	|
	|-RVA: 0x18E3A20 Offset: 0x18E3A20 VA: 0x18E3A20
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<Vector3>
	|
	|-RVA: 0x18E3AAC Offset: 0x18E3AAC VA: 0x18E3AAC
	|-Enumerable.WhereSelectEnumerableIterator<double, double>.Select<double>
	|
	|-RVA: 0x18E3B38 Offset: 0x18E3B38 VA: 0x18E3B38
	|-Enumerable.WhereSelectEnumerableIterator<double, double>.Select<float>
	|
	|-RVA: 0x18E3BC4 Offset: 0x18E3BC4 VA: 0x18E3BC4
	|-Enumerable.WhereSelectEnumerableIterator<double, float>.Select<double>
	|
	|-RVA: 0x18E3C50 Offset: 0x18E3C50 VA: 0x18E3C50
	|-Enumerable.WhereSelectEnumerableIterator<double, float>.Select<int>
	|
	|-RVA: 0x18E3CDC Offset: 0x18E3CDC VA: 0x18E3CDC
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Select<int>
	|
	|-RVA: 0x18E3D68 Offset: 0x18E3D68 VA: 0x18E3D68
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Select<object>
	|
	|-RVA: 0x18E3DF4 Offset: 0x18E3DF4 VA: 0x18E3DF4
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Select<float>
	|
	|-RVA: 0x18E3E80 Offset: 0x18E3E80 VA: 0x18E3E80
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<byte>
	|
	|-RVA: 0x18E3F0C Offset: 0x18E3F0C VA: 0x18E3F0C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E3F98 Offset: 0x18E3F98 VA: 0x18E3F98
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<short>
	|
	|-RVA: 0x18E4024 Offset: 0x18E4024 VA: 0x18E4024
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<int>
	|
	|-RVA: 0x18E40B0 Offset: 0x18E40B0 VA: 0x18E40B0
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E413C Offset: 0x18E413C VA: 0x18E413C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<IntPtr>
	|
	|-RVA: 0x18E41C8 Offset: 0x18E41C8 VA: 0x18E41C8
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<object>
	|
	|-RVA: 0x18E4254 Offset: 0x18E4254 VA: 0x18E4254
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<float>
	|
	|-RVA: 0x18E42E0 Offset: 0x18E42E0 VA: 0x18E42E0
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<Vector3>
	|
	|-RVA: 0x18E436C Offset: 0x18E436C VA: 0x18E436C
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Select<double>
	|
	|-RVA: 0x18E43F8 Offset: 0x18E43F8 VA: 0x18E43F8
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Select<int>
	|
	|-RVA: 0x18E4484 Offset: 0x18E4484 VA: 0x18E4484
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<byte>
	|
	|-RVA: 0x18E4510 Offset: 0x18E4510 VA: 0x18E4510
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E459C Offset: 0x18E459C VA: 0x18E459C
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<short>
	|
	|-RVA: 0x18E4628 Offset: 0x18E4628 VA: 0x18E4628
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<int>
	|
	|-RVA: 0x18E46B4 Offset: 0x18E46B4 VA: 0x18E46B4
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E4740 Offset: 0x18E4740 VA: 0x18E4740
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<IntPtr>
	|
	|-RVA: 0x18E47CC Offset: 0x18E47CC VA: 0x18E47CC
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<object>
	|
	|-RVA: 0x18E4858 Offset: 0x18E4858 VA: 0x18E4858
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<float>
	|
	|-RVA: 0x18E48E4 Offset: 0x18E48E4 VA: 0x18E48E4
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Select<Vector3>
	|
	|-RVA: 0x18E4970 Offset: 0x18E4970 VA: 0x18E4970
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Select<int>
	|
	|-RVA: 0x18E49FC Offset: 0x18E49FC VA: 0x18E49FC
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Select<object>
	|
	|-RVA: 0x18E4A88 Offset: 0x18E4A88 VA: 0x18E4A88
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Select<float>
	|
	|-RVA: 0x18E4B14 Offset: 0x18E4B14 VA: 0x18E4B14
	|-Enumerable.WhereSelectEnumerableIterator<object, IntPtr>.Select<object>
	|
	|-RVA: 0x18E4BA0 Offset: 0x18E4BA0 VA: 0x18E4BA0
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<byte>
	|
	|-RVA: 0x18E4C2C Offset: 0x18E4C2C VA: 0x18E4C2C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<KeyValuePair<short, object>>
	|
	|-RVA: 0x18E4CB8 Offset: 0x18E4CB8 VA: 0x18E4CB8
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<short>
	|
	|-RVA: 0x18E4D44 Offset: 0x18E4D44 VA: 0x18E4D44
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<int>
	|
	|-RVA: 0x18E4DD0 Offset: 0x18E4DD0 VA: 0x18E4DD0
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<Int32Enum>
	|
	|-RVA: 0x18E4E5C Offset: 0x18E4E5C VA: 0x18E4E5C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<IntPtr>
	|
	|-RVA: 0x18E4EE8 Offset: 0x18E4EE8 VA: 0x18E4EE8
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<object>
	|
	|-RVA: 0x18E4F74 Offset: 0x18E4F74 VA: 0x18E4F74
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<float>
	|
	|-RVA: 0x18E5000 Offset: 0x18E5000 VA: 0x18E5000
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<Vector3>
	|
	|-RVA: 0x18E508C Offset: 0x18E508C VA: 0x18E508C
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Select<double>
	|
	|-RVA: 0x18E5118 Offset: 0x18E5118 VA: 0x18E5118
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Select<int>
	|
	|-RVA: 0x18E51A4 Offset: 0x18E51A4 VA: 0x18E51A4
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E5230 Offset: 0x18E5230 VA: 0x18E5230
	|-Enumerable.WhereSelectEnumerableIterator<float, double>.Select<double>
	|
	|-RVA: 0x18E52BC Offset: 0x18E52BC VA: 0x18E52BC
	|-Enumerable.WhereSelectEnumerableIterator<float, double>.Select<float>
	|
	|-RVA: 0x18E5348 Offset: 0x18E5348 VA: 0x18E5348
	|-Enumerable.WhereSelectEnumerableIterator<float, int>.Select<int>
	|
	|-RVA: 0x18E53D4 Offset: 0x18E53D4 VA: 0x18E53D4
	|-Enumerable.WhereSelectEnumerableIterator<float, int>.Select<object>
	|
	|-RVA: 0x18E5460 Offset: 0x18E5460 VA: 0x18E5460
	|-Enumerable.WhereSelectEnumerableIterator<float, int>.Select<float>
	|
	|-RVA: 0x18E54EC Offset: 0x18E54EC VA: 0x18E54EC
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector3>.Select<Vector4>
	|
	|-RVA: 0x18E5578 Offset: 0x18E5578 VA: 0x18E5578
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector3>.Select<Vector4>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x233AA9C Offset: 0x233AA9C VA: 0x233AA9C
	|-Enumerable.WhereSelectEnumerableIterator<ButtonInfo, ButtonInfo>.Where
	|
	|-RVA: 0x233AF64 Offset: 0x233AF64 VA: 0x233AF64
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector3>.Where
	|
	|-RVA: 0x233B42C Offset: 0x233B42C VA: 0x233B42C
	|-Enumerable.WhereSelectEnumerableIterator<DoubleVector3, Vector4>.Where
	|
	|-RVA: 0x233B8CC Offset: 0x233B8CC VA: 0x233B8CC
	|-Enumerable.WhereSelectEnumerableIterator<bool, byte>.Where
	|
	|-RVA: 0x233BD6C Offset: 0x233BD6C VA: 0x233BD6C
	|-Enumerable.WhereSelectEnumerableIterator<bool, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x233C20C Offset: 0x233C20C VA: 0x233C20C
	|-Enumerable.WhereSelectEnumerableIterator<bool, short>.Where
	|
	|-RVA: 0x233C6AC Offset: 0x233C6AC VA: 0x233C6AC
	|-Enumerable.WhereSelectEnumerableIterator<bool, int>.Where
	|
	|-RVA: 0x233CB4C Offset: 0x233CB4C VA: 0x233CB4C
	|-Enumerable.WhereSelectEnumerableIterator<bool, Int32Enum>.Where
	|
	|-RVA: 0x233CFEC Offset: 0x233CFEC VA: 0x233CFEC
	|-Enumerable.WhereSelectEnumerableIterator<bool, IntPtr>.Where
	|
	|-RVA: 0x233D48C Offset: 0x233D48C VA: 0x233D48C
	|-Enumerable.WhereSelectEnumerableIterator<bool, object>.Where
	|
	|-RVA: 0x233D92C Offset: 0x233D92C VA: 0x233D92C
	|-Enumerable.WhereSelectEnumerableIterator<bool, float>.Where
	|
	|-RVA: 0x233DDD0 Offset: 0x233DDD0 VA: 0x233DDD0
	|-Enumerable.WhereSelectEnumerableIterator<bool, Vector3>.Where
	|
	|-RVA: 0x233E278 Offset: 0x233E278 VA: 0x233E278
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x233E720 Offset: 0x233E720 VA: 0x233E720
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, int>.Where
	|
	|-RVA: 0x233EBC8 Offset: 0x233EBC8 VA: 0x233EBC8
	|-Enumerable.WhereSelectEnumerableIterator<DictionaryEntry, object>.Where
	|
	|-RVA: 0x233F068 Offset: 0x233F068 VA: 0x233F068
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, byte>.Where
	|
	|-RVA: 0x233F508 Offset: 0x233F508 VA: 0x233F508
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, int>.Where
	|
	|-RVA: 0x233F9A8 Offset: 0x233F9A8 VA: 0x233F9A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, object>.Where
	|
	|-RVA: 0x233FE48 Offset: 0x233FE48 VA: 0x233FE48
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, byte>, float>.Where
	|
	|-RVA: 0x23402E8 Offset: 0x23402E8 VA: 0x23402E8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, int>.Where
	|
	|-RVA: 0x2340788 Offset: 0x2340788 VA: 0x2340788
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, object>.Where
	|
	|-RVA: 0x2340C28 Offset: 0x2340C28 VA: 0x2340C28
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, int>, float>.Where
	|
	|-RVA: 0x23410D0 Offset: 0x23410D0 VA: 0x23410D0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, int>.Where
	|
	|-RVA: 0x2341578 Offset: 0x2341578 VA: 0x2341578
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, object>.Where
	|
	|-RVA: 0x2341A20 Offset: 0x2341A20 VA: 0x2341A20
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, object>, float>.Where
	|
	|-RVA: 0x2341EC0 Offset: 0x2341EC0 VA: 0x2341EC0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, int>.Where
	|
	|-RVA: 0x2342360 Offset: 0x2342360 VA: 0x2342360
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, object>.Where
	|
	|-RVA: 0x2342800 Offset: 0x2342800 VA: 0x2342800
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<int, float>, float>.Where
	|
	|-RVA: 0x24FEB04 Offset: 0x24FEB04 VA: 0x24FEB04
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.Where
	|
	|-RVA: 0x24FEFAC Offset: 0x24FEFAC VA: 0x24FEFAC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x24FF454 Offset: 0x24FF454 VA: 0x24FF454
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x24FF8FC Offset: 0x24FF8FC VA: 0x24FF8FC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, short>.Where
	|
	|-RVA: 0x24FFDA4 Offset: 0x24FFDA4 VA: 0x24FFDA4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Where
	|
	|-RVA: 0x250024C Offset: 0x250024C VA: 0x250024C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Int32Enum>.Where
	|
	|-RVA: 0x25006F4 Offset: 0x25006F4 VA: 0x25006F4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, IntPtr>.Where
	|
	|-RVA: 0x2500B9C Offset: 0x2500B9C VA: 0x2500B9C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Where
	|
	|-RVA: 0x2501044 Offset: 0x2501044 VA: 0x2501044
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.Where
	|
	|-RVA: 0x25014F0 Offset: 0x25014F0 VA: 0x25014F0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, Vector3>.Where
	|
	|-RVA: 0x2501994 Offset: 0x2501994 VA: 0x2501994
	|-Enumerable.WhereSelectEnumerableIterator<double, double>.Where
	|
	|-RVA: 0x2501E38 Offset: 0x2501E38 VA: 0x2501E38
	|-Enumerable.WhereSelectEnumerableIterator<double, int>.Where
	|
	|-RVA: 0x25022DC Offset: 0x25022DC VA: 0x25022DC
	|-Enumerable.WhereSelectEnumerableIterator<double, float>.Where
	|
	|-RVA: 0x250277C Offset: 0x250277C VA: 0x250277C
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.Where
	|
	|-RVA: 0x2502C1C Offset: 0x2502C1C VA: 0x2502C1C
	|-Enumerable.WhereSelectEnumerableIterator<int, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x25030BC Offset: 0x25030BC VA: 0x25030BC
	|-Enumerable.WhereSelectEnumerableIterator<int, double>.Where
	|
	|-RVA: 0x250355C Offset: 0x250355C VA: 0x250355C
	|-Enumerable.WhereSelectEnumerableIterator<int, short>.Where
	|
	|-RVA: 0x25039FC Offset: 0x25039FC VA: 0x25039FC
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Where
	|
	|-RVA: 0x2503E9C Offset: 0x2503E9C VA: 0x2503E9C
	|-Enumerable.WhereSelectEnumerableIterator<int, Int32Enum>.Where
	|
	|-RVA: 0x250433C Offset: 0x250433C VA: 0x250433C
	|-Enumerable.WhereSelectEnumerableIterator<int, IntPtr>.Where
	|
	|-RVA: 0x25047DC Offset: 0x25047DC VA: 0x25047DC
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Where
	|
	|-RVA: 0x2504C7C Offset: 0x2504C7C VA: 0x2504C7C
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Where
	|
	|-RVA: 0x2505120 Offset: 0x2505120 VA: 0x2505120
	|-Enumerable.WhereSelectEnumerableIterator<int, Vector3>.Where
	|
	|-RVA: 0x25055C0 Offset: 0x25055C0 VA: 0x25055C0
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, byte>.Where
	|
	|-RVA: 0x2505A60 Offset: 0x2505A60 VA: 0x2505A60
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x2505F00 Offset: 0x2505F00 VA: 0x2505F00
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, short>.Where
	|
	|-RVA: 0x25063A0 Offset: 0x25063A0 VA: 0x25063A0
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, int>.Where
	|
	|-RVA: 0x2506840 Offset: 0x2506840 VA: 0x2506840
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Int32Enum>.Where
	|
	|-RVA: 0x2506CE0 Offset: 0x2506CE0 VA: 0x2506CE0
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, IntPtr>.Where
	|
	|-RVA: 0x2507180 Offset: 0x2507180 VA: 0x2507180
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, object>.Where
	|
	|-RVA: 0x2507620 Offset: 0x2507620 VA: 0x2507620
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, float>.Where
	|
	|-RVA: 0x2507AC4 Offset: 0x2507AC4 VA: 0x2507AC4
	|-Enumerable.WhereSelectEnumerableIterator<IntPtr, Vector3>.Where
	|
	|-RVA: 0x2507F64 Offset: 0x2507F64 VA: 0x2507F64
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.Where
	|
	|-RVA: 0x2508404 Offset: 0x2508404 VA: 0x2508404
	|-Enumerable.WhereSelectEnumerableIterator<object, KeyValuePair<short, object>>.Where
	|
	|-RVA: 0x25088A4 Offset: 0x25088A4 VA: 0x25088A4
	|-Enumerable.WhereSelectEnumerableIterator<object, double>.Where
	|
	|-RVA: 0x2508D44 Offset: 0x2508D44 VA: 0x2508D44
	|-Enumerable.WhereSelectEnumerableIterator<object, short>.Where
	|
	|-RVA: 0x25091E4 Offset: 0x25091E4 VA: 0x25091E4
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Where
	|
	|-RVA: 0x2509684 Offset: 0x2509684 VA: 0x2509684
	|-Enumerable.WhereSelectEnumerableIterator<object, Int32Enum>.Where
	|
	|-RVA: 0x2509B24 Offset: 0x2509B24 VA: 0x2509B24
	|-Enumerable.WhereSelectEnumerableIterator<object, IntPtr>.Where
	|
	|-RVA: 0x2509FC4 Offset: 0x2509FC4 VA: 0x2509FC4
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Where
	|
	|-RVA: 0x250A464 Offset: 0x250A464 VA: 0x250A464
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Where
	|
	|-RVA: 0x250A908 Offset: 0x250A908 VA: 0x250A908
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector3>.Where
	|
	|-RVA: 0x250ADAC Offset: 0x250ADAC VA: 0x250ADAC
	|-Enumerable.WhereSelectEnumerableIterator<object, Vector4>.Where
	|
	|-RVA: 0x250B250 Offset: 0x250B250 VA: 0x250B250
	|-Enumerable.WhereSelectEnumerableIterator<float, double>.Where
	|
	|-RVA: 0x250B6F4 Offset: 0x250B6F4 VA: 0x250B6F4
	|-Enumerable.WhereSelectEnumerableIterator<float, int>.Where
	|
	|-RVA: 0x250BB98 Offset: 0x250BB98 VA: 0x250BB98
	|-Enumerable.WhereSelectEnumerableIterator<float, object>.Where
	|
	|-RVA: 0x250C03C Offset: 0x250C03C VA: 0x250C03C
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.Where
	|
	|-RVA: 0x250C534 Offset: 0x250C534 VA: 0x250C534
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Color>.Where
	|
	|-RVA: 0x250CA2C Offset: 0x250CA2C VA: 0x250CA2C
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector3>.Where
	|
	|-RVA: 0x250CF24 Offset: 0x250CF24 VA: 0x250CF24
	|-Enumerable.WhereSelectEnumerableIterator<ContourVertex, Vector4>.Where
	|
	|-RVA: 0x250D3D8 Offset: 0x250D3D8 VA: 0x250D3D8
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector3>.Where
	|
	|-RVA: 0x250D88C Offset: 0x250D88C VA: 0x250D88C
	|-Enumerable.WhereSelectEnumerableIterator<Vector2, Vector4>.Where
	|
	|-RVA: 0x250DD54 Offset: 0x250DD54 VA: 0x250DD54
	|-Enumerable.WhereSelectEnumerableIterator<Vector3, Vector4>.Where
	*/
}

// Namespace: 
