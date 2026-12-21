// namespace: (global)
// kind: class
// source: dump.cs lines 335515-335545

private class HttpHeaders.HeaderBucket // TypeDefIndex: 5564
{
	// Fields
	public object Parsed; // 0x10
	private List<string> values; // 0x18
	public readonly Func<object, string> CustomToString; // 0x20

	// Properties
	public bool HasStringValues { get; }
	public List<string> Values { get; set; }

	// Methods

	// RVA: 0x1C11B90 Offset: 0x1C11B90 VA: 0x1C11B90
	public void .ctor(object parsed, Func<object, string> converter) { }

	// RVA: 0x1C12A54 Offset: 0x1C12A54 VA: 0x1C12A54
	public bool get_HasStringValues() { }

	// RVA: 0x1C11BCC Offset: 0x1C11BCC VA: 0x1C11BCC
	public List<string> get_Values() { }

	// RVA: 0x1C12F44 Offset: 0x1C12F44 VA: 0x1C12F44
	public void set_Values(List<string> value) { }

	// RVA: 0x1C129D0 Offset: 0x1C129D0 VA: 0x1C129D0
	public string ParsedToString() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFA990 Offset: 0xDFA990 VA: 0xDFA990
