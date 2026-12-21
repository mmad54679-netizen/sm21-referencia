// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 382693-382744

public class ErrorContext // TypeDefIndex: 6882
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE1781C Offset: 0xE1781C VA: 0xE1781C
	private bool <Traced>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE1782C Offset: 0xE1782C VA: 0xE1782C
	private readonly Exception <Error>k__BackingField; // 0x18
	[NullableAttribute] // RVA: 0xE1783C Offset: 0xE1783C VA: 0xE1783C
	[CompilerGeneratedAttribute] // RVA: 0xE1783C Offset: 0xE1783C VA: 0xE1783C
	private readonly object <OriginalObject>k__BackingField; // 0x20
	[NullableAttribute] // RVA: 0xE17878 Offset: 0xE17878 VA: 0xE17878
	[CompilerGeneratedAttribute] // RVA: 0xE17878 Offset: 0xE17878 VA: 0xE17878
	private readonly object <Member>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE178B4 Offset: 0xE178B4 VA: 0xE178B4
	private readonly string <Path>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE178C4 Offset: 0xE178C4 VA: 0xE178C4
	private bool <Handled>k__BackingField; // 0x38

	// Properties
	internal bool Traced { get; set; }
	public Exception Error { get; }
	public bool Handled { get; set; }

	// Methods

	// RVA: 0x1ADB508 Offset: 0x1ADB508 VA: 0x1ADB508
	internal void .ctor(object originalObject, object member, string path, Exception error) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B650 Offset: 0xE1B650 VA: 0xE1B650
	// RVA: 0x1ADB554 Offset: 0x1ADB554 VA: 0x1ADB554
	internal bool get_Traced() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B660 Offset: 0xE1B660 VA: 0xE1B660
	// RVA: 0x1ADB55C Offset: 0x1ADB55C VA: 0x1ADB55C
	internal void set_Traced(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B670 Offset: 0xE1B670 VA: 0xE1B670
	// RVA: 0x1ADB568 Offset: 0x1ADB568 VA: 0x1ADB568
	public Exception get_Error() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B680 Offset: 0xE1B680 VA: 0xE1B680
	// RVA: 0x1ADB570 Offset: 0x1ADB570 VA: 0x1ADB570
	public bool get_Handled() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B690 Offset: 0xE1B690 VA: 0xE1B690
	// RVA: 0x1ADB578 Offset: 0x1ADB578 VA: 0x1ADB578
	public void set_Handled(bool value) { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE13FF8 Offset: 0xE13FF8 VA: 0xE13FF8
[NullableAttribute] // RVA: 0xE13FF8 Offset: 0xE13FF8 VA: 0xE13FF8
