// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 385385-385437

public class JConstructor : JContainer // TypeDefIndex: 6932
{
	// Fields
	[NullableAttribute] // RVA: 0xE18BFC Offset: 0xE18BFC VA: 0xE18BFC
	private string _name; // 0x58
	private readonly List<JToken> _values; // 0x60

	// Properties
	protected override IList<JToken> ChildrenTokens { get; }
	[NullableAttribute] // RVA: 0xE223E8 Offset: 0xE223E8 VA: 0xE223E8
	public string Name { get; }
	public override JTokenType Type { get; }
	[NullableAttribute] // RVA: 0xE223FC Offset: 0xE223FC VA: 0xE223FC
	public override JToken Item { get; }

	// Methods

	// RVA: 0x1CB4B44 Offset: 0x1CB4B44 VA: 0x1CB4B44 Slot: 46
	protected override IList<JToken> get_ChildrenTokens() { }

	[NullableContextAttribute] // RVA: 0xE1C410 Offset: 0xE1C410 VA: 0xE1C410
	// RVA: 0x1CB4B4C Offset: 0x1CB4B4C VA: 0x1CB4B4C Slot: 49
	internal override int IndexOfItem(JToken item) { }

	[NullableContextAttribute] // RVA: 0xE1C424 Offset: 0xE1C424 VA: 0xE1C424
	// RVA: 0x1CB4BC4 Offset: 0x1CB4BC4 VA: 0x1CB4BC4
	public string get_Name() { }

	// RVA: 0x1CB4BCC Offset: 0x1CB4BCC VA: 0x1CB4BCC Slot: 12
	public override JTokenType get_Type() { }

	// RVA: 0x1CB4BD4 Offset: 0x1CB4BD4 VA: 0x1CB4BD4
	public void .ctor(JConstructor other) { }

	// RVA: 0x1CB4C64 Offset: 0x1CB4C64 VA: 0x1CB4C64
	public void .ctor(string name) { }

	// RVA: 0x1CB4D64 Offset: 0x1CB4D64 VA: 0x1CB4D64 Slot: 11
	internal override JToken CloneToken() { }

	// RVA: 0x1CB4DC4 Offset: 0x1CB4DC4 VA: 0x1CB4DC4 Slot: 18
	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	// RVA: 0x1CB4EAC Offset: 0x1CB4EAC VA: 0x1CB4EAC Slot: 14
	public override JToken get_Item(object key) { }

	// RVA: 0x1CB4FDC Offset: 0x1CB4FDC VA: 0x1CB4FDC
	public static JConstructor Load(JsonReader reader, JsonLoadSettings settings) { }
}

// Namespace: Newtonsoft.Json.Linq
[NullableAttribute] // RVA: 0xE147BC Offset: 0xE147BC VA: 0xE147BC
[NullableContextAttribute] // RVA: 0xE147BC Offset: 0xE147BC VA: 0xE147BC
