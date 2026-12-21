// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336499-336542

public class TransferCodingHeaderValue : ICloneable // TypeDefIndex: 5596
{
	// Fields
	internal string value; // 0x10
	internal List<NameValueHeaderValue> parameters; // 0x18

	// Properties
	public ICollection<NameValueHeaderValue> Parameters { get; }
	public string Value { get; }

	// Methods

	// RVA: 0x1C18F14 Offset: 0x1C18F14 VA: 0x1C18F14
	protected void .ctor(TransferCodingHeaderValue source) { }

	// RVA: 0x1C19148 Offset: 0x1C19148 VA: 0x1C19148
	internal void .ctor() { }

	// RVA: 0x1C190D4 Offset: 0x1C190D4 VA: 0x1C190D4
	public ICollection<NameValueHeaderValue> get_Parameters() { }

	// RVA: 0x1C19150 Offset: 0x1C19150 VA: 0x1C19150
	public string get_Value() { }

	// RVA: 0x1C19158 Offset: 0x1C19158 VA: 0x1C19158 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C191B8 Offset: 0x1C191B8 VA: 0x1C191B8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C19288 Offset: 0x1C19288 VA: 0x1C19288 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C19314 Offset: 0x1C19314 VA: 0x1C19314 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C19374 Offset: 0x1C19374 VA: 0x1C19374
	internal static bool TryParse(string input, int minimalCount, out List<TransferCodingHeaderValue> result) { }

	// RVA: 0x1C19414 Offset: 0x1C19414 VA: 0x1C19414
	private static bool TryParseElement(Lexer lexer, out TransferCodingHeaderValue parsedValue, out Token t) { }
}

// Namespace: System.Net.Http.Headers
