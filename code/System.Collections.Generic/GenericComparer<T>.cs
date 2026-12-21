// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 139633-139911

internal class GenericComparer<T> : Comparer<T> // TypeDefIndex: 1497
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 6
	public override int Compare(T x, T y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27C41A8 Offset: 0x27C41A8 VA: 0x27C41A8
	|-GenericComparer<bool>.Compare
	|
	|-RVA: 0x27C4284 Offset: 0x27C4284 VA: 0x27C4284
	|-GenericComparer<byte>.Compare
	|
	|-RVA: 0x27C435C Offset: 0x27C435C VA: 0x27C435C
	|-GenericComparer<char>.Compare
	|
	|-RVA: 0x27C4434 Offset: 0x27C4434 VA: 0x27C4434
	|-GenericComparer<DateTime>.Compare
	|
	|-RVA: 0x27C450C Offset: 0x27C450C VA: 0x27C450C
	|-GenericComparer<DateTimeOffset>.Compare
	|
	|-RVA: 0x27C45E8 Offset: 0x27C45E8 VA: 0x27C45E8
	|-GenericComparer<Decimal>.Compare
	|
	|-RVA: 0x27C46C4 Offset: 0x27C46C4 VA: 0x27C46C4
	|-GenericComparer<double>.Compare
	|
	|-RVA: 0x27C479C Offset: 0x27C479C VA: 0x27C479C
	|-GenericComparer<short>.Compare
	|
	|-RVA: 0x27C4874 Offset: 0x27C4874 VA: 0x27C4874
	|-GenericComparer<int>.Compare
	|
	|-RVA: 0x27C494C Offset: 0x27C494C VA: 0x27C494C
	|-GenericComparer<long>.Compare
	|
	|-RVA: 0x27C4A24 Offset: 0x27C4A24 VA: 0x27C4A24
	|-GenericComparer<object>.Compare
	|
	|-RVA: 0x27C4B9C Offset: 0x27C4B9C VA: 0x27C4B9C
	|-GenericComparer<sbyte>.Compare
	|
	|-RVA: 0x27C4C74 Offset: 0x27C4C74 VA: 0x27C4C74
	|-GenericComparer<float>.Compare
	|
	|-RVA: 0x27C4D4C Offset: 0x27C4D4C VA: 0x27C4D4C
	|-GenericComparer<TimeSpan>.Compare
	|
	|-RVA: 0x27C4E24 Offset: 0x27C4E24 VA: 0x27C4E24
	|-GenericComparer<ushort>.Compare
	|
	|-RVA: 0x27C4EFC Offset: 0x27C4EFC VA: 0x27C4EFC
	|-GenericComparer<uint>.Compare
	|
	|-RVA: 0x27C4FD4 Offset: 0x27C4FD4 VA: 0x27C4FD4
	|-GenericComparer<ulong>.Compare
	|
	|-RVA: 0x27C50AC Offset: 0x27C50AC VA: 0x27C50AC
	|-GenericComparer<ValueTuple<int, object>>.Compare
	|
	|-RVA: 0x27C5244 Offset: 0x27C5244 VA: 0x27C5244
	|-GenericComparer<ValueTuple<object, int>>.Compare
	|
	|-RVA: 0x27C53DC Offset: 0x27C53DC VA: 0x27C53DC
	|-GenericComparer<ValueTuple<object, ValueTuple<object, int>>>.Compare
	|
	|-RVA: 0x27C55A4 Offset: 0x27C55A4 VA: 0x27C55A4
	|-GenericComparer<ShadowUtility.Edge>.Compare
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27C41D8 Offset: 0x27C41D8 VA: 0x27C41D8
	|-GenericComparer<bool>.Equals
	|
	|-RVA: 0x27C42B0 Offset: 0x27C42B0 VA: 0x27C42B0
	|-GenericComparer<byte>.Equals
	|
	|-RVA: 0x27C4388 Offset: 0x27C4388 VA: 0x27C4388
	|-GenericComparer<char>.Equals
	|
	|-RVA: 0x27C4460 Offset: 0x27C4460 VA: 0x27C4460
	|-GenericComparer<DateTime>.Equals
	|
	|-RVA: 0x27C453C Offset: 0x27C453C VA: 0x27C453C
	|-GenericComparer<DateTimeOffset>.Equals
	|
	|-RVA: 0x27C4618 Offset: 0x27C4618 VA: 0x27C4618
	|-GenericComparer<Decimal>.Equals
	|
	|-RVA: 0x27C46F0 Offset: 0x27C46F0 VA: 0x27C46F0
	|-GenericComparer<double>.Equals
	|
	|-RVA: 0x27C47C8 Offset: 0x27C47C8 VA: 0x27C47C8
	|-GenericComparer<short>.Equals
	|
	|-RVA: 0x27C48A0 Offset: 0x27C48A0 VA: 0x27C48A0
	|-GenericComparer<int>.Equals
	|
	|-RVA: 0x27C4978 Offset: 0x27C4978 VA: 0x27C4978
	|-GenericComparer<long>.Equals
	|
	|-RVA: 0x27C4AF0 Offset: 0x27C4AF0 VA: 0x27C4AF0
	|-GenericComparer<object>.Equals
	|
	|-RVA: 0x27C4BC8 Offset: 0x27C4BC8 VA: 0x27C4BC8
	|-GenericComparer<sbyte>.Equals
	|
	|-RVA: 0x27C4CA0 Offset: 0x27C4CA0 VA: 0x27C4CA0
	|-GenericComparer<float>.Equals
	|
	|-RVA: 0x27C4D78 Offset: 0x27C4D78 VA: 0x27C4D78
	|-GenericComparer<TimeSpan>.Equals
	|
	|-RVA: 0x27C4E50 Offset: 0x27C4E50 VA: 0x27C4E50
	|-GenericComparer<ushort>.Equals
	|
	|-RVA: 0x27C4F28 Offset: 0x27C4F28 VA: 0x27C4F28
	|-GenericComparer<uint>.Equals
	|
	|-RVA: 0x27C5000 Offset: 0x27C5000 VA: 0x27C5000
	|-GenericComparer<ulong>.Equals
	|
	|-RVA: 0x27C5198 Offset: 0x27C5198 VA: 0x27C5198
	|-GenericComparer<ValueTuple<int, object>>.Equals
	|
	|-RVA: 0x27C5330 Offset: 0x27C5330 VA: 0x27C5330
	|-GenericComparer<ValueTuple<object, int>>.Equals
	|
	|-RVA: 0x27C54F8 Offset: 0x27C54F8 VA: 0x27C54F8
	|-GenericComparer<ValueTuple<object, ValueTuple<object, int>>>.Equals
	|
	|-RVA: 0x27C55DC Offset: 0x27C55DC VA: 0x27C55DC
	|-GenericComparer<ShadowUtility.Edge>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27C4224 Offset: 0x27C4224 VA: 0x27C4224
	|-GenericComparer<bool>.GetHashCode
	|
	|-RVA: 0x27C42FC Offset: 0x27C42FC VA: 0x27C42FC
	|-GenericComparer<byte>.GetHashCode
	|
	|-RVA: 0x27C43D4 Offset: 0x27C43D4 VA: 0x27C43D4
	|-GenericComparer<char>.GetHashCode
	|
	|-RVA: 0x27C44AC Offset: 0x27C44AC VA: 0x27C44AC
	|-GenericComparer<DateTime>.GetHashCode
	|
	|-RVA: 0x27C4588 Offset: 0x27C4588 VA: 0x27C4588
	|-GenericComparer<DateTimeOffset>.GetHashCode
	|
	|-RVA: 0x27C4664 Offset: 0x27C4664 VA: 0x27C4664
	|-GenericComparer<Decimal>.GetHashCode
	|
	|-RVA: 0x27C473C Offset: 0x27C473C VA: 0x27C473C
	|-GenericComparer<double>.GetHashCode
	|
	|-RVA: 0x27C4814 Offset: 0x27C4814 VA: 0x27C4814
	|-GenericComparer<short>.GetHashCode
	|
	|-RVA: 0x27C48EC Offset: 0x27C48EC VA: 0x27C48EC
	|-GenericComparer<int>.GetHashCode
	|
	|-RVA: 0x27C49C4 Offset: 0x27C49C4 VA: 0x27C49C4
	|-GenericComparer<long>.GetHashCode
	|
	|-RVA: 0x27C4B3C Offset: 0x27C4B3C VA: 0x27C4B3C
	|-GenericComparer<object>.GetHashCode
	|
	|-RVA: 0x27C4C14 Offset: 0x27C4C14 VA: 0x27C4C14
	|-GenericComparer<sbyte>.GetHashCode
	|
	|-RVA: 0x27C4CEC Offset: 0x27C4CEC VA: 0x27C4CEC
	|-GenericComparer<float>.GetHashCode
	|
	|-RVA: 0x27C4DC4 Offset: 0x27C4DC4 VA: 0x27C4DC4
	|-GenericComparer<TimeSpan>.GetHashCode
	|
	|-RVA: 0x27C4E9C Offset: 0x27C4E9C VA: 0x27C4E9C
	|-GenericComparer<ushort>.GetHashCode
	|
	|-RVA: 0x27C4F74 Offset: 0x27C4F74 VA: 0x27C4F74
	|-GenericComparer<uint>.GetHashCode
	|
	|-RVA: 0x27C504C Offset: 0x27C504C VA: 0x27C504C
	|-GenericComparer<ulong>.GetHashCode
	|
	|-RVA: 0x27C51E4 Offset: 0x27C51E4 VA: 0x27C51E4
	|-GenericComparer<ValueTuple<int, object>>.GetHashCode
	|
	|-RVA: 0x27C537C Offset: 0x27C537C VA: 0x27C537C
	|-GenericComparer<ValueTuple<object, int>>.GetHashCode
	|
	|-RVA: 0x27C5544 Offset: 0x27C5544 VA: 0x27C5544
	|-GenericComparer<ValueTuple<object, ValueTuple<object, int>>>.GetHashCode
	|
	|-RVA: 0x27C5628 Offset: 0x27C5628 VA: 0x27C5628
	|-GenericComparer<ShadowUtility.Edge>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27C4260 Offset: 0x27C4260 VA: 0x27C4260
	|-GenericComparer<bool>..ctor
	|
	|-RVA: 0x27C4338 Offset: 0x27C4338 VA: 0x27C4338
	|-GenericComparer<byte>..ctor
	|
	|-RVA: 0x27C4410 Offset: 0x27C4410 VA: 0x27C4410
	|-GenericComparer<char>..ctor
	|
	|-RVA: 0x27C44E8 Offset: 0x27C44E8 VA: 0x27C44E8
	|-GenericComparer<DateTime>..ctor
	|
	|-RVA: 0x27C45C4 Offset: 0x27C45C4 VA: 0x27C45C4
	|-GenericComparer<DateTimeOffset>..ctor
	|
	|-RVA: 0x27C46A0 Offset: 0x27C46A0 VA: 0x27C46A0
	|-GenericComparer<Decimal>..ctor
	|
	|-RVA: 0x27C4778 Offset: 0x27C4778 VA: 0x27C4778
	|-GenericComparer<double>..ctor
	|
	|-RVA: 0x27C4850 Offset: 0x27C4850 VA: 0x27C4850
	|-GenericComparer<short>..ctor
	|
	|-RVA: 0x27C4928 Offset: 0x27C4928 VA: 0x27C4928
	|-GenericComparer<int>..ctor
	|
	|-RVA: 0x27C4A00 Offset: 0x27C4A00 VA: 0x27C4A00
	|-GenericComparer<long>..ctor
	|
	|-RVA: 0x27C4B78 Offset: 0x27C4B78 VA: 0x27C4B78
	|-GenericComparer<object>..ctor
	|
	|-RVA: 0x27C4C50 Offset: 0x27C4C50 VA: 0x27C4C50
	|-GenericComparer<sbyte>..ctor
	|
	|-RVA: 0x27C4D28 Offset: 0x27C4D28 VA: 0x27C4D28
	|-GenericComparer<float>..ctor
	|
	|-RVA: 0x27C4E00 Offset: 0x27C4E00 VA: 0x27C4E00
	|-GenericComparer<TimeSpan>..ctor
	|
	|-RVA: 0x27C4ED8 Offset: 0x27C4ED8 VA: 0x27C4ED8
	|-GenericComparer<ushort>..ctor
	|
	|-RVA: 0x27C4FB0 Offset: 0x27C4FB0 VA: 0x27C4FB0
	|-GenericComparer<uint>..ctor
	|
	|-RVA: 0x27C5088 Offset: 0x27C5088 VA: 0x27C5088
	|-GenericComparer<ulong>..ctor
	|
	|-RVA: 0x27C5220 Offset: 0x27C5220 VA: 0x27C5220
	|-GenericComparer<ValueTuple<int, object>>..ctor
	|
	|-RVA: 0x27C53B8 Offset: 0x27C53B8 VA: 0x27C53B8
	|-GenericComparer<ValueTuple<object, int>>..ctor
	|
	|-RVA: 0x27C5580 Offset: 0x27C5580 VA: 0x27C5580
	|-GenericComparer<ValueTuple<object, ValueTuple<object, int>>>..ctor
	|
	|-RVA: 0x27C5664 Offset: 0x27C5664 VA: 0x27C5664
	|-GenericComparer<ShadowUtility.Edge>..ctor
	*/
}

// Namespace: System.Collections.Generic
[Serializable]
