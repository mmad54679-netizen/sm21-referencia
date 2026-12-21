// namespace: (global)
// kind: class
// source: dump.cs lines 241411-241733

private sealed class OrderedEnumerable.<GetEnumerator>d__1<TElement> : IEnumerator<TElement>, IDisposable, IEnumerator // TypeDefIndex: 3127
{
	// Fields
	private int <>1__state; // 0x0
	private TElement <>2__current; // 0x0
	public OrderedEnumerable<TElement> <>4__this; // 0x0
	private Buffer<TElement> <buffer>5__1; // 0x0
	private int[] <map>5__2; // 0x0
	private int <i>5__3; // 0x0

	// Properties
	private TElement System.Collections.Generic.IEnumerator<TElement>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDA7E84 Offset: 0xDA7E84 VA: 0xDA7E84
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2178B54 Offset: 0x2178B54 VA: 0x2178B54
	|-OrderedEnumerable.<GetEnumerator>d__1<CupTeamsInfo>..ctor
	|
	|-RVA: 0x2178DA8 Offset: 0x2178DA8 VA: 0x2178DA8
	|-OrderedEnumerable.<GetEnumerator>d__1<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x2178FE4 Offset: 0x2178FE4 VA: 0x2178FE4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<DateTime, int>>..ctor
	|
	|-RVA: 0x217922C Offset: 0x217922C VA: 0x217922C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, double>>..ctor
	|
	|-RVA: 0x2179474 Offset: 0x2179474 VA: 0x2179474
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, short>>..ctor
	|
	|-RVA: 0x21796AC Offset: 0x21796AC VA: 0x21796AC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, float>>..ctor
	|
	|-RVA: 0x21798E8 Offset: 0x21798E8 VA: 0x21798E8
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x2179B24 Offset: 0x2179B24 VA: 0x2179B24
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, double>>..ctor
	|
	|-RVA: 0x2179D6C Offset: 0x2179D6C VA: 0x2179D6C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x2179FA8 Offset: 0x2179FA8 VA: 0x2179FA8
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x217A1F0 Offset: 0x217A1F0 VA: 0x217A1F0
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x217A42C Offset: 0x217A42C VA: 0x217A42C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<Int32Enum, object>>..ctor
	|
	|-RVA: 0x217A674 Offset: 0x217A674 VA: 0x217A674
	|-OrderedEnumerable.<GetEnumerator>d__1<short>..ctor
	|
	|-RVA: 0x217A8B0 Offset: 0x217A8B0 VA: 0x217A8B0
	|-OrderedEnumerable.<GetEnumerator>d__1<int>..ctor
	|
	|-RVA: 0x217AAE8 Offset: 0x217AAE8 VA: 0x217AAE8
	|-OrderedEnumerable.<GetEnumerator>d__1<object>..ctor
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7E94 Offset: 0xDA7E94 VA: 0xDA7E94
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2178B88 Offset: 0x2178B88 VA: 0x2178B88
	|-OrderedEnumerable.<GetEnumerator>d__1<CupTeamsInfo>.System.IDisposable.Dispose
	|
	|-RVA: 0x2178DDC Offset: 0x2178DDC VA: 0x2178DDC
	|-OrderedEnumerable.<GetEnumerator>d__1<LeagueWeekNumInfo>.System.IDisposable.Dispose
	|
	|-RVA: 0x2179018 Offset: 0x2179018 VA: 0x2179018
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<DateTime, int>>.System.IDisposable.Dispose
	|
	|-RVA: 0x2179260 Offset: 0x2179260 VA: 0x2179260
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, double>>.System.IDisposable.Dispose
	|
	|-RVA: 0x21794A8 Offset: 0x21794A8 VA: 0x21794A8
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, short>>.System.IDisposable.Dispose
	|
	|-RVA: 0x21796E0 Offset: 0x21796E0 VA: 0x21796E0
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, float>>.System.IDisposable.Dispose
	|
	|-RVA: 0x217991C Offset: 0x217991C VA: 0x217991C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, byte>>.System.IDisposable.Dispose
	|
	|-RVA: 0x2179B58 Offset: 0x2179B58 VA: 0x2179B58
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, double>>.System.IDisposable.Dispose
	|
	|-RVA: 0x2179DA0 Offset: 0x2179DA0 VA: 0x2179DA0
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, int>>.System.IDisposable.Dispose
	|
	|-RVA: 0x2179FDC Offset: 0x2179FDC VA: 0x2179FDC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x217A224 Offset: 0x217A224 VA: 0x217A224
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, float>>.System.IDisposable.Dispose
	|
	|-RVA: 0x217A460 Offset: 0x217A460 VA: 0x217A460
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<Int32Enum, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x217A6A8 Offset: 0x217A6A8 VA: 0x217A6A8
	|-OrderedEnumerable.<GetEnumerator>d__1<short>.System.IDisposable.Dispose
	|
	|-RVA: 0x217A8E4 Offset: 0x217A8E4 VA: 0x217A8E4
	|-OrderedEnumerable.<GetEnumerator>d__1<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x217AB1C Offset: 0x217AB1C VA: 0x217AB1C
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2178B8C Offset: 0x2178B8C VA: 0x2178B8C
	|-OrderedEnumerable.<GetEnumerator>d__1<CupTeamsInfo>.MoveNext
	|
	|-RVA: 0x2178DE0 Offset: 0x2178DE0 VA: 0x2178DE0
	|-OrderedEnumerable.<GetEnumerator>d__1<LeagueWeekNumInfo>.MoveNext
	|
	|-RVA: 0x217901C Offset: 0x217901C VA: 0x217901C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<DateTime, int>>.MoveNext
	|
	|-RVA: 0x2179264 Offset: 0x2179264 VA: 0x2179264
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, double>>.MoveNext
	|
	|-RVA: 0x21794AC Offset: 0x21794AC VA: 0x21794AC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, short>>.MoveNext
	|
	|-RVA: 0x21796E4 Offset: 0x21796E4 VA: 0x21796E4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, float>>.MoveNext
	|
	|-RVA: 0x2179920 Offset: 0x2179920 VA: 0x2179920
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, byte>>.MoveNext
	|
	|-RVA: 0x2179B5C Offset: 0x2179B5C VA: 0x2179B5C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, double>>.MoveNext
	|
	|-RVA: 0x2179DA4 Offset: 0x2179DA4 VA: 0x2179DA4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0x2179FE0 Offset: 0x2179FE0 VA: 0x2179FE0
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x217A228 Offset: 0x217A228 VA: 0x217A228
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, float>>.MoveNext
	|
	|-RVA: 0x217A464 Offset: 0x217A464 VA: 0x217A464
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<Int32Enum, object>>.MoveNext
	|
	|-RVA: 0x217A6AC Offset: 0x217A6AC VA: 0x217A6AC
	|-OrderedEnumerable.<GetEnumerator>d__1<short>.MoveNext
	|
	|-RVA: 0x217A8E8 Offset: 0x217A8E8 VA: 0x217A8E8
	|-OrderedEnumerable.<GetEnumerator>d__1<int>.MoveNext
	|
	|-RVA: 0x217AB20 Offset: 0x217AB20 VA: 0x217AB20
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.MoveNext
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7EA4 Offset: 0xDA7EA4 VA: 0xDA7EA4
	// RVA: -1 Offset: -1 Slot: 4
	private TElement System.Collections.Generic.IEnumerator<TElement>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2178CE8 Offset: 0x2178CE8 VA: 0x2178CE8
	|-OrderedEnumerable.<GetEnumerator>d__1<CupTeamsInfo>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x2178F34 Offset: 0x2178F34 VA: 0x2178F34
	|-OrderedEnumerable.<GetEnumerator>d__1<LeagueWeekNumInfo>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x2179170 Offset: 0x2179170 VA: 0x2179170
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<DateTime, int>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x21793B8 Offset: 0x21793B8 VA: 0x21793B8
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, double>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x21795FC Offset: 0x21795FC VA: 0x21795FC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, short>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x2179838 Offset: 0x2179838 VA: 0x2179838
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, float>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x2179A74 Offset: 0x2179A74 VA: 0x2179A74
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, byte>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x2179CB0 Offset: 0x2179CB0 VA: 0x2179CB0
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, double>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x2179EF8 Offset: 0x2179EF8 VA: 0x2179EF8
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, int>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x217A134 Offset: 0x217A134 VA: 0x217A134
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x217A37C Offset: 0x217A37C VA: 0x217A37C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, float>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x217A5B8 Offset: 0x217A5B8 VA: 0x217A5B8
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<Int32Enum, object>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x217A800 Offset: 0x217A800 VA: 0x217A800
	|-OrderedEnumerable.<GetEnumerator>d__1<short>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x217AA38 Offset: 0x217AA38 VA: 0x217AA38
	|-OrderedEnumerable.<GetEnumerator>d__1<int>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x217AC74 Offset: 0x217AC74 VA: 0x217AC74
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7EB4 Offset: 0xDA7EB4 VA: 0xDA7EB4
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2178CF8 Offset: 0x2178CF8 VA: 0x2178CF8
	|-OrderedEnumerable.<GetEnumerator>d__1<CupTeamsInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2178F3C Offset: 0x2178F3C VA: 0x2178F3C
	|-OrderedEnumerable.<GetEnumerator>d__1<LeagueWeekNumInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x217917C Offset: 0x217917C VA: 0x217917C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<DateTime, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x21793C4 Offset: 0x21793C4 VA: 0x21793C4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2179604 Offset: 0x2179604 VA: 0x2179604
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2179840 Offset: 0x2179840 VA: 0x2179840
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2179A7C Offset: 0x2179A7C VA: 0x2179A7C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2179CBC Offset: 0x2179CBC VA: 0x2179CBC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, double>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x2179F00 Offset: 0x2179F00 VA: 0x2179F00
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x217A140 Offset: 0x217A140 VA: 0x217A140
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x217A384 Offset: 0x217A384 VA: 0x217A384
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x217A5C4 Offset: 0x217A5C4 VA: 0x217A5C4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<Int32Enum, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x217A808 Offset: 0x217A808 VA: 0x217A808
	|-OrderedEnumerable.<GetEnumerator>d__1<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x217AA40 Offset: 0x217AA40 VA: 0x217AA40
	|-OrderedEnumerable.<GetEnumerator>d__1<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x217AC7C Offset: 0x217AC7C VA: 0x217AC7C
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHiddenAttribute] // RVA: 0xDA7EC4 Offset: 0xDA7EC4 VA: 0xDA7EC4
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2178D58 Offset: 0x2178D58 VA: 0x2178D58
	|-OrderedEnumerable.<GetEnumerator>d__1<CupTeamsInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2178F9C Offset: 0x2178F9C VA: 0x2178F9C
	|-OrderedEnumerable.<GetEnumerator>d__1<LeagueWeekNumInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21791DC Offset: 0x21791DC VA: 0x21791DC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<DateTime, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2179424 Offset: 0x2179424 VA: 0x2179424
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2179664 Offset: 0x2179664 VA: 0x2179664
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x21798A0 Offset: 0x21798A0 VA: 0x21798A0
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<short, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2179ADC Offset: 0x2179ADC VA: 0x2179ADC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2179D1C Offset: 0x2179D1C VA: 0x2179D1C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, double>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x2179F60 Offset: 0x2179F60 VA: 0x2179F60
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x217A1A0 Offset: 0x217A1A0 VA: 0x217A1A0
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x217A3E4 Offset: 0x217A3E4 VA: 0x217A3E4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<int, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x217A624 Offset: 0x217A624 VA: 0x217A624
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<Int32Enum, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x217A868 Offset: 0x217A868 VA: 0x217A868
	|-OrderedEnumerable.<GetEnumerator>d__1<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x217AAA0 Offset: 0x217AAA0 VA: 0x217AAA0
	|-OrderedEnumerable.<GetEnumerator>d__1<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x217ACDC Offset: 0x217ACDC VA: 0x217ACDC
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.Collections.IEnumerator.get_Current
	*/
}

// Namespace: System.Linq
