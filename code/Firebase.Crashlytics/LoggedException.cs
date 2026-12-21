// namespace: Firebase.Crashlytics
// kind: class
// source: dump.cs lines 364817-364868

internal class LoggedException : Exception // TypeDefIndex: 6413
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0E9D8 Offset: 0xE0E9D8 VA: 0xE0E9D8
	[DebuggerBrowsableAttribute] // RVA: 0xE0E9D8 Offset: 0xE0E9D8 VA: 0xE0E9D8
	private string <Name>k__BackingField; // 0x88
	[DebuggerBrowsableAttribute] // RVA: 0xE0EA14 Offset: 0xE0EA14 VA: 0xE0EA14
	[CompilerGeneratedAttribute] // RVA: 0xE0EA14 Offset: 0xE0EA14 VA: 0xE0EA14
	private string <CustomStackTrace>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE0EA50 Offset: 0xE0EA50 VA: 0xE0EA50
	[DebuggerBrowsableAttribute] // RVA: 0xE0EA50 Offset: 0xE0EA50 VA: 0xE0EA50
	private Dictionary<string, string>[] <ParsedStackTrace>k__BackingField; // 0x98

	// Properties
	public string Name { get; set; }
	public string CustomStackTrace { get; set; }
	public Dictionary<string, string>[] ParsedStackTrace { get; set; }

	// Methods

	// RVA: 0x2B79A98 Offset: 0x2B79A98 VA: 0x2B79A98
	public void .ctor(string name, string message, string stackTrace) { }

	// RVA: 0x2B764E4 Offset: 0x2B764E4 VA: 0x2B764E4
	public static LoggedException FromException(Exception exception) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0F068 Offset: 0xE0F068 VA: 0xE0F068
	// RVA: 0x2B7A654 Offset: 0x2B7A654 VA: 0x2B7A654
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0F078 Offset: 0xE0F078 VA: 0xE0F078
	// RVA: 0x2B7A65C Offset: 0x2B7A65C VA: 0x2B7A65C
	private void set_Name(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0F088 Offset: 0xE0F088 VA: 0xE0F088
	// RVA: 0x2B7A664 Offset: 0x2B7A664 VA: 0x2B7A664
	public string get_CustomStackTrace() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0F098 Offset: 0xE0F098 VA: 0xE0F098
	// RVA: 0x2B7A66C Offset: 0x2B7A66C VA: 0x2B7A66C
	private void set_CustomStackTrace(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0F0A8 Offset: 0xE0F0A8 VA: 0xE0F0A8
	// RVA: 0x2B7A674 Offset: 0x2B7A674 VA: 0x2B7A674
	public Dictionary<string, string>[] get_ParsedStackTrace() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0F0B8 Offset: 0xE0F0B8 VA: 0xE0F0B8
	// RVA: 0x2B7A67C Offset: 0x2B7A67C VA: 0x2B7A67C
	private void set_ParsedStackTrace(Dictionary<string, string>[] value) { }
}

// Namespace: Firebase.Crashlytics
