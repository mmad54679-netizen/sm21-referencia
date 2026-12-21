// namespace: (global)
// kind: class
// source: dump.cs lines 354907-354967

private sealed class Json.Parser : IDisposable // TypeDefIndex: 6123
{
	// Fields
	private const string WORD_BREAK = "{}[],:\"";
	private StringReader json; // 0x10

	// Properties
	private char PeekChar { get; }
	private char NextChar { get; }
	private string NextWord { get; }
	private Json.Parser.TOKEN NextToken { get; }

	// Methods

	// RVA: 0x2B81B20 Offset: 0x2B81B20 VA: 0x2B81B20
	public static bool IsWordBreak(char c) { }

	// RVA: 0x2B81BC0 Offset: 0x2B81BC0 VA: 0x2B81BC0
	private void .ctor(string jsonString) { }

	// RVA: 0x2B81974 Offset: 0x2B81974 VA: 0x2B81974
	public static object Parse(string jsonString) { }

	// RVA: 0x2B81C64 Offset: 0x2B81C64 VA: 0x2B81C64 Slot: 4
	public void Dispose() { }

	// RVA: 0x2B81C98 Offset: 0x2B81C98 VA: 0x2B81C98
	private Dictionary<string, object> ParseObject() { }

	// RVA: 0x2B821DC Offset: 0x2B821DC VA: 0x2B821DC
	private List<object> ParseArray() { }

	// RVA: 0x2B81C3C Offset: 0x2B81C3C VA: 0x2B81C3C
	private object ParseValue() { }

	// RVA: 0x2B822B0 Offset: 0x2B822B0 VA: 0x2B822B0
	private object ParseByToken(Json.Parser.TOKEN token) { }

	// RVA: 0x2B81F5C Offset: 0x2B81F5C VA: 0x2B81F5C
	private string ParseString() { }

	// RVA: 0x2B8238C Offset: 0x2B8238C VA: 0x2B8238C
	private object ParseNumber() { }

	// RVA: 0x2B825AC Offset: 0x2B825AC VA: 0x2B825AC
	private void EatWhitespace() { }

	// RVA: 0x2B82660 Offset: 0x2B82660 VA: 0x2B82660
	private char get_PeekChar() { }

	// RVA: 0x2B82468 Offset: 0x2B82468 VA: 0x2B82468
	private char get_NextChar() { }

	// RVA: 0x2B824F0 Offset: 0x2B824F0 VA: 0x2B824F0
	private string get_NextWord() { }

	// RVA: 0x2B81DAC Offset: 0x2B81DAC VA: 0x2B81DAC
	private Json.Parser.TOKEN get_NextToken() { }
}

// Namespace: 
