// namespace: (global)
// kind: struct
// source: dump.cs lines 49032-49065

private struct Guid.GuidResult // TypeDefIndex: 245
{
	// Fields
	internal Guid parsedGuid; // 0x0
	internal Guid.GuidParseThrowStyle throwStyle; // 0x10
	internal Guid.ParseFailureKind m_failure; // 0x14
	internal string m_failureMessageID; // 0x18
	internal object m_failureMessageFormatArgument; // 0x20
	internal string m_failureArgumentName; // 0x28
	internal Exception m_innerException; // 0x30

	// Methods

	// RVA: 0xF4724C Offset: 0xF4724C VA: 0xF4724C
	internal void Init(Guid.GuidParseThrowStyle canThrow) { }

	// RVA: 0xF47254 Offset: 0xF47254 VA: 0xF47254
	internal void SetFailure(Exception nativeException) { }

	// RVA: 0xF47264 Offset: 0xF47264 VA: 0xF47264
	internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID) { }

	// RVA: 0xF47278 Offset: 0xF47278 VA: 0xF47278
	internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	// RVA: 0xF47288 Offset: 0xF47288 VA: 0xF47288
	internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName, Exception innerException) { }

	// RVA: 0xF47290 Offset: 0xF47290 VA: 0xF47290
	internal Exception GetGuidParseException() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DD14 Offset: 0xD8DD14 VA: 0xD8DD14
