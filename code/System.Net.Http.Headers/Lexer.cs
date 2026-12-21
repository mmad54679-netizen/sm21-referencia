// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335742-335820

internal class Lexer // TypeDefIndex: 5571
{
	// Fields
	private static readonly bool[] token_chars; // 0x0
	private static readonly int last_token_char; // 0x8
	private static readonly string[] dt_formats; // 0x10
	private readonly string s; // 0x10
	private int pos; // 0x18

	// Properties
	public int Position { get; set; }

	// Methods

	// RVA: 0x1C0BB3C Offset: 0x1C0BB3C VA: 0x1C0BB3C
	public void .ctor(string stream) { }

	// RVA: 0x1C13A24 Offset: 0x1C13A24 VA: 0x1C13A24
	public int get_Position() { }

	// RVA: 0x1C13A2C Offset: 0x1C13A2C VA: 0x1C13A2C
	public void set_Position(int value) { }

	// RVA: 0x1C0C06C Offset: 0x1C0C06C VA: 0x1C0C06C
	public string GetStringValue(Token token) { }

	// RVA: 0x1C13A34 Offset: 0x1C13A34 VA: 0x1C13A34
	public string GetStringValue(Token start, Token end) { }

	// RVA: 0x1C0D654 Offset: 0x1C0D654 VA: 0x1C0D654
	public string GetQuotedStringValue(Token start) { }

	// RVA: 0x1C0C090 Offset: 0x1C0C090 VA: 0x1C0C090
	public string GetRemainingStringValue(int position) { }

	// RVA: 0x1C0EEE8 Offset: 0x1C0EEE8 VA: 0x1C0EEE8
	public bool IsStarStringValue(Token token) { }

	// RVA: 0x1C13A58 Offset: 0x1C13A58 VA: 0x1C13A58
	public bool TryGetNumericValue(Token token, out int value) { }

	// RVA: 0x1C0EF30 Offset: 0x1C0EF30 VA: 0x1C0EF30
	public bool TryGetNumericValue(Token token, out long value) { }

	// RVA: 0x1C0D588 Offset: 0x1C0D588 VA: 0x1C0D588
	public Nullable<TimeSpan> TryGetTimeSpanValue(Token token) { }

	// RVA: 0x1C13B08 Offset: 0x1C13B08 VA: 0x1C13B08
	public bool TryGetDateValue(Token token, out DateTimeOffset value) { }

	// RVA: 0x1C13BF0 Offset: 0x1C13BF0 VA: 0x1C13BF0
	public static bool TryGetDateValue(string text, out DateTimeOffset value) { }

	// RVA: 0x1C13CD4 Offset: 0x1C13CD4 VA: 0x1C13CD4
	public bool TryGetDoubleValue(Token token, out double value) { }

	// RVA: 0x1C13DAC Offset: 0x1C13DAC VA: 0x1C13DAC
	public static bool IsValidToken(string input) { }

	// RVA: 0x1C13E70 Offset: 0x1C13E70 VA: 0x1C13E70
	public static bool IsValidCharacter(char input) { }

	// RVA: 0x1C0F674 Offset: 0x1C0F674 VA: 0x1C0F674
	public void EatChar() { }

	// RVA: 0x1C0F630 Offset: 0x1C0F630 VA: 0x1C0F630
	public int PeekChar() { }

	// RVA: 0x1C13F40 Offset: 0x1C13F40 VA: 0x1C13F40
	public bool ScanCommentOptional(out string value, out Token readToken) { }

	// RVA: 0x1C0BD50 Offset: 0x1C0BD50 VA: 0x1C0BD50
	public Token Scan(bool recognizeDash = False) { }

	// RVA: 0x1C140A0 Offset: 0x1C140A0 VA: 0x1C140A0
	private static void .cctor() { }
}

// Namespace: System.Net.Http.Headers
