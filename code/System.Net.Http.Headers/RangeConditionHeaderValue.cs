// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336252-336304

public class RangeConditionHeaderValue : ICloneable // TypeDefIndex: 5591
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFABE0 Offset: 0xDFABE0 VA: 0xDFABE0
	private Nullable<DateTimeOffset> <Date>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFABF0 Offset: 0xDFABF0 VA: 0xDFABF0
	private EntityTagHeaderValue <EntityTag>k__BackingField; // 0x28

	// Properties
	public Nullable<DateTimeOffset> Date { get; set; }
	public EntityTagHeaderValue EntityTag { get; set; }

	// Methods

	// RVA: 0x1C16CA0 Offset: 0x1C16CA0 VA: 0x1C16CA0
	public void .ctor(DateTimeOffset date) { }

	// RVA: 0x1C16D38 Offset: 0x1C16D38 VA: 0x1C16D38
	public void .ctor(EntityTagHeaderValue entityTag) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB39C Offset: 0xDFB39C VA: 0xDFB39C
	// RVA: 0x1C16DD4 Offset: 0x1C16DD4 VA: 0x1C16DD4
	public Nullable<DateTimeOffset> get_Date() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB3AC Offset: 0xDFB3AC VA: 0xDFB3AC
	// RVA: 0x1C16DE8 Offset: 0x1C16DE8 VA: 0x1C16DE8
	private void set_Date(Nullable<DateTimeOffset> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB3BC Offset: 0xDFB3BC VA: 0xDFB3BC
	// RVA: 0x1C16DFC Offset: 0x1C16DFC VA: 0x1C16DFC
	public EntityTagHeaderValue get_EntityTag() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB3CC Offset: 0xDFB3CC VA: 0xDFB3CC
	// RVA: 0x1C16E04 Offset: 0x1C16E04 VA: 0x1C16E04
	private void set_EntityTag(EntityTagHeaderValue value) { }

	// RVA: 0x1C16E0C Offset: 0x1C16E0C VA: 0x1C16E0C Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C16E14 Offset: 0x1C16E14 VA: 0x1C16E14 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C16F44 Offset: 0x1C16F44 VA: 0x1C16F44 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C16FD0 Offset: 0x1C16FD0 VA: 0x1C16FD0
	public static bool TryParse(string input, out RangeConditionHeaderValue parsedValue) { }

	// RVA: 0x1C17214 Offset: 0x1C17214 VA: 0x1C17214 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
