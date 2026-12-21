// namespace: (global)
// kind: struct
// source: dump.cs lines 47743-47772

private struct Enum.EnumResult // TypeDefIndex: 213
{
	// Fields
	internal object parsedEnum; // 0x0
	internal bool canThrow; // 0x8
	internal Enum.ParseFailureKind m_failure; // 0xC
	internal string m_failureMessageID; // 0x10
	internal string m_failureParameter; // 0x18
	internal object m_failureMessageFormatArgument; // 0x20
	internal Exception m_innerException; // 0x28

	// Methods

	// RVA: 0xF4F1F0 Offset: 0xF4F1F0 VA: 0xF4F1F0
	internal void Init(bool canMethodThrow) { }

	// RVA: 0xF4F1FC Offset: 0xF4F1FC VA: 0xF4F1FC
	internal void SetFailure(Exception unhandledException) { }

	// RVA: 0xF4F20C Offset: 0xF4F20C VA: 0xF4F20C
	internal void SetFailure(Enum.ParseFailureKind failure, string failureParameter) { }

	// RVA: 0xF4F214 Offset: 0xF4F214 VA: 0xF4F214
	internal void SetFailure(Enum.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	// RVA: 0xF4F21C Offset: 0xF4F21C VA: 0xF4F21C
	internal Exception GetEnumParseException() { }
}

// Namespace: 
