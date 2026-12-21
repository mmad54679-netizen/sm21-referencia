// namespace: Newtonsoft.Json.Linq.JsonPath
// kind: class
// source: dump.cs lines 387328-387382

internal class ArraySliceFilter : PathFilter // TypeDefIndex: 6960
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE19404 Offset: 0xE19404 VA: 0xE19404
	private Nullable<int> <Start>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE19414 Offset: 0xE19414 VA: 0xE19414
	private Nullable<int> <End>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE19424 Offset: 0xE19424 VA: 0xE19424
	private Nullable<int> <Step>k__BackingField; // 0x20

	// Properties
	public Nullable<int> Start { get; set; }
	public Nullable<int> End { get; set; }
	public Nullable<int> Step { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1CEBC Offset: 0xE1CEBC VA: 0xE1CEBC
	// RVA: 0x1ACA188 Offset: 0x1ACA188 VA: 0x1ACA188
	public Nullable<int> get_Start() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1CECC Offset: 0xE1CECC VA: 0xE1CECC
	// RVA: 0x1ACA190 Offset: 0x1ACA190 VA: 0x1ACA190
	public void set_Start(Nullable<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1CEDC Offset: 0xE1CEDC VA: 0xE1CEDC
	// RVA: 0x1ACA198 Offset: 0x1ACA198 VA: 0x1ACA198
	public Nullable<int> get_End() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1CEEC Offset: 0xE1CEEC VA: 0xE1CEEC
	// RVA: 0x1ACA1A0 Offset: 0x1ACA1A0 VA: 0x1ACA1A0
	public void set_End(Nullable<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1CEFC Offset: 0xE1CEFC VA: 0xE1CEFC
	// RVA: 0x1ACA1A8 Offset: 0x1ACA1A8 VA: 0x1ACA1A8
	public Nullable<int> get_Step() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1CF0C Offset: 0xE1CF0C VA: 0xE1CF0C
	// RVA: 0x1ACA1B0 Offset: 0x1ACA1B0 VA: 0x1ACA1B0
	public void set_Step(Nullable<int> value) { }

	[NullableContextAttribute] // RVA: 0xE1CF1C Offset: 0xE1CF1C VA: 0xE1CF1C
	[IteratorStateMachineAttribute] // RVA: 0xE1CF1C Offset: 0xE1CF1C VA: 0xE1CF1C
	// RVA: 0x1ACA1B8 Offset: 0x1ACA1B8 VA: 0x1ACA1B8 Slot: 4
	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch) { }

	// RVA: 0x1ACA28C Offset: 0x1ACA28C VA: 0x1ACA28C
	private bool IsValid(int index, int stopIndex, bool positiveStep) { }

	// RVA: 0x1ACA2A4 Offset: 0x1ACA2A4 VA: 0x1ACA2A4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE14D78 Offset: 0xE14D78 VA: 0xE14D78
