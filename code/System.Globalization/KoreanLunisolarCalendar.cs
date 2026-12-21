// namespace: System.Globalization
// kind: class
// source: dump.cs lines 72630-72715

public class KoreanLunisolarCalendar : EastAsianLunisolarCalendar // TypeDefIndex: 727
{
	// Fields
	public const int GregorianEra = 1;
	internal const int MIN_LUNISOLAR_YEAR = 918;
	internal const int MAX_LUNISOLAR_YEAR = 2050;
	internal const int MIN_GREGORIAN_YEAR = 918;
	internal const int MIN_GREGORIAN_MONTH = 2;
	internal const int MIN_GREGORIAN_DAY = 14;
	internal const int MAX_GREGORIAN_YEAR = 2051;
	internal const int MAX_GREGORIAN_MONTH = 2;
	internal const int MAX_GREGORIAN_DAY = 10;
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

	// RVA: 0x242FCB4 Offset: 0x242FCB4 VA: 0x242FCB4 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x242FD1C Offset: 0x242FD1C VA: 0x242FD1C Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x242FD84 Offset: 0x242FD84 VA: 0x242FD84 Slot: 36
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x242FD8C Offset: 0x242FD8C VA: 0x242FD8C Slot: 60
	internal override int get_MinCalendarYear() { }

	// RVA: 0x242FD94 Offset: 0x242FD94 VA: 0x242FD94 Slot: 61
	internal override int get_MaxCalendarYear() { }

	// RVA: 0x242FD9C Offset: 0x242FD9C VA: 0x242FD9C Slot: 63
	internal override DateTime get_MinDate() { }

	// RVA: 0x242FE04 Offset: 0x242FE04 VA: 0x242FE04 Slot: 64
	internal override DateTime get_MaxDate() { }

	// RVA: 0x242FE6C Offset: 0x242FE6C VA: 0x242FE6C Slot: 62
	internal override EraInfo[] get_CalEraInfo() { }

	// RVA: 0x242FE74 Offset: 0x242FE74 VA: 0x242FE74 Slot: 57
	internal override int GetYearInfo(int LunarYear, int Index) { }

	// RVA: 0x2430020 Offset: 0x2430020 VA: 0x2430020 Slot: 58
	internal override int GetYear(int year, DateTime time) { }

	// RVA: 0x2430028 Offset: 0x2430028 VA: 0x2430028 Slot: 59
	internal override int GetGregorianYear(int year, int era) { }

	// RVA: 0x24301A8 Offset: 0x24301A8 VA: 0x24301A8
	public void .ctor() { }

	// RVA: 0x2430210 Offset: 0x2430210 VA: 0x2430210 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x2430250 Offset: 0x2430250 VA: 0x2430250 Slot: 8
	internal override int get_BaseCalendarID() { }

	// RVA: 0x2430258 Offset: 0x2430258 VA: 0x2430258 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x2430260 Offset: 0x2430260 VA: 0x2430260 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x24302D4 Offset: 0x24302D4 VA: 0x24302D4
	private static void .cctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD902D8 Offset: 0xD902D8 VA: 0xD902D8
[Serializable]
