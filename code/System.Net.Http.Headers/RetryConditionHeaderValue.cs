// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336393-336445

public class RetryConditionHeaderValue : ICloneable // TypeDefIndex: 5594
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFAC20 Offset: 0xDFAC20 VA: 0xDFAC20
	private Nullable<DateTimeOffset> <Date>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFAC30 Offset: 0xDFAC30 VA: 0xDFAC30
	private Nullable<TimeSpan> <Delta>k__BackingField; // 0x28

	// Properties
	public Nullable<DateTimeOffset> Date { get; set; }
	public Nullable<TimeSpan> Delta { get; set; }

	// Methods

	// RVA: 0x1C181C8 Offset: 0x1C181C8 VA: 0x1C181C8
	public void .ctor(DateTimeOffset date) { }

	// RVA: 0x1C18260 Offset: 0x1C18260 VA: 0x1C18260
	public void .ctor(TimeSpan delta) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB41C Offset: 0xDFB41C VA: 0xDFB41C
	// RVA: 0x1C18334 Offset: 0x1C18334 VA: 0x1C18334
	public Nullable<DateTimeOffset> get_Date() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB42C Offset: 0xDFB42C VA: 0xDFB42C
	// RVA: 0x1C18348 Offset: 0x1C18348 VA: 0x1C18348
	private void set_Date(Nullable<DateTimeOffset> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB43C Offset: 0xDFB43C VA: 0xDFB43C
	// RVA: 0x1C1835C Offset: 0x1C1835C VA: 0x1C1835C
	public Nullable<TimeSpan> get_Delta() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB44C Offset: 0xDFB44C VA: 0xDFB44C
	// RVA: 0x1C18368 Offset: 0x1C18368 VA: 0x1C18368
	private void set_Delta(Nullable<TimeSpan> value) { }

	// RVA: 0x1C18370 Offset: 0x1C18370 VA: 0x1C18370 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C18378 Offset: 0x1C18378 VA: 0x1C18378 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C184EC Offset: 0x1C184EC VA: 0x1C184EC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C1857C Offset: 0x1C1857C VA: 0x1C1857C
	public static bool TryParse(string input, out RetryConditionHeaderValue parsedValue) { }

	// RVA: 0x1C1873C Offset: 0x1C1873C VA: 0x1C1873C Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
