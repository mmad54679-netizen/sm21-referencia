// namespace: (global)
// kind: struct
// source: dump.cs lines 54194-54220

internal struct Version.VersionResult // TypeDefIndex: 336
{
	// Fields
	internal Version m_parsedVersion; // 0x0
	internal Version.ParseFailureKind m_failure; // 0x8
	internal string m_exceptionArgument; // 0x10
	internal string m_argumentName; // 0x18
	internal bool m_canThrow; // 0x20

	// Methods

	// RVA: 0xF5FC88 Offset: 0xF5FC88 VA: 0xF5FC88
	internal void Init(string argumentName, bool canThrow) { }

	// RVA: 0xF5FC98 Offset: 0xF5FC98 VA: 0xF5FC98
	internal void SetFailure(Version.ParseFailureKind failure) { }

	// RVA: 0xF5FCA0 Offset: 0xF5FCA0 VA: 0xF5FCA0
	internal void SetFailure(Version.ParseFailureKind failure, string argument) { }

	// RVA: 0xF5FCA8 Offset: 0xF5FCA8 VA: 0xF5FCA8
	internal Exception GetVersionParseException() { }
}

// Namespace: System
[ClassInterfaceAttribute] // RVA: 0xD8E67C Offset: 0xD8E67C VA: 0xD8E67C
[ComVisibleAttribute] // RVA: 0xD8E67C Offset: 0xD8E67C VA: 0xD8E67C
