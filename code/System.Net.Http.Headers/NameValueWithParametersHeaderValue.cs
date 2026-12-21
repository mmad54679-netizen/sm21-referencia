// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335964-336002

public class NameValueWithParametersHeaderValue : NameValueHeaderValue, ICloneable // TypeDefIndex: 5576
{
	// Fields
	private List<NameValueHeaderValue> parameters; // 0x20

	// Properties
	public ICollection<NameValueHeaderValue> Parameters { get; }

	// Methods

	// RVA: 0x1C153A8 Offset: 0x1C153A8 VA: 0x1C153A8
	protected void .ctor(NameValueWithParametersHeaderValue source) { }

	// RVA: 0x1C155B0 Offset: 0x1C155B0 VA: 0x1C155B0
	private void .ctor() { }

	// RVA: 0x1C1553C Offset: 0x1C1553C VA: 0x1C1553C
	public ICollection<NameValueHeaderValue> get_Parameters() { }

	// RVA: 0x1C155B8 Offset: 0x1C155B8 VA: 0x1C155B8 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C15618 Offset: 0x1C15618 VA: 0x1C15618 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C156E0 Offset: 0x1C156E0 VA: 0x1C156E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C15748 Offset: 0x1C15748 VA: 0x1C15748 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C157D8 Offset: 0x1C157D8 VA: 0x1C157D8
	internal static bool TryParse(string input, int minimalCount, out List<NameValueWithParametersHeaderValue> result) { }

	// RVA: 0x1C15878 Offset: 0x1C15878 VA: 0x1C15878
	private static bool TryParseElement(Lexer lexer, out NameValueWithParametersHeaderValue parsedValue, out Token t) { }
}

// Namespace: System.Net.Http.Headers
