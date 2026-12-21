// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335821-335873

public class MediaTypeHeaderValue : ICloneable // TypeDefIndex: 5572
{
	// Fields
	internal List<NameValueHeaderValue> parameters; // 0x10
	internal string media_type; // 0x18

	// Properties
	public string CharSet { get; }
	public string MediaType { set; }
	public ICollection<NameValueHeaderValue> Parameters { get; }

	// Methods

	// RVA: 0x1C0B790 Offset: 0x1C0B790 VA: 0x1C0B790
	public void .ctor(string mediaType) { }

	// RVA: 0x1C14394 Offset: 0x1C14394 VA: 0x1C14394
	protected void .ctor(MediaTypeHeaderValue source) { }

	// RVA: 0x1C14600 Offset: 0x1C14600 VA: 0x1C14600
	internal void .ctor() { }

	// RVA: 0x1C14608 Offset: 0x1C14608 VA: 0x1C14608
	public string get_CharSet() { }

	// RVA: 0x1C14280 Offset: 0x1C14280 VA: 0x1C14280
	public void set_MediaType(string value) { }

	// RVA: 0x1C1458C Offset: 0x1C1458C VA: 0x1C1458C
	public ICollection<NameValueHeaderValue> get_Parameters() { }

	// RVA: 0x1C148A0 Offset: 0x1C148A0 VA: 0x1C148A0 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C14900 Offset: 0x1C14900 VA: 0x1C14900 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C149D0 Offset: 0x1C149D0 VA: 0x1C149D0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C14A54 Offset: 0x1C14A54 VA: 0x1C14A54 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C14AC8 Offset: 0x1C14AC8 VA: 0x1C14AC8
	public static bool TryParse(string input, out MediaTypeHeaderValue parsedValue) { }

	// RVA: 0x1C14710 Offset: 0x1C14710 VA: 0x1C14710
	internal static Nullable<Token> TryParseMediaType(Lexer lexer, out string media) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFA9B0 Offset: 0xDFA9B0 VA: 0xDFA9B0
[Serializable]
