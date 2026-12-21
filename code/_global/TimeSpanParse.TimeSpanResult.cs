// namespace: (global)
// kind: struct
// source: dump.cs lines 74103-74131

private struct TimeSpanParse.TimeSpanResult // TypeDefIndex: 749
{
	// Fields
	internal TimeSpan parsedTimeSpan; // 0x0
	internal TimeSpanParse.TimeSpanThrowStyle throwStyle; // 0x8
	internal TimeSpanParse.ParseFailureKind m_failure; // 0xC
	internal string m_failureMessageID; // 0x10
	internal object m_failureMessageFormatArgument; // 0x18
	internal string m_failureArgumentName; // 0x20

	// Methods

	// RVA: 0xF46EB8 Offset: 0xF46EB8 VA: 0xF46EB8
	internal void Init(TimeSpanParse.TimeSpanThrowStyle canThrow) { }

	// RVA: 0xF46EC4 Offset: 0xF46EC4 VA: 0xF46EC4
	internal void SetFailure(TimeSpanParse.ParseFailureKind failure, string failureMessageID) { }

	// RVA: 0xF46ED4 Offset: 0xF46ED4 VA: 0xF46ED4
	internal void SetFailure(TimeSpanParse.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	// RVA: 0xF46EE0 Offset: 0xF46EE0 VA: 0xF46EE0
	internal void SetFailure(TimeSpanParse.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName) { }

	// RVA: 0xF46EE8 Offset: 0xF46EE8 VA: 0xF46EE8
	internal Exception GetTimeSpanParseException() { }
}

// Namespace: 
