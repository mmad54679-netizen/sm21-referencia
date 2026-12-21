// namespace: System.Globalization
// kind: class
// source: dump.cs lines 69995-70085

public class ChineseLunisolarCalendar : EastAsianLunisolarCalendar // TypeDefIndex: 692
{
	// Fields
	public const int ChineseEra = 1;
	internal const int MIN_LUNISOLAR_YEAR = 1901;
	internal const int MAX_LUNISOLAR_YEAR = 2100;
	internal const int MIN_GREGORIAN_YEAR = 1901;
	internal const int MIN_GREGORIAN_MONTH = 2;
	internal const int MIN_GREGORIAN_DAY = 19;
	internal const int MAX_GREGORIAN_YEAR = 2101;
	internal const int MAX_GREGORIAN_MONTH = 1;
	internal const int MAX_GREGORIAN_DAY = 28;
	internal static DateTime minDate; // 0x0
	internal static DateTime maxDate; // 0x8
	private static readonly int[,] yinfo; // 0x10

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C4FC Offset: 0xD9C4FC VA: 0xD9C4FC
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C510 Offset: 0xD9C510 VA: 0xD9C510
	public override DateTime MaxSupportedDateTime { get; }
	protected override int DaysInYearBeforeMinSupportedYear { get; }
	internal override int MinCalendarYear { get; }
	internal override int MaxCalendarYear { get; }
	internal override DateTime MinDate { get; }
	internal override DateTime MaxDate { get; }
	internal override EraInfo[] CalEraInfo { get; }
	internal override int ID { get; }
	internal override int BaseCalendarID { get; }
	[ComVisibleAttribute] // RVA: 0xD9C524 Offset: 0xD9C524 VA: 0xD9C524
	public override int[] Eras { get; }

	// Methods

	// RVA: 0x212E7F0 Offset: 0x212E7F0 VA: 0x212E7F0 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x212E858 Offset: 0x212E858 VA: 0x212E858 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x212E8C0 Offset: 0x212E8C0 VA: 0x212E8C0 Slot: 36
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x212E8C8 Offset: 0x212E8C8 VA: 0x212E8C8 Slot: 60
	internal override int get_MinCalendarYear() { }

	// RVA: 0x212E8D0 Offset: 0x212E8D0 VA: 0x212E8D0 Slot: 61
	internal override int get_MaxCalendarYear() { }

	// RVA: 0x212E8D8 Offset: 0x212E8D8 VA: 0x212E8D8 Slot: 63
	internal override DateTime get_MinDate() { }

	// RVA: 0x212E940 Offset: 0x212E940 VA: 0x212E940 Slot: 64
	internal override DateTime get_MaxDate() { }

	// RVA: 0x212E9A8 Offset: 0x212E9A8 VA: 0x212E9A8 Slot: 62
	internal override EraInfo[] get_CalEraInfo() { }

	// RVA: 0x212E9B0 Offset: 0x212E9B0 VA: 0x212E9B0 Slot: 57
	internal override int GetYearInfo(int LunarYear, int Index) { }

	// RVA: 0x212EB4C Offset: 0x212EB4C VA: 0x212EB4C Slot: 58
	internal override int GetYear(int year, DateTime time) { }

	// RVA: 0x212EB54 Offset: 0x212EB54 VA: 0x212EB54 Slot: 59
	internal override int GetGregorianYear(int year, int era) { }

	// RVA: 0x212ECB4 Offset: 0x212ECB4 VA: 0x212ECB4
	public void .ctor() { }

	[ComVisibleAttribute] // RVA: 0xD99B60 Offset: 0xD99B60 VA: 0xD99B60
	// RVA: 0x212ED1C Offset: 0x212ED1C VA: 0x212ED1C Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x212ED5C Offset: 0x212ED5C VA: 0x212ED5C Slot: 7
	internal override int get_ID() { }

	// RVA: 0x212ED64 Offset: 0x212ED64 VA: 0x212ED64 Slot: 8
	internal override int get_BaseCalendarID() { }

	// RVA: 0x212ED6C Offset: 0x212ED6C VA: 0x212ED6C Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x212EDE0 Offset: 0x212EDE0 VA: 0x212EDE0
	private static void .cctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90100 Offset: 0xD90100 VA: 0xD90100
[FlagsAttribute] // RVA: 0xD90100 Offset: 0xD90100 VA: 0xD90100
[Serializable]
