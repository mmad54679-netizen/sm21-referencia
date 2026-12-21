// namespace: System.Globalization
// kind: class
// source: dump.cs lines 72305-72394

public class JapaneseLunisolarCalendar : EastAsianLunisolarCalendar // TypeDefIndex: 724
{
	// Fields
	public const int JapaneseEra = 1;
	internal GregorianCalendarHelper helper; // 0x20
	internal const int MIN_LUNISOLAR_YEAR = 1960;
	internal const int MAX_LUNISOLAR_YEAR = 2049;
	internal const int MIN_GREGORIAN_YEAR = 1960;
	internal const int MIN_GREGORIAN_MONTH = 1;
	internal const int MIN_GREGORIAN_DAY = 28;
	internal const int MAX_GREGORIAN_YEAR = 2050;
	internal const int MAX_GREGORIAN_MONTH = 1;
	internal const int MAX_GREGORIAN_DAY = 22;
	internal static DateTime minDate; // 0x0
	internal static DateTime maxDate; // 0x8
	private static readonly int[,] yinfo; // 0x10

	// Properties
	public override DateTime MinSupportedDateTime { get; }
	public override DateTime MaxSupportedDateTime { get; }
	protected override int DaysInYearBeforeMinSupportedYear { get; }
	internal override int MinCalendarYear { get; }
	internal override int MaxCalendarYear { get; }
	internal override DateTime MinDate { get; }
	internal override DateTime MaxDate { get; }
	internal override EraInfo[] CalEraInfo { get; }
	internal override int BaseCalendarID { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }

	// Methods

	// RVA: 0x242D2CC Offset: 0x242D2CC VA: 0x242D2CC Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x242D334 Offset: 0x242D334 VA: 0x242D334 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x242D39C Offset: 0x242D39C VA: 0x242D39C Slot: 36
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x242D3A4 Offset: 0x242D3A4 VA: 0x242D3A4 Slot: 60
	internal override int get_MinCalendarYear() { }

	// RVA: 0x242D3AC Offset: 0x242D3AC VA: 0x242D3AC Slot: 61
	internal override int get_MaxCalendarYear() { }

	// RVA: 0x242D3B4 Offset: 0x242D3B4 VA: 0x242D3B4 Slot: 63
	internal override DateTime get_MinDate() { }

	// RVA: 0x242D41C Offset: 0x242D41C VA: 0x242D41C Slot: 64
	internal override DateTime get_MaxDate() { }

	// RVA: 0x242D484 Offset: 0x242D484 VA: 0x242D484 Slot: 62
	internal override EraInfo[] get_CalEraInfo() { }

	// RVA: 0x242D4E0 Offset: 0x242D4E0 VA: 0x242D4E0 Slot: 57
	internal override int GetYearInfo(int LunarYear, int Index) { }

	// RVA: 0x242D68C Offset: 0x242D68C VA: 0x242D68C Slot: 58
	internal override int GetYear(int year, DateTime time) { }

	// RVA: 0x242D6A4 Offset: 0x242D6A4 VA: 0x242D6A4 Slot: 59
	internal override int GetGregorianYear(int year, int era) { }

	// RVA: 0x242D6BC Offset: 0x242D6BC VA: 0x242D6BC
	private static EraInfo[] TrimEras(EraInfo[] baseEras) { }

	// RVA: 0x242D7FC Offset: 0x242D7FC VA: 0x242D7FC
	public void .ctor() { }

	// RVA: 0x242D8F0 Offset: 0x242D8F0 VA: 0x242D8F0 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x242D908 Offset: 0x242D908 VA: 0x242D908 Slot: 8
	internal override int get_BaseCalendarID() { }

	// RVA: 0x242D910 Offset: 0x242D910 VA: 0x242D910 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x242D918 Offset: 0x242D918 VA: 0x242D918 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x242D930 Offset: 0x242D930 VA: 0x242D930
	private static void .cctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD902B0 Offset: 0xD902B0 VA: 0xD902B0
[Serializable]
