// namespace: System.Net
// kind: class
// source: dump.cs lines 220081-220162

internal class CookieTokenizer // TypeDefIndex: 2868
{
	// Fields
	private bool m_eofCookie; // 0x10
	private int m_index; // 0x14
	private int m_length; // 0x18
	private string m_name; // 0x20
	private bool m_quoted; // 0x28
	private int m_start; // 0x2C
	private CookieToken m_token; // 0x30
	private int m_tokenLength; // 0x34
	private string m_tokenStream; // 0x38
	private string m_value; // 0x40
	private static CookieTokenizer.RecognizedAttribute[] RecognizedAttributes; // 0x0
	private static CookieTokenizer.RecognizedAttribute[] RecognizedServerAttributes; // 0x8

	// Properties
	internal bool EndOfCookie { get; set; }
	internal bool Eof { get; }
	internal string Name { get; set; }
	internal bool Quoted { get; set; }
	internal CookieToken Token { get; set; }
	internal string Value { get; set; }

	// Methods

	// RVA: 0x1A13EB8 Offset: 0x1A13EB8 VA: 0x1A13EB8
	internal void .ctor(string tokenStream) { }

	// RVA: 0x1A14008 Offset: 0x1A14008 VA: 0x1A14008
	internal bool get_EndOfCookie() { }

	// RVA: 0x1A14010 Offset: 0x1A14010 VA: 0x1A14010
	internal void set_EndOfCookie(bool value) { }

	// RVA: 0x1A13FF8 Offset: 0x1A13FF8 VA: 0x1A13FF8
	internal bool get_Eof() { }

	// RVA: 0x1A1401C Offset: 0x1A1401C VA: 0x1A1401C
	internal string get_Name() { }

	// RVA: 0x1A14024 Offset: 0x1A14024 VA: 0x1A14024
	internal void set_Name(string value) { }

	// RVA: 0x1A1402C Offset: 0x1A1402C VA: 0x1A1402C
	internal bool get_Quoted() { }

	// RVA: 0x1A14034 Offset: 0x1A14034 VA: 0x1A14034
	internal void set_Quoted(bool value) { }

	// RVA: 0x1A14040 Offset: 0x1A14040 VA: 0x1A14040
	internal CookieToken get_Token() { }

	// RVA: 0x1A14048 Offset: 0x1A14048 VA: 0x1A14048
	internal void set_Token(CookieToken value) { }

	// RVA: 0x1A14050 Offset: 0x1A14050 VA: 0x1A14050
	internal string get_Value() { }

	// RVA: 0x1A14058 Offset: 0x1A14058 VA: 0x1A14058
	internal void set_Value(string value) { }

	// RVA: 0x1A14060 Offset: 0x1A14060 VA: 0x1A14060
	internal string Extract() { }

	// RVA: 0x1A140F0 Offset: 0x1A140F0 VA: 0x1A140F0
	internal CookieToken FindNext(bool ignoreComma, bool ignoreEquals) { }

	// RVA: 0x1A13EF4 Offset: 0x1A13EF4 VA: 0x1A13EF4
	internal CookieToken Next(bool first, bool parseResponseCookies) { }

	// RVA: 0x1A143AC Offset: 0x1A143AC VA: 0x1A143AC
	internal void Reset() { }

	// RVA: 0x1A14424 Offset: 0x1A14424 VA: 0x1A14424
	internal CookieToken TokenFromName(bool parseResponseCookies) { }

	// RVA: 0x1A14654 Offset: 0x1A14654 VA: 0x1A14654
	private static void .cctor() { }
}

// Namespace: 
