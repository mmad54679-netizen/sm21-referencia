// namespace: (global)
// kind: struct
// source: dump.cs lines 74132-74162

private struct TimeSpanParse.StringParser // TypeDefIndex: 750
{
	// Fields
	private string str; // 0x0
	private char ch; // 0x8
	private int pos; // 0xC
	private int len; // 0x10

	// Methods

	// RVA: 0xF46864 Offset: 0xF46864 VA: 0xF46864
	internal void NextChar() { }

	// RVA: 0xF4686C Offset: 0xF4686C VA: 0xF4686C
	internal char NextNonDigit() { }

	// RVA: 0xF46874 Offset: 0xF46874 VA: 0xF46874
	internal bool TryParse(string input, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0xF4687C Offset: 0xF4687C VA: 0xF4687C
	internal bool ParseInt(int max, out int i, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0xF46884 Offset: 0xF46884 VA: 0xF46884
	internal bool ParseTime(out long time, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0xF4688C Offset: 0xF4688C VA: 0xF4688C
	internal void SkipBlanks() { }
}

// Namespace: System.Globalization
[Serializable]
