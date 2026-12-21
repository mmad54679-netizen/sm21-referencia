// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336633-336711

public class WarningHeaderValue : ICloneable // TypeDefIndex: 5599
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFACA0 Offset: 0xDFACA0 VA: 0xDFACA0
	private string <Agent>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFACB0 Offset: 0xDFACB0 VA: 0xDFACB0
	private int <Code>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDFACC0 Offset: 0xDFACC0 VA: 0xDFACC0
	private Nullable<DateTimeOffset> <Date>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDFACD0 Offset: 0xDFACD0 VA: 0xDFACD0
	private string <Text>k__BackingField; // 0x38

	// Properties
	public string Agent { get; set; }
	public int Code { get; set; }
	public Nullable<DateTimeOffset> Date { get; set; }
	public string Text { get; set; }

	// Methods

	// RVA: 0x1C19E68 Offset: 0x1C19E68 VA: 0x1C19E68
	private void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB51C Offset: 0xDFB51C VA: 0xDFB51C
	// RVA: 0x1C19E70 Offset: 0x1C19E70 VA: 0x1C19E70
	public string get_Agent() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB52C Offset: 0xDFB52C VA: 0xDFB52C
	// RVA: 0x1C19E78 Offset: 0x1C19E78 VA: 0x1C19E78
	private void set_Agent(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB53C Offset: 0xDFB53C VA: 0xDFB53C
	// RVA: 0x1C19E80 Offset: 0x1C19E80 VA: 0x1C19E80
	public int get_Code() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB54C Offset: 0xDFB54C VA: 0xDFB54C
	// RVA: 0x1C19E88 Offset: 0x1C19E88 VA: 0x1C19E88
	private void set_Code(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB55C Offset: 0xDFB55C VA: 0xDFB55C
	// RVA: 0x1C19E90 Offset: 0x1C19E90 VA: 0x1C19E90
	public Nullable<DateTimeOffset> get_Date() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB56C Offset: 0xDFB56C VA: 0xDFB56C
	// RVA: 0x1C19EA4 Offset: 0x1C19EA4 VA: 0x1C19EA4
	private void set_Date(Nullable<DateTimeOffset> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB57C Offset: 0xDFB57C VA: 0xDFB57C
	// RVA: 0x1C19EB8 Offset: 0x1C19EB8 VA: 0x1C19EB8
	public string get_Text() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB58C Offset: 0xDFB58C VA: 0xDFB58C
	// RVA: 0x1C19EC0 Offset: 0x1C19EC0 VA: 0x1C19EC0
	private void set_Text(string value) { }

	// RVA: 0x1C19EC8 Offset: 0x1C19EC8 VA: 0x1C19EC8
	private static bool IsCodeValid(int code) { }

	// RVA: 0x1C19ED4 Offset: 0x1C19ED4 VA: 0x1C19ED4 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C19EDC Offset: 0x1C19EDC VA: 0x1C19EDC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C1A020 Offset: 0x1C1A020 VA: 0x1C1A020 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C1A108 Offset: 0x1C1A108 VA: 0x1C1A108
	internal static bool TryParse(string input, int minimalCount, out List<WarningHeaderValue> result) { }

	// RVA: 0x1C1A1A8 Offset: 0x1C1A1A8 VA: 0x1C1A1A8
	private static bool TryParseElement(Lexer lexer, out WarningHeaderValue parsedValue, out Token t) { }

	// RVA: 0x1C1A454 Offset: 0x1C1A454 VA: 0x1C1A454 Slot: 3
	public override string ToString() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFA9E0 Offset: 0xDFA9E0 VA: 0xDFA9E0
