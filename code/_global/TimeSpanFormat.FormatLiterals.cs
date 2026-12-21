// namespace: (global)
// kind: struct
// source: dump.cs lines 73778-73825

internal struct TimeSpanFormat.FormatLiterals // TypeDefIndex: 739
{
	// Fields
	internal string AppCompatLiteral; // 0x0
	internal int dd; // 0x8
	internal int hh; // 0xC
	internal int mm; // 0x10
	internal int ss; // 0x14
	internal int ff; // 0x18
	private string[] literals; // 0x20

	// Properties
	internal string Start { get; }
	internal string DayHourSep { get; }
	internal string HourMinuteSep { get; }
	internal string MinuteSecondSep { get; }
	internal string SecondFractionSep { get; }
	internal string End { get; }

	// Methods

	// RVA: 0xF46778 Offset: 0xF46778 VA: 0xF46778
	internal string get_Start() { }

	// RVA: 0xF46780 Offset: 0xF46780 VA: 0xF46780
	internal string get_DayHourSep() { }

	// RVA: 0xF46788 Offset: 0xF46788 VA: 0xF46788
	internal string get_HourMinuteSep() { }

	// RVA: 0xF46790 Offset: 0xF46790 VA: 0xF46790
	internal string get_MinuteSecondSep() { }

	// RVA: 0xF46798 Offset: 0xF46798 VA: 0xF46798
	internal string get_SecondFractionSep() { }

	// RVA: 0xF467A0 Offset: 0xF467A0 VA: 0xF467A0
	internal string get_End() { }

	// RVA: 0x1E11304 Offset: 0x1E11304 VA: 0x1E11304
	internal static TimeSpanFormat.FormatLiterals InitInvariant(bool isNegative) { }

	// RVA: 0xF467A8 Offset: 0xF467A8 VA: 0xF467A8
	internal void Init(string format, bool useInvariantFieldLengths) { }
}

// Namespace: System.Globalization
[FlagsAttribute] // RVA: 0xD9038C Offset: 0xD9038C VA: 0xD9038C
