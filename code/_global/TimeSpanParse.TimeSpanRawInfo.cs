// namespace: (global)
// kind: struct
// source: dump.cs lines 74023-74102

private struct TimeSpanParse.TimeSpanRawInfo // TypeDefIndex: 748
{
	// Fields
	internal TimeSpanParse.TTT lastSeenTTT; // 0x0
	internal int tokenCount; // 0x4
	internal int SepCount; // 0x8
	internal int NumCount; // 0xC
	internal string[] literals; // 0x10
	internal TimeSpanParse.TimeSpanToken[] numbers; // 0x18
	private TimeSpanFormat.FormatLiterals m_posLoc; // 0x20
	private TimeSpanFormat.FormatLiterals m_negLoc; // 0x48
	private bool m_posLocInit; // 0x70
	private bool m_negLocInit; // 0x71
	private string m_fullPosPattern; // 0x78
	private string m_fullNegPattern; // 0x80
	private const int MaxTokens = 11;
	private const int MaxLiteralTokens = 6;
	private const int MaxNumericTokens = 5;

	// Properties
	internal TimeSpanFormat.FormatLiterals PositiveInvariant { get; }
	internal TimeSpanFormat.FormatLiterals NegativeInvariant { get; }
	internal TimeSpanFormat.FormatLiterals PositiveLocalized { get; }
	internal TimeSpanFormat.FormatLiterals NegativeLocalized { get; }

	// Methods

	// RVA: 0xF46908 Offset: 0xF46908 VA: 0xF46908
	internal TimeSpanFormat.FormatLiterals get_PositiveInvariant() { }

	// RVA: 0xF46980 Offset: 0xF46980 VA: 0xF46980
	internal TimeSpanFormat.FormatLiterals get_NegativeInvariant() { }

	// RVA: 0xF469FC Offset: 0xF469FC VA: 0xF469FC
	internal TimeSpanFormat.FormatLiterals get_PositiveLocalized() { }

	// RVA: 0xF46A64 Offset: 0xF46A64 VA: 0xF46A64
	internal TimeSpanFormat.FormatLiterals get_NegativeLocalized() { }

	// RVA: 0xF46ACC Offset: 0xF46ACC VA: 0xF46ACC
	internal bool FullAppCompatMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46B04 Offset: 0xF46B04 VA: 0xF46B04
	internal bool PartialAppCompatMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46B3C Offset: 0xF46B3C VA: 0xF46B3C
	internal bool FullMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46B74 Offset: 0xF46B74 VA: 0xF46B74
	internal bool FullDMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46BAC Offset: 0xF46BAC VA: 0xF46BAC
	internal bool FullHMMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46BE4 Offset: 0xF46BE4 VA: 0xF46BE4
	internal bool FullDHMMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46C1C Offset: 0xF46C1C VA: 0xF46C1C
	internal bool FullHMSMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46C54 Offset: 0xF46C54 VA: 0xF46C54
	internal bool FullDHMSMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46C8C Offset: 0xF46C8C VA: 0xF46C8C
	internal bool FullHMSFMatch(TimeSpanFormat.FormatLiterals pattern) { }

	// RVA: 0xF46CC4 Offset: 0xF46CC4 VA: 0xF46CC4
	internal void Init(DateTimeFormatInfo dtfi) { }

	// RVA: 0xF46CCC Offset: 0xF46CCC VA: 0xF46CCC
	internal bool ProcessToken(ref TimeSpanParse.TimeSpanToken tok, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0xF46CD4 Offset: 0xF46CD4 VA: 0xF46CD4
	private bool AddSep(string sep, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0xF46CDC Offset: 0xF46CDC VA: 0xF46CDC
	private bool AddNum(TimeSpanParse.TimeSpanToken num, ref TimeSpanParse.TimeSpanResult result) { }
}

// Namespace: 
