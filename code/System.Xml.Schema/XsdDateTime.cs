// namespace: System.Xml.Schema
// kind: struct
// source: dump.cs lines 206937-207063

internal struct XsdDateTime // TypeDefIndex: 2410
{
	// Fields
	private DateTime dt; // 0x0
	private uint extra; // 0x8
	private static readonly int Lzyyyy; // 0x0
	private static readonly int Lzyyyy_; // 0x4
	private static readonly int Lzyyyy_MM; // 0x8
	private static readonly int Lzyyyy_MM_; // 0xC
	private static readonly int Lzyyyy_MM_dd; // 0x10
	private static readonly int Lzyyyy_MM_ddT; // 0x14
	private static readonly int LzHH; // 0x18
	private static readonly int LzHH_; // 0x1C
	private static readonly int LzHH_mm; // 0x20
	private static readonly int LzHH_mm_; // 0x24
	private static readonly int LzHH_mm_ss; // 0x28
	private static readonly int Lz_; // 0x2C
	private static readonly int Lz_zz; // 0x30
	private static readonly int Lz_zz_; // 0x34
	private static readonly int Lz_zz_zz; // 0x38
	private static readonly int Lz__; // 0x3C
	private static readonly int Lz__mm; // 0x40
	private static readonly int Lz__mm_; // 0x44
	private static readonly int Lz__mm__; // 0x48
	private static readonly int Lz__mm_dd; // 0x4C
	private static readonly int Lz___; // 0x50
	private static readonly int Lz___dd; // 0x54
	private static readonly XmlTypeCode[] typeCodes; // 0x58

	// Properties
	private XsdDateTime.DateTimeTypeCode InternalTypeCode { get; }
	private XsdDateTime.XsdDateTimeKind InternalKind { get; }
	public int Year { get; }
	public int Month { get; }
	public int Day { get; }
	public int Hour { get; }
	public int Minute { get; }
	public int Second { get; }
	public int Fraction { get; }
	public int ZoneHour { get; }
	public int ZoneMinute { get; }

	// Methods

	// RVA: 0xF3CF30 Offset: 0xF3CF30 VA: 0xF3CF30
	public void .ctor(string text, XsdDateTimeFlags kinds) { }

	// RVA: 0xF3CF38 Offset: 0xF3CF38 VA: 0xF3CF38
	private void .ctor(XsdDateTime.Parser parser) { }

	// RVA: 0xF3CF80 Offset: 0xF3CF80 VA: 0xF3CF80
	private void InitiateXsdDateTime(XsdDateTime.Parser parser) { }

	// RVA: 0x1B0A600 Offset: 0x1B0A600 VA: 0x1B0A600
	internal static bool TryParse(string text, XsdDateTimeFlags kinds, out XsdDateTime result) { }

	// RVA: 0xF3CFB4 Offset: 0xF3CFB4 VA: 0xF3CFB4
	public void .ctor(DateTime dateTime, XsdDateTimeFlags kinds) { }

	// RVA: 0xF3CFBC Offset: 0xF3CFBC VA: 0xF3CFBC
	public void .ctor(DateTimeOffset dateTimeOffset) { }

	// RVA: 0xF3CFC8 Offset: 0xF3CFC8 VA: 0xF3CFC8
	public void .ctor(DateTimeOffset dateTimeOffset, XsdDateTimeFlags kinds) { }

	// RVA: 0xF3CFD0 Offset: 0xF3CFD0 VA: 0xF3CFD0
	private XsdDateTime.DateTimeTypeCode get_InternalTypeCode() { }

	// RVA: 0xF3CFD8 Offset: 0xF3CFD8 VA: 0xF3CFD8
	private XsdDateTime.XsdDateTimeKind get_InternalKind() { }

	// RVA: 0xF3CFE0 Offset: 0xF3CFE0 VA: 0xF3CFE0
	public int get_Year() { }

	// RVA: 0xF3CFEC Offset: 0xF3CFEC VA: 0xF3CFEC
	public int get_Month() { }

	// RVA: 0xF3CFF8 Offset: 0xF3CFF8 VA: 0xF3CFF8
	public int get_Day() { }

	// RVA: 0xF3D004 Offset: 0xF3D004 VA: 0xF3D004
	public int get_Hour() { }

	// RVA: 0xF3D010 Offset: 0xF3D010 VA: 0xF3D010
	public int get_Minute() { }

	// RVA: 0xF3D01C Offset: 0xF3D01C VA: 0xF3D01C
	public int get_Second() { }

	// RVA: 0xF3D028 Offset: 0xF3D028 VA: 0xF3D028
	public int get_Fraction() { }

	// RVA: 0xF3D030 Offset: 0xF3D030 VA: 0xF3D030
	public int get_ZoneHour() { }

	// RVA: 0xF3D038 Offset: 0xF3D038 VA: 0xF3D038
	public int get_ZoneMinute() { }

	// RVA: 0x1B0AA24 Offset: 0x1B0AA24 VA: 0x1B0AA24
	public static DateTime op_Implicit(XsdDateTime xdt) { }

	// RVA: 0x1B0AEA0 Offset: 0x1B0AEA0 VA: 0x1B0AEA0
	public static DateTimeOffset op_Implicit(XsdDateTime xdt) { }

	// RVA: 0xF3D040 Offset: 0xF3D040 VA: 0xF3D040 Slot: 3
	public override string ToString() { }

	// RVA: 0xF3D048 Offset: 0xF3D048 VA: 0xF3D048
	private void PrintDate(StringBuilder sb) { }

	// RVA: 0xF3D050 Offset: 0xF3D050 VA: 0xF3D050
	private void PrintTime(StringBuilder sb) { }

	// RVA: 0xF3D058 Offset: 0xF3D058 VA: 0xF3D058
	private void PrintZone(StringBuilder sb) { }

	// RVA: 0xF3D060 Offset: 0xF3D060 VA: 0xF3D060
	private void IntToCharArray(char[] text, int start, int value, int digits) { }

	// RVA: 0xF3D064 Offset: 0xF3D064 VA: 0xF3D064
	private void ShortToCharArray(char[] text, int start, int value) { }

	// RVA: 0x1B0BC0C Offset: 0x1B0BC0C VA: 0x1B0BC0C
	private static void .cctor() { }
}

// Namespace: 
