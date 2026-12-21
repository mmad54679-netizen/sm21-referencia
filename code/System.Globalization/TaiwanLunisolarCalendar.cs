// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73284-73370

public class TaiwanLunisolarCalendar : EastAsianLunisolarCalendar // TypeDefIndex: 733
{
	// Fields
	internal static EraInfo[] taiwanLunisolarEraInfo; // 0x0
	internal GregorianCalendarHelper helper; // 0x20
	internal const int MIN_LUNISOLAR_YEAR = 1912;
	internal const int MAX_LUNISOLAR_YEAR = 2050;
	internal const int MIN_GREGORIAN_YEAR = 1912;
	internal const int MIN_GREGORIAN_MONTH = 2;
	internal const int MIN_GREGORIAN_DAY = 18;
	internal const int MAX_GREGORIAN_YEAR = 2051;
	internal const int MAX_GREGORIAN_MONTH = 2;
	internal const int MAX_GREGORIAN_DAY = 10;
	internal static DateTime minDate; // 0x8
	internal static DateTime maxDate; // 0x10
	private static readonly int[,] yinfo; // 0x18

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

	// RVA: 0x24372FC Offset: 0x24372FC VA: 0x24372FC Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x2437364 Offset: 0x2437364 VA: 0x2437364 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x24373CC Offset: 0x24373CC VA: 0x24373CC Slot: 36
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x24373D4 Offset: 0x24373D4 VA: 0x24373D4 Slot: 60
	internal override int get_MinCalendarYear() { }

	// RVA: 0x24373DC Offset: 0x24373DC VA: 0x24373DC Slot: 61
	internal override int get_MaxCalendarYear() { }

	// RVA: 0x24373E4 Offset: 0x24373E4 VA: 0x24373E4 Slot: 63
	internal override DateTime get_MinDate() { }

	// RVA: 0x243744C Offset: 0x243744C VA: 0x243744C Slot: 64
	internal override DateTime get_MaxDate() { }

	// RVA: 0x24374B4 Offset: 0x24374B4 VA: 0x24374B4 Slot: 62
	internal override EraInfo[] get_CalEraInfo() { }

	// RVA: 0x243751C Offset: 0x243751C VA: 0x243751C Slot: 57
	internal override int GetYearInfo(int LunarYear, int Index) { }

	// RVA: 0x24376C8 Offset: 0x24376C8 VA: 0x24376C8 Slot: 58
	internal override int GetYear(int year, DateTime time) { }

	// RVA: 0x24376E0 Offset: 0x24376E0 VA: 0x24376E0 Slot: 59
	internal override int GetGregorianYear(int year, int era) { }

	// RVA: 0x24376F8 Offset: 0x24376F8 VA: 0x24376F8
	public void .ctor() { }

	// RVA: 0x24377BC Offset: 0x24377BC VA: 0x24377BC Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x24377D4 Offset: 0x24377D4 VA: 0x24377D4 Slot: 8
	internal override int get_BaseCalendarID() { }

	// RVA: 0x24377DC Offset: 0x24377DC VA: 0x24377DC Slot: 7
	internal override int get_ID() { }

	// RVA: 0x24377E4 Offset: 0x24377E4 VA: 0x24377E4 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x24377FC Offset: 0x24377FC VA: 0x24377FC
	private static void .cctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90350 Offset: 0xD90350 VA: 0xD90350
[Serializable]
