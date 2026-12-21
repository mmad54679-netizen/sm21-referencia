// namespace: System.Xml.Schema
// kind: struct
// source: dump.cs lines 207146-207236

internal struct XsdDuration // TypeDefIndex: 2414
{
	// Fields
	private int years; // 0x0
	private int months; // 0x4
	private int days; // 0x8
	private int hours; // 0xC
	private int minutes; // 0x10
	private int seconds; // 0x14
	private uint nanoseconds; // 0x18

	// Properties
	public bool IsNegative { get; }
	public int Years { get; }
	public int Months { get; }
	public int Days { get; }
	public int Hours { get; }
	public int Minutes { get; }
	public int Seconds { get; }
	public int Nanoseconds { get; }

	// Methods

	// RVA: 0xF3D1F0 Offset: 0xF3D1F0 VA: 0xF3D1F0
	public void .ctor(bool isNegative, int years, int months, int days, int hours, int minutes, int seconds, int nanoseconds) { }

	// RVA: 0xF3D204 Offset: 0xF3D204 VA: 0xF3D204
	public void .ctor(TimeSpan timeSpan) { }

	// RVA: 0xF3D2C8 Offset: 0xF3D2C8 VA: 0xF3D2C8
	public void .ctor(TimeSpan timeSpan, XsdDuration.DurationType durationType) { }

	// RVA: 0xF3D2D0 Offset: 0xF3D2D0 VA: 0xF3D2D0
	public void .ctor(string s) { }

	// RVA: 0xF3D2DC Offset: 0xF3D2DC VA: 0xF3D2DC
	public void .ctor(string s, XsdDuration.DurationType durationType) { }

	// RVA: 0xF3D2E4 Offset: 0xF3D2E4 VA: 0xF3D2E4
	public bool get_IsNegative() { }

	// RVA: 0xF3D2F0 Offset: 0xF3D2F0 VA: 0xF3D2F0
	public int get_Years() { }

	// RVA: 0xF3D2F8 Offset: 0xF3D2F8 VA: 0xF3D2F8
	public int get_Months() { }

	// RVA: 0xF3D300 Offset: 0xF3D300 VA: 0xF3D300
	public int get_Days() { }

	// RVA: 0xF3D308 Offset: 0xF3D308 VA: 0xF3D308
	public int get_Hours() { }

	// RVA: 0xF3D310 Offset: 0xF3D310 VA: 0xF3D310
	public int get_Minutes() { }

	// RVA: 0xF3D318 Offset: 0xF3D318 VA: 0xF3D318
	public int get_Seconds() { }

	// RVA: 0xF3D320 Offset: 0xF3D320 VA: 0xF3D320
	public int get_Nanoseconds() { }

	// RVA: 0xF3D32C Offset: 0xF3D32C VA: 0xF3D32C
	public TimeSpan ToTimeSpan() { }

	// RVA: 0xF3D338 Offset: 0xF3D338 VA: 0xF3D338
	public TimeSpan ToTimeSpan(XsdDuration.DurationType durationType) { }

	// RVA: 0xF3D340 Offset: 0xF3D340 VA: 0xF3D340
	internal Exception TryToTimeSpan(out TimeSpan result) { }

	// RVA: 0xF3D350 Offset: 0xF3D350 VA: 0xF3D350
	internal Exception TryToTimeSpan(XsdDuration.DurationType durationType, out TimeSpan result) { }

	// RVA: 0xF3D358 Offset: 0xF3D358 VA: 0xF3D358 Slot: 3
	public override string ToString() { }

	// RVA: 0xF3D364 Offset: 0xF3D364 VA: 0xF3D364
	internal string ToString(XsdDuration.DurationType durationType) { }

	// RVA: 0x1B0DF24 Offset: 0x1B0DF24 VA: 0x1B0DF24
	internal static Exception TryParse(string s, out XsdDuration result) { }

	// RVA: 0x1B0CE24 Offset: 0x1B0CE24 VA: 0x1B0CE24
	internal static Exception TryParse(string s, XsdDuration.DurationType durationType, out XsdDuration result) { }

	// RVA: 0x1B0DF30 Offset: 0x1B0DF30 VA: 0x1B0DF30
	private static string TryParseDigits(string s, ref int offset, bool eatDigits, out int result, out int numDigits) { }
}

// Namespace: 
