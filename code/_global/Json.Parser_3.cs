// namespace: (global)
// kind: class
// source: dump.cs lines 555569-555627

private sealed class Json.Parser : IDisposable // TypeDefIndex: 11013
{
	// Fields
	private const string WHITE_SPACE = " \t\n\r";
	private const string WORD_BREAK = " \t\n\r{}[],:\"";
	private StringReader json; // 0x10

	// Properties
	private char PeekChar { get; }
	private char NextChar { get; }
	private string NextWord { get; }
	private Json.Parser.TOKEN NextToken { get; }

	// Methods

	// RVA: 0x1685D6C Offset: 0x1685D6C VA: 0x1685D6C
	private void .ctor(string jsonString) { }

	// RVA: 0x1685BC0 Offset: 0x1685BC0 VA: 0x1685BC0
	public static object Parse(string jsonString) { }

	// RVA: 0x1685E10 Offset: 0x1685E10 VA: 0x1685E10 Slot: 4
	public void Dispose() { }

	// RVA: 0x1685E44 Offset: 0x1685E44 VA: 0x1685E44
	private Dictionary<string, object> ParseObject() { }

	// RVA: 0x1686370 Offset: 0x1686370 VA: 0x1686370
	private List<object> ParseArray() { }

	// RVA: 0x1685DE8 Offset: 0x1685DE8 VA: 0x1685DE8
	private object ParseValue() { }

	// RVA: 0x1686444 Offset: 0x1686444 VA: 0x1686444
	private object ParseByToken(Json.Parser.TOKEN token) { }

	// RVA: 0x1686108 Offset: 0x1686108 VA: 0x1686108
	private string ParseString() { }

	// RVA: 0x1686520 Offset: 0x1686520 VA: 0x1686520
	private object ParseNumber() { }

	// RVA: 0x16867D4 Offset: 0x16867D4 VA: 0x16867D4
	private void EatWhitespace() { }

	// RVA: 0x1686878 Offset: 0x1686878 VA: 0x1686878
	private char get_PeekChar() { }

	// RVA: 0x1686668 Offset: 0x1686668 VA: 0x1686668
	private char get_NextChar() { }

	// RVA: 0x16866F0 Offset: 0x16866F0 VA: 0x16866F0
	private string get_NextWord() { }

	// RVA: 0x1685F58 Offset: 0x1685F58 VA: 0x1685F58
	private Json.Parser.TOKEN get_NextToken() { }
}

// Namespace: 
