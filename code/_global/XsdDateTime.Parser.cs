// namespace: (global)
// kind: struct
// source: dump.cs lines 207091-207145

private struct XsdDateTime.Parser // TypeDefIndex: 2413
{
	// Fields
	public XsdDateTime.DateTimeTypeCode typeCode; // 0x0
	public int year; // 0x4
	public int month; // 0x8
	public int day; // 0xC
	public int hour; // 0x10
	public int minute; // 0x14
	public int second; // 0x18
	public int fraction; // 0x1C
	public XsdDateTime.XsdDateTimeKind kind; // 0x20
	public int zoneHour; // 0x24
	public int zoneMinute; // 0x28
	private string text; // 0x30
	private int length; // 0x38
	private static int[] Power10; // 0x0

	// Methods

	// RVA: 0xF3D1A8 Offset: 0xF3D1A8 VA: 0xF3D1A8
	public bool Parse(string text, XsdDateTimeFlags kinds) { }

	// RVA: 0xF3D1B0 Offset: 0xF3D1B0 VA: 0xF3D1B0
	private bool ParseDate(int start) { }

	// RVA: 0xF3D1B8 Offset: 0xF3D1B8 VA: 0xF3D1B8
	private bool ParseTimeAndZoneAndWhitespace(int start) { }

	// RVA: 0xF3D1C0 Offset: 0xF3D1C0 VA: 0xF3D1C0
	private bool ParseTimeAndWhitespace(int start) { }

	// RVA: 0xF3D1C8 Offset: 0xF3D1C8 VA: 0xF3D1C8
	private bool ParseTime(ref int start) { }

	// RVA: 0xF3D1D0 Offset: 0xF3D1D0 VA: 0xF3D1D0
	private bool ParseZoneAndWhitespace(int start) { }

	// RVA: 0xF3D1D8 Offset: 0xF3D1D8 VA: 0xF3D1D8
	private bool Parse4Dig(int start, ref int num) { }

	// RVA: 0xF3D1E0 Offset: 0xF3D1E0 VA: 0xF3D1E0
	private bool Parse2Dig(int start, ref int num) { }

	// RVA: 0xF3D1E8 Offset: 0xF3D1E8 VA: 0xF3D1E8
	private bool ParseChar(int start, char ch) { }

	// RVA: 0x1B0BF00 Offset: 0x1B0BF00 VA: 0x1B0BF00
	private static bool Test(XsdDateTimeFlags left, XsdDateTimeFlags right) { }

	// RVA: 0x1B0C918 Offset: 0x1B0C918 VA: 0x1B0C918
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
