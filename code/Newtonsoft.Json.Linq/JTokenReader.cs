// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 386746-386811

public class JTokenReader : JsonReader, IJsonLineInfo // TypeDefIndex: 6950
{
	// Fields
	private readonly JToken _root; // 0x78
	[NullableAttribute] // RVA: 0xE19060 Offset: 0xE19060 VA: 0xE19060
	private string _initialPath; // 0x80
	[NullableAttribute] // RVA: 0xE19074 Offset: 0xE19074 VA: 0xE19074
	private JToken _parent; // 0x88
	[NullableAttribute] // RVA: 0xE19088 Offset: 0xE19088 VA: 0xE19088
	private JToken _current; // 0x90

	// Properties
	[NullableAttribute] // RVA: 0xE22544 Offset: 0xE22544 VA: 0xE22544
	public JToken CurrentToken { get; }
	private int Newtonsoft.Json.IJsonLineInfo.LineNumber { get; }
	private int Newtonsoft.Json.IJsonLineInfo.LinePosition { get; }
	public override string Path { get; }

	// Methods

	[NullableContextAttribute] // RVA: 0xE1CBA0 Offset: 0xE1CBA0 VA: 0xE1CBA0
	// RVA: 0x1AC4724 Offset: 0x1AC4724 VA: 0x1AC4724
	public JToken get_CurrentToken() { }

	// RVA: 0x1AC472C Offset: 0x1AC472C VA: 0x1AC472C
	public void .ctor(JToken token) { }

	// RVA: 0x1AC47A0 Offset: 0x1AC47A0 VA: 0x1AC47A0 Slot: 10
	public override bool Read() { }

	// RVA: 0x1AC48F0 Offset: 0x1AC48F0 VA: 0x1AC48F0
	private bool ReadOver(JToken t) { }

	// RVA: 0x1AC4F68 Offset: 0x1AC4F68 VA: 0x1AC4F68
	private bool ReadToEnd() { }

	// RVA: 0x1AC5018 Offset: 0x1AC5018 VA: 0x1AC5018
	private Nullable<JsonToken> GetEndToken(JContainer c) { }

	// RVA: 0x1AC4878 Offset: 0x1AC4878 VA: 0x1AC4878
	private bool ReadInto(JContainer c) { }

	// RVA: 0x1AC4F8C Offset: 0x1AC4F8C VA: 0x1AC4F8C
	private bool SetEnd(JContainer c) { }

	// RVA: 0x1AC49B4 Offset: 0x1AC49B4 VA: 0x1AC49B4
	private void SetToken(JToken token) { }

	[NullableContextAttribute] // RVA: 0xE1CBB4 Offset: 0xE1CBB4 VA: 0xE1CBB4
	// RVA: 0x1AC515C Offset: 0x1AC515C VA: 0x1AC515C
	private string SafeToString(object value) { }

	// RVA: 0x1AC517C Offset: 0x1AC517C VA: 0x1AC517C Slot: 21
	private bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	// RVA: 0x1AC5240 Offset: 0x1AC5240 VA: 0x1AC5240 Slot: 22
	private int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	// RVA: 0x1AC5308 Offset: 0x1AC5308 VA: 0x1AC5308 Slot: 23
	private int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	// RVA: 0x1AC53D0 Offset: 0x1AC53D0 VA: 0x1AC53D0 Slot: 9
	public override string get_Path() { }
}

// Namespace: Newtonsoft.Json.Linq
