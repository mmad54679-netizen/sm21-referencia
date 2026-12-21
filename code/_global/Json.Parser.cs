// namespace: (global)
// kind: class
// source: dump.cs lines 306274-306333

private sealed class Json.Parser : IDisposable // TypeDefIndex: 4928
{
	// Fields
	private StringReader json; // 0x10

	// Properties
	private char PeekChar { get; }
	private char NextChar { get; }
	private string NextWord { get; }
	private Json.Parser.TOKEN NextToken { get; }

	// Methods

	// RVA: 0x2BC1D78 Offset: 0x2BC1D78 VA: 0x2BC1D78
	public static bool IsWordBreak(char c) { }

	// RVA: 0x2BC1E18 Offset: 0x2BC1E18 VA: 0x2BC1E18
	private void .ctor(string jsonString) { }

	// RVA: 0x2BC1BCC Offset: 0x2BC1BCC VA: 0x2BC1BCC
	public static object Parse(string jsonString) { }

	// RVA: 0x2BC1EBC Offset: 0x2BC1EBC VA: 0x2BC1EBC Slot: 4
	public void Dispose() { }

	// RVA: 0x2BC1EF0 Offset: 0x2BC1EF0 VA: 0x2BC1EF0
	private Dictionary<string, object> ParseObject() { }

	// RVA: 0x2BC2434 Offset: 0x2BC2434 VA: 0x2BC2434
	private List<object> ParseArray() { }

	// RVA: 0x2BC1E94 Offset: 0x2BC1E94 VA: 0x2BC1E94
	private object ParseValue() { }

	// RVA: 0x2BC2508 Offset: 0x2BC2508 VA: 0x2BC2508
	private object ParseByToken(Json.Parser.TOKEN token) { }

	// RVA: 0x2BC21B4 Offset: 0x2BC21B4 VA: 0x2BC21B4
	private string ParseString() { }

	// RVA: 0x2BC25E4 Offset: 0x2BC25E4 VA: 0x2BC25E4
	private object ParseNumber() { }

	// RVA: 0x2BC28A8 Offset: 0x2BC28A8 VA: 0x2BC28A8
	private void EatWhitespace() { }

	// RVA: 0x2BC295C Offset: 0x2BC295C VA: 0x2BC295C
	private char get_PeekChar() { }

	// RVA: 0x2BC2764 Offset: 0x2BC2764 VA: 0x2BC2764
	private char get_NextChar() { }

	// RVA: 0x2BC27EC Offset: 0x2BC27EC VA: 0x2BC27EC
	private string get_NextWord() { }

	// RVA: 0x2BC2004 Offset: 0x2BC2004 VA: 0x2BC2004
	private Json.Parser.TOKEN get_NextToken() { }
}

// Namespace: 
